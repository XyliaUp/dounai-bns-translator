using Bns.Core;

namespace Bns.App;

internal sealed partial class SettingsForm : Form
{
    private readonly CancellationTokenSource lifetime = new();
    private bool initializing = true, testing, resourcesDisposed;
    private readonly Action<Settings, string> commit;
    private readonly Func<string, string> readKey;
    private readonly Action<string> deleteKey;
    private readonly ApiClient api;
    private readonly BubbleIconPicker iconPicker;

    internal SettingsForm(Settings settings, string activeKey, ApiClient api, Action<Settings, string> commit, Func<string, string> readKey, Action<string> deleteKey, Action updateRequested, Action repositoryRequested)
    {
        this.api = api;
        this.commit = commit;
        this.readKey = readKey;
        this.deleteKey = deleteKey;

        InitializeComponent();

        Text = "豆奶剑灵翻译助手 · 设置 · " + AppVersion.Label;
        versionLabel.Text = "当前版本：" + AppVersion.Label;

        iconPicker = new BubbleIconPicker(settings) { Dock = DockStyle.Fill };
        iconPickerHost.Controls.Add(iconPicker);

        address.Text = settings.BaseUrl;
        key.Text = activeKey;
        vision.Text = settings.VisionModel;
        reply.Text = settings.ReplyModel;
        remember.Checked = settings.RememberKey;
        memoryMode.Checked = ChatSourceModes.IsMemory(settings.ChatSourceMode);
        apiMode.Checked = !memoryMode.Checked;
        hotkey.SetBinding(settings.Hotkey, settings.Modifiers);
        hotkey.Feedback = message => status.Text = message;
        captureHotkey.SetBinding(settings.CaptureHotkey, settings.CaptureModifiers);
        captureHotkey.Feedback = message => status.Text = message;
        speed.Value = Math.Clamp(settings.DelayMs, 20, 300);

        showKey.CheckedChanged += (_, _) => key.UseSystemPasswordChar = !showKey.Checked;
        memoryMode.CheckedChanged += (_, _) => UpdateModeUi();
        apiMode.CheckedChanged += (_, _) => UpdateModeUi();
        save.Click += (_, _) => Save();
        cancelButton.Click += (_, _) => Close();
        test.Click += (_, _) => _ = Test();
        delete.Click += (_, _) => Delete();
        checkUpdates.Click += (_, _) => updateRequested();
        githubButton.Click += (_, _) => repositoryRequested();

        WireFocusBorder(address, addressField);
        WireFocusBorder(key, keyField);
        WireFocusBorder(vision, visionField);
        WireFocusBorder(reply, replyField);
        WireFocusBorder(hotkey, hotkeyField);
        WireFocusBorder(captureHotkey, captureHotkeyField);

        scroll.SizeChanged += (_, _) => SyncScrollLayout();
        Shown += (_, _) => SyncScrollLayout();

        WindowMemory.Attach(this, "settings");
        address.TextChanged += (_, _) => { if (!initializing) { key.Clear(); status.Text = "地址已修改，请填写此地址的 Key；也可离开地址栏读取已保存的 Key。"; } };
        address.Leave += (_, _) => { if (string.IsNullOrEmpty(key.Text)) { try { key.Text = readKey(ApiClient.Endpoint(address.Text)); } catch { } } };
        UpdateModeUi();
        initializing = false;
        FormClosed += (_, _) => { if (!resourcesDisposed) lifetime.Cancel(); };
    }

    private void DisposeOwnedResources()
    {
        if (resourcesDisposed) return;
        resourcesDisposed = true;
        lifetime.Cancel();
        lifetime.Dispose();
    }

    private void SyncScrollLayout()
    {
        card.Width = Math.Max(1, scroll.ClientSize.Width - SystemInformation.VerticalScrollBarWidth);
        grid.Width = Math.Max(1, card.ClientSize.Width - 2);
        status.MaximumSize = new Size(Math.Max(100, ClientSize.Width - 45), 0);
    }

    private void UpdateModeUi()
    {
        test.Text = memoryMode.Checked ? "测试回复模型" : "测试两个模型";
    }

    private static void WireFocusBorder(Control input, Surface field)
    {
        input.Enter += (_, _) => field.Invalidate();
        input.Leave += (_, _) => field.Invalidate();
    }

    internal void UpdateChecking(bool value) { checkUpdates.Enabled = !value; checkUpdates.Text = value ? "正在检查…" : "↻ 检查更新"; }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (hotkey.ContainsFocus || captureHotkey.ContainsFocus) return base.ProcessCmdKey(ref msg, keyData);
        if (keyData == (Keys.Control | Keys.S)) { if (!testing) Save(); return true; }
        if (keyData == Keys.Escape) { Close(); return true; }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private Settings Draft()
    {
        var endpoint = ApiClient.Endpoint(address.Text);
        if (key.Text.Any(char.IsControl)) throw new ArgumentException("Key 不能包含换行或控制字符。");
        if (string.IsNullOrWhiteSpace(reply.Text)) throw new ArgumentException("请填写回复模型名称。");
        if (!memoryMode.Checked && string.IsNullOrWhiteSpace(vision.Text)) throw new ArgumentException("截图识别模式请填写截图模型名称。");
        HotkeyBinding.ValidatePair(hotkey.VirtualKey, hotkey.HotkeyModifiers, captureHotkey.VirtualKey, captureHotkey.HotkeyModifiers);
        return new Settings
        {
            BaseUrl = endpoint,
            VisionModel = vision.Text.Trim(),
            ReplyModel = reply.Text.Trim(),
            RememberKey = remember.Checked,
            Hotkey = hotkey.VirtualKey,
            Modifiers = hotkey.HotkeyModifiers,
            CaptureHotkey = captureHotkey.VirtualKey,
            CaptureModifiers = captureHotkey.HotkeyModifiers,
            DelayMs = (int)speed.Value,
            BubbleIconId = iconPicker.SelectedId,
            BubbleCustomFile = iconPicker.CustomFile,
            ChatSourceMode = memoryMode.Checked ? ChatSourceModes.Memory : ChatSourceModes.Api
        };
    }

    private void Save()
    {
        string? created = null;
        try
        {
            var s = Draft();
            if (s.BubbleIconId == BubbleIconChoice.Custom && iconPicker.PendingPng is byte[] png)
            {
                created = BubbleIcons.Store(png);
                s = s with { BubbleCustomFile = created };
            }
            commit(s, key.Text.Trim());
            created = null;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception e)
        {
            if (created is not null) BubbleIcons.TryDelete(created);
            status.Text = Ui.Error(e);
        }
    }

    private void Delete()
    {
        try
        {
            deleteKey(ApiClient.Endpoint(address.Text));
            key.Clear();
            status.Text = "该地址的已保存 Key 已删除。";
        }
        catch (Exception e)
        {
            status.Text = Ui.Error(e);
        }
    }

    private async Task Test()
    {
        if (testing) return;
        try
        {
            var s = Draft();
            string testKey = key.Text.Trim();
            if (string.IsNullOrWhiteSpace(testKey)) throw new ArgumentException("请填写 API Key。");
            bool isMemory = memoryMode.Checked;
            string testTitle = isMemory ? "测试回复模型" : "测试两个模型";
            if (MessageBox.Show(this, "连接测试会产生少量费用，是否继续测试？", testTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            testing = true;
            test.Enabled = save.Enabled = delete.Enabled = false;
            address.Enabled = key.Enabled = vision.Enabled = reply.Enabled = false;
            if (!isMemory)
            {
                status.Text = "测试截图模型…";
                using var bitmap = new Bitmap(360, 90);
                using var testFont = new Font("Malgun Gothic", 24);
                using (var g = Graphics.FromImage(bitmap)) { g.Clear(Color.White); g.DrawString("안녕하세요", testFont, Brushes.Black, 10, 15); }
                using var mem = new MemoryStream();
                bitmap.Save(mem, System.Drawing.Imaging.ImageFormat.Png);
                await api.Translate(s.Api, testKey, mem.ToArray(), lifetime.Token);
                if (IsDisposed) return;
                status.Text = "截图模型通过，正在测试回复模型…";
            }
            else
            {
                status.Text = "正在测试翻译/回复模型…";
            }
            await api.MakeReply(s.Api, testKey, "你好", null, lifetime.Token);
            if (!IsDisposed) status.Text = isMemory ? "翻译/回复模型已返回有效数据，可以保存。" : "截图模型与回复模型均已返回有效数据，可以保存。";
        }
        catch (Exception e)
        {
            if (!IsDisposed) status.Text = Ui.Error(e);
        }
        finally
        {
            testing = false;
            if (!IsDisposed)
            {
                test.Enabled = save.Enabled = delete.Enabled = true;
                address.Enabled = key.Enabled = vision.Enabled = reply.Enabled = true;
            }
        }
    }
}
