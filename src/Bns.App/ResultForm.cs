using Bns.Core;

namespace Bns.App;

internal sealed partial class ResultForm : Form
{
	internal Action? CaptureRequested, SettingsRequested, ReplyRequested, RetryRequested, BindRequested, CancelRequested;
	internal Action? ReplyEdited, ToneChanged, ModeChanged, AutoRefreshChanged, ChatOnlyChanged, CompactModeChanged;
	internal Action<int>? MemoryTabChanged, TranslateItemRequested;
	internal Action<bool>? ClickThroughChanged;

	internal string SelectedToneId => tone.SelectedIndex == 1 ? ReplyTones.Normal : ReplyTones.Polite;
	internal string SelectedChatSourceMode => modeBox.SelectedIndex == 1 ? ChatSourceModes.Memory : ChatSourceModes.Api;
	internal bool AutoRefreshEnabled => autoRefresh.Checked;
	internal bool ChatOnlyEnabled => chatOnly.Checked;
	internal bool CompactModeEnabled => compactMode;
	internal bool IsClickThrough => locked;

	private static readonly Color OverlayKeyColor = Color.FromArgb(20, 22, 30);
	private static readonly Color OverlayChromeColor = Color.FromArgb(28, 32, 44);
	private readonly List<ChatLine> chat = [];
	private readonly OverlayBackdrop backdrop;
	private Font? customBodyFont, customMonoFont;
	private bool closing, locked, memoryMode, compactMode, autoTranslating, isBusy, updatingMode, updatingMemoryTabs, syncingChinese;
	private Size? normalClientSize;
	private int normalOpacity = 100, compactBgOpacity = 65;
	private string shortcutLabel = "F8";

	internal ResultForm()
	{
		backdrop = new OverlayBackdrop(this);
		InitializeComponent();

		Text = "豆奶剑灵翻译助手 · " + AppVersion.Label;
		modeBox.SelectedIndex = 0;
		tone.SelectedIndex = 0;

		toneTip.SetToolTip(tone, "礼貌敬语适合陌生人和交易；正常对话适合熟人、队友，语气更随意。");
		EnableComboPadding(modeBox);
		EnableComboPadding(memoryTabs);

		primaryAction.Click += (_, _) => CaptureRequested?.Invoke();
		settingsButton.Click += (_, _) => SettingsRequested?.Invoke();
		bindButton.Click += (_, _) => BindRequested?.Invoke();
		copyChineseButton.Click += (_, _) => Copy(string.Join(Environment.NewLine, chat.Select(x => string.IsNullOrEmpty(x.Sender) ? x.Translation : $"{x.Sender}: {x.Translation}")));
		retry.Click += (_, _) => RetryRequested?.Invoke();
		cancel.Click += (_, _) => CancelRequested?.Invoke();
		generate.Click += (_, _) => ReplyRequested?.Invoke();
		copyKoreanButton.Click += (_, _) => Copy(korean.Text);
		clickThroughButton.Click += (_, _) => { locked = !locked; ApplyClickThrough(); };
		compactButton.Click += (_, _) => { SetCompactMode(true); CompactModeChanged?.Invoke(); };
		expandButton.Click += (_, _) => { SetCompactMode(false); CompactModeChanged?.Invoke(); };
		compactRefreshButton.Click += (_, _) => CaptureRequested?.Invoke();
		compactTranslateButton.Click += (_, _) => RetryRequested?.Invoke();
		compactClickThroughButton.Click += (_, _) => { locked = !locked; ApplyClickThrough(); };
		compactSendButton.Click += (_, _) => { if (isBusy) CancelRequested?.Invoke(); else ReplyRequested?.Invoke(); };
		compactReplyPreview.Click += (_, _) => { if (!string.IsNullOrWhiteSpace(korean.Text)) Copy(korean.Text); };
		compactInput.TextChanged += (_, _) =>
		{
			if (syncingChinese) return;
			syncingChinese = true;
			Chinese.Text = compactInput.Text;
			syncingChinese = false;
		};
		compactInput.KeyDown += (_, e) =>
		{
			if (e.KeyCode == Keys.Enter)
			{
				e.SuppressKeyPress = true;
				if (!isBusy) ReplyRequested?.Invoke();
			}
		};
		compactDrag.MouseDown += (_, e) => { if (e.Button == MouseButtons.Left) Ui.Drag(this); };
		compactBar.MouseDown += (_, e) => { if (e.Button == MouseButtons.Left) Ui.Drag(this); };
		toneTip.SetToolTip(compactAlpha, "调节背景不透明度（0% 为纯透明弹幕，文字保持清晰）");
		toneTip.SetToolTip(compactRefreshButton, "刷新 / 截图");
		toneTip.SetToolTip(compactTranslateButton, "全部翻译 / 重试");
		toneTip.SetToolTip(compactClickThroughButton, "窗口穿透（按 Alt+P 或左键点击托盘图标解锁）");
		toneTip.SetToolTip(expandButton, "恢复完整窗口");

		alpha.ValueChanged += (_, _) => { normalOpacity = alpha.Value; if (!compactMode) Opacity = alpha.Value / 100.0; };
		compactAlpha.ValueChanged += (_, _) => { compactBgOpacity = compactAlpha.Value; if (compactMode) SyncBackdrop(); };
		LocationChanged += (_, _) => SyncBackdrop();
		SizeChanged += (_, _) => SyncBackdrop();
		VisibleChanged += (_, _) => SyncBackdrop();
		Activated += (_, _) => SyncBackdrop();
		fontSize.ValueChanged += (_, _) =>
		{
			var nextBody = new Font(Font.FontFamily, (float)fontSize.Value);
			var nextMono = new Font("Consolas", (float)fontSize.Value);
			chatCards.Font = nextBody;
			korean.Font = nextBody;
			chineseBack.Font = nextBody;
			sequence.Font = nextMono;
			customBodyFont?.Dispose();
			customMonoFont?.Dispose();
			customBodyFont = nextBody;
			customMonoFont = nextMono;
		};
		original.CheckedChanged += (_, _) => chatCards.ShowOriginal = original.Checked;
		chatCards.TranslateItemRequested += idx => TranslateItemRequested?.Invoke(idx);

		WireFocusBorder(Chinese, chineseField);
		WireFocusBorder(korean, koreanField);
		WireFocusBorder(chineseBack, chineseBackField);
		WireFocusBorder(sequence, sequenceField);

		tabs.DrawItem += (_, e) =>
		{
			bool selected = e.Index == tabs.SelectedIndex;
			var rect = tabs.GetTabRect(e.Index);
			using var bg = new SolidBrush(selected ? Color.White : Ui.Canvas);
			e.Graphics.FillRectangle(bg, rect);
			TextRenderer.DrawText(e.Graphics, tabs.TabPages[e.Index].Text, Font, rect, selected ? Ui.Accent : Ui.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
			if (selected)
			{
				using var pen = new Pen(Ui.Accent, 3);
				e.Graphics.DrawLine(pen, rect.Left + 18, rect.Bottom - 3, rect.Right - 18, rect.Bottom - 3);
			}
		};

		replyScroll.SizeChanged += (_, _) =>
		{
			replyGrid.Width = Math.Max(1, replyScroll.ClientSize.Width - SystemInformation.VerticalScrollBarWidth);
			int width = Math.Max(150, replyScroll.ClientSize.Width - 45);
			help.MaximumSize = new Size(width, 0);
			Approved.MaximumSize = new Size(width, 0);
		};
		SizeChanged += (_, _) => { status.MaximumSize = target.MaximumSize = new Size(Math.Max(180, ClientSize.Width - 8), 0); };

		WindowMemory.Attach(this, "translation");
		Chinese.TextChanged += (_, _) =>
		{
			if (!syncingChinese)
			{
				syncingChinese = true;
				compactInput.Text = Chinese.Text;
				syncingChinese = false;
			}
			ClearReply();
			ReplyEdited?.Invoke();
		};
		Context.CheckedChanged += (_, _) => { ClearReply(); ReplyEdited?.Invoke(); };
		tone.SelectedIndexChanged += (_, _) => { ClearReply(); ReplyEdited?.Invoke(); ToneChanged?.Invoke(); };
		modeBox.SelectedIndexChanged += (_, _) => { if (!updatingMode) ModeChanged?.Invoke(); };
		memoryTabs.SelectedIndexChanged += (_, _) => { if (!updatingMemoryTabs && memoryTabs.SelectedIndex >= 0) MemoryTabChanged?.Invoke(memoryTabs.SelectedIndex); };
		autoRefresh.CheckedChanged += (_, _) => { if (!updatingMode) AutoRefreshChanged?.Invoke(); };
		chatOnly.CheckedChanged += (_, _) => { if (!updatingMode) ChatOnlyChanged?.Invoke(); };
		FormClosing += (_, e) => { if (!closing) { e.Cancel = true; Hide(); } };
	}

	private static void WireFocusBorder(Control input, Surface field)
	{
		input.Enter += (_, _) => field.Invalidate();
		input.Leave += (_, _) => field.Invalidate();
	}

	private static void EnableComboPadding(ComboBox box)
	{
		box.DrawMode = DrawMode.OwnerDrawFixed;
		box.DrawItem += (_, e) =>
		{
			e.DrawBackground();
			if (e.Index < 0 || e.Index >= box.Items.Count) return;
			bool selected = (e.State & DrawItemState.Selected) != 0 && (e.State & DrawItemState.ComboBoxEdit) == 0;
			var rect = new Rectangle(e.Bounds.X + 6, e.Bounds.Y, Math.Max(0, e.Bounds.Width - 8), e.Bounds.Height);
			var fore = selected ? SystemColors.HighlightText : Ui.Ink;
			TextRenderer.DrawText(e.Graphics, box.GetItemText(box.Items[e.Index]), e.Font ?? box.Font, rect, fore,
				TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
		};
	}

	private static void Copy(string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			try { Clipboard.SetText(value); }
			catch { MessageBox.Show("剪贴板忙，请再试一次。"); }
		}
	}

	internal void ShowPage(bool replyPage = false) { tabs.SelectedIndex = replyPage ? 1 : 0; Show(); Activate(); }
	internal void Status(string value)
	{
		status.Text = value;
		if (compactMode && string.IsNullOrWhiteSpace(korean.Text) && !string.IsNullOrWhiteSpace(value) && !value.EndsWith("已刷新", StringComparison.Ordinal))
		{
			compactReplyPreview.BackColor = Color.FromArgb(34, 39, 54);
			compactReplyPreview.ForeColor = Color.FromArgb(203, 213, 225);
			compactReplyPreview.Cursor = Cursors.Default;
			compactReplyPreview.Text = value;
			compactReplyPreview.Visible = true;
		}
	}
	internal void SetReplyTone(string? value) => tone.SelectedIndex = ReplyTones.Normalize(value) == ReplyTones.Normal ? 1 : 0;

	internal void SetChatSourceMode(string? value)
	{
		memoryMode = ChatSourceModes.IsMemory(value);
		updatingMode = true;
		modeBox.SelectedIndex = memoryMode ? 1 : 0;
		updatingMode = false;
		primaryAction.Text = memoryMode ? "↻ 读取聊天" : "＋ 截图翻译";
		compactRefreshButton.Text = memoryMode ? "↻" : "＋";
		UpdateTranslateButtonVisual();
		memoryTabBar.Visible = memoryMode;
		if (chat.Count == 0) RenderEmptyHint();
	}

	internal void SetAutoTranslating(bool active)
	{
		autoTranslating = active;
		UpdateTranslateButtonVisual();
	}

	private void UpdateTranslateButtonVisual()
	{
		if (memoryMode)
		{
			retry.Text = autoTranslating ? "停止自动翻译" : "全部翻译";
			compactTranslateButton.Text = autoTranslating ? "停译" : "全译";
			compactTranslateButton.BackColor = autoTranslating ? Color.FromArgb(22, 128, 78) : Color.FromArgb(40, 45, 62);
			compactTranslateButton.ForeColor = autoTranslating ? Color.White : Color.FromArgb(226, 232, 240);
		}
		else
		{
			retry.Text = "重试翻译";
			compactTranslateButton.Text = "重试";
			compactTranslateButton.BackColor = Color.FromArgb(40, 45, 62);
			compactTranslateButton.ForeColor = Color.FromArgb(226, 232, 240);
		}
	}

	internal void SetCompactMode(bool enabled)
	{
		if (compactMode == enabled) return;
		compactMode = enabled;
		SuspendLayout();
		if (enabled)
		{
			if (WindowState == FormWindowState.Normal) normalClientSize = ClientSize;
			normalOpacity = alpha.Value;
			tabs.SelectedIndex = 0;
			FormBorderStyle = FormBorderStyle.None;
			BackColor = OverlayChromeColor; // outer 5px resize border stays solid & grabbable
			root.BackColor = OverlayKeyColor;
			Padding = new Padding(5);
			root.Padding = new Padding(0);
			MinimumSize = new Size(220, 140);
			tabs.Visible = false;
			if (chatCards.Parent != root)
			{
				transTab.Controls.Remove(chatCards);
				root.Controls.Add(chatCards, 0, 3);
			}
			chatCards.OverlayMode = true;
			chatCards.Compact = true;
			if (WindowState == FormWindowState.Normal && (ClientSize.Width > 360 || ClientSize.Height > 340))
				ClientSize = new Size(Math.Min(ClientSize.Width, 320), Math.Min(ClientSize.Height, 260));
			Opacity = 1.0;
			TransparencyKey = OverlayKeyColor;
		}
		else
		{
			TransparencyKey = Color.Empty;
			backdrop.Hide();
			FormBorderStyle = FormBorderStyle.Sizable;
			BackColor = root.BackColor = Ui.Canvas;
			Padding = new Padding(0);
			root.Padding = new Padding(12);
			MinimumSize = new Size(440, 440);
			if (chatCards.Parent != transTab)
			{
				root.Controls.Remove(chatCards);
				transTab.Controls.Add(chatCards);
				transTab.Controls.SetChildIndex(chatCards, 0);
			}
			tabs.Visible = true;
			chatCards.OverlayMode = false;
			chatCards.Compact = false;
			if (WindowState == FormWindowState.Normal)
			{
				if (normalClientSize is Size prev)
					ClientSize = prev;
				else
				{
					float s = DeviceDpi / 96f;
					ClientSize = new Size((int)(580 * s), (int)(740 * s));
				}
			}
			Opacity = normalOpacity / 100.0;
		}
		compactBar.Visible = enabled;
		compactReplyPanel.Visible = enabled;
		header.Visible = !enabled;
		target.Visible = !enabled;
		transActions.Visible = !enabled;
		status.Visible = !enabled;
		appearance.Visible = !enabled;
		ResumeLayout(true);
		SyncBackdrop();
		Invalidate();
		if (locked) ApplyClickThrough();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		base.OnPaint(e);
		if (compactMode && compactBgOpacity > 0)
		{
			using var pen = new Pen(Color.FromArgb(62, 70, 96), 1f);
			e.Graphics.DrawRectangle(pen, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
		}
	}

	private void SyncBackdrop()
	{
		if (IsDisposed || backdrop.IsDisposed) return;
		if (compactMode)
		{
			var targetBack = compactBgOpacity <= 0 ? OverlayKeyColor : OverlayChromeColor;
			if (BackColor != targetBack) { BackColor = targetBack; Invalidate(); }
		}
		if (!compactMode || !Visible || WindowState == FormWindowState.Minimized || (locked && compactBgOpacity <= 0))
		{
			if (backdrop.Visible) backdrop.Hide();
			return;
		}
		backdrop.BackColor = OverlayKeyColor;
		// Keep a visually invisible 1/255 alpha floor when interactive so Windows hit-tests empty areas at 0% opacity.
		backdrop.Opacity = locked ? compactBgOpacity / 100.0 : Math.Max(compactBgOpacity / 100.0, 0.005);
		if (!backdrop.Visible) backdrop.Show();
		backdrop.SetClickThrough(locked);
		// Keep backdrop directly behind ResultForm in Z-order with identical bounds.
		Native.SetWindowPos(backdrop.Handle, Handle, Left, Top, Width, Height, 0x0010 | 0x0040);
	}

	internal int GetCompactResizeHitTest(Point clientPt)
	{
		if (!compactMode || locked) return 0;
		const int grip = 6;
		bool left = clientPt.X <= grip, right = clientPt.X >= ClientSize.Width - grip;
		bool top = clientPt.Y <= grip, bottom = clientPt.Y >= ClientSize.Height - grip;
		if (top && left) return 13;
		if (top && right) return 14;
		if (bottom && left) return 16;
		if (bottom && right) return 17;
		if (left) return 10;
		if (right) return 11;
		if (top) return 12;
		if (bottom) return 15;
		return 0;
	}

	internal void ForwardBackdropMouseMove(Point screenPoint)
	{
		if (!compactMode || locked) return;
		chatCards.HandleExternalMouseMove(screenPoint);
	}

	internal void ForwardBackdropMouseLeave()
	{
		if (!compactMode) return;
		chatCards.HandleExternalMouseLeave();
	}

	internal void ForwardBackdropMouseWheel(int delta)
	{
		if (!compactMode || locked) return;
		chatCards.ScrollOverlayByWheel(delta);
	}

	internal void ForwardBackdropMouseDown(Point screenPoint, MouseButtons button)
	{
		if (!compactMode || locked) return;
		if (chatCards.HandleExternalMouseDown(screenPoint, button)) return;
		if (button == MouseButtons.Left) Ui.Drag(this);
	}

	internal void ForwardBackdropMouseDoubleClick(Point screenPoint, MouseButtons button)
	{
		if (!compactMode || locked) return;
		chatCards.HandleExternalMouseDoubleClick(screenPoint, button);
	}

	protected override void WndProc(ref Message m)
	{
		if (m.Msg == 0x84 && compactMode && !locked) // WM_NCHITTEST on the 5px Form border
		{
			int ht = GetCompactResizeHitTest(PointToClient(Cursor.Position));
			if (ht != 0) { m.Result = (nint)ht; return; }
		}
		base.WndProc(ref m);
	}

	internal void SetAutoRefresh(bool enabled) { updatingMode = true; autoRefresh.Checked = enabled; updatingMode = false; }
	internal void SetChatOnly(bool enabled) { updatingMode = true; chatOnly.Checked = enabled; updatingMode = false; }

	internal void SetMemoryTabs(IReadOnlyList<string> labels, int selectedIndex)
	{
		updatingMemoryTabs = true;
		memoryTabs.Items.Clear();
		foreach (var label in labels) memoryTabs.Items.Add(label);
		if (labels.Count > 0) memoryTabs.SelectedIndex = Math.Clamp(selectedIndex, 0, labels.Count - 1);
		updatingMemoryTabs = false;
	}

	private void RenderEmptyHint() => chatCards.EmptyText = memoryMode
		? "当前为「内存直读」模式。\r\n\r\n点击「读取聊天」可直接读取聊天记录；点击单条卡片右侧「翻译」或双击即可单独翻译。"
		: "准备好阅读聊天了。\r\n\r\n点击「截图翻译」，框选游戏中的韩文聊天区域。";

	internal void SetTarget(string value) => target.Text = value;

	internal void SetChat(List<ChatLine> lines, bool scrollToBottom = true, bool forceScrollToBottom = false)
	{
		chat.Clear();
		chat.AddRange(lines);
		chatCards.EmptyText = memoryMode ? "未读取到聊天消息。" : "没有识别到聊天消息。";
		chatCards.SetItems(chat, scrollToBottom && memoryMode, forceScrollToBottom && memoryMode);
		if (Context.Checked) { ClearReply(); ReplyEdited?.Invoke(); }
	}

	internal void UpdateChatItem(int index, ChatLine updated)
	{
		if (index < 0 || index >= chat.Count) return;
		chat[index] = updated;
		chatCards.UpdateItem(index, updated);
		if (Context.Checked) { ClearReply(); ReplyEdited?.Invoke(); }
	}

	internal void SetReply(Reply value, string keys, bool canType)
	{
		korean.Text = value.Korean;
		chineseBack.Text = value.Chinese;
		sequence.Text = keys;
		Approved.Checked = canType;
		compactReplyPreview.BackColor = Color.FromArgb(26, 42, 48);
		compactReplyPreview.ForeColor = Color.FromArgb(110, 231, 183);
		compactReplyPreview.Cursor = Cursors.Hand;
		compactReplyPreview.Text = canType ? $"✓ {value.Korean}  ({shortcutLabel}输入 · 点击复制)" : value.Korean;
		compactReplyPreview.Visible = !string.IsNullOrWhiteSpace(value.Korean);
	}

	internal void ClearReply()
	{
		Approved.Checked = false;
		korean.Clear();
		chineseBack.Clear();
		sequence.Clear();
		compactReplyPreview.Text = "";
		compactReplyPreview.Visible = false;
	}

	internal void Busy(bool value)
	{
		isBusy = value;
		primaryAction.Enabled = compactRefreshButton.Enabled = compactTranslateButton.Enabled = modeBox.Enabled = memoryTabs.Enabled = generate.Enabled = retry.Enabled = !value;
		compactInput.Enabled = !value;
		compactSendButton.Enabled = true;
		compactSendButton.Text = value ? "取消" : "生成";
		compactSendButton.BackColor = value ? Color.FromArgb(185, 58, 72) : Color.FromArgb(83, 87, 222);
		compactSendButton.FlatAppearance.MouseOverBackColor = value ? Color.FromArgb(208, 72, 86) : Color.FromArgb(99, 102, 241);
		compactSendButton.FlatAppearance.MouseDownBackColor = value ? Color.FromArgb(156, 45, 58) : Color.FromArgb(54, 58, 177);
		cancel.Enabled = cancel.Visible = value;
	}
	internal void SetShortcut(string text) { shortcutLabel = text; Approved.Text = $"允许 {text} 自动输入（生成后自动勾选）"; }
	internal void Unlock() { if (locked) { locked = false; ApplyClickThrough(); } }
	internal void Shutdown() { closing = true; DisposeOwnedResources(); Close(); }

	private void DisposeOwnedResources()
	{
		if (backdrop is not null && !backdrop.IsDisposed) { backdrop.Close(); backdrop.Dispose(); }
		customBodyFont?.Dispose();
		customBodyFont = null;
		customMonoFont?.Dispose();
		customMonoFont = null;
	}

	private void ApplyClickThrough()
	{
		var style = Native.GetWindowLongPtr(Handle, -20).ToInt64();
		style = locked ? style | 0x20 | 0x80000 : style & ~0x20;
		Native.SetWindowLongPtr(Handle, -20, (nint)style);
		if (!compactMode)
			Native.SetLayeredWindowAttributes(Handle, 0, (byte)Math.Clamp((int)Math.Round(Opacity * 255), 51, 255), 2);
		Native.SetWindowPos(Handle, (nint)(-1), 0, 0, 0, 0, 0x0027);
		SyncBackdrop();
		Status(locked ? "已穿透：按 Alt+P、单击托盘图标或右键悬浮球解锁。" : "翻译窗已解锁。");
		ClickThroughChanged?.Invoke(locked);
	}
}

internal sealed class OverlayBackdrop : Form
{
	private readonly ResultForm owner;
	private bool clickThrough;

	protected override bool ShowWithoutActivation => true;
	protected override CreateParams CreateParams
	{
		get
		{
			var p = base.CreateParams;
			p.ExStyle |= 0x08000000 | 0x00000080 | 0x00080000; // WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW | WS_EX_LAYERED
			return p;
		}
	}

	internal OverlayBackdrop(ResultForm owner)
	{
		this.owner = owner;
		FormBorderStyle = FormBorderStyle.None;
		ShowInTaskbar = false;
		TopMost = true;
		StartPosition = FormStartPosition.Manual;
	}

	protected override void OnHandleCreated(EventArgs e)
	{
		base.OnHandleCreated(e);
		ApplyClickThroughStyle();
	}

	internal void SetClickThrough(bool value)
	{
		if (clickThrough == value) return;
		clickThrough = value;
		if (IsHandleCreated) ApplyClickThroughStyle();
	}

	private void ApplyClickThroughStyle()
	{
		var style = Native.GetWindowLongPtr(Handle, -20).ToInt64();
		style = clickThrough ? style | 0x20 | 0x80000 : (style | 0x80000) & ~0x20;
		Native.SetWindowLongPtr(Handle, -20, (nint)style);
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		base.OnMouseMove(e);
		if (clickThrough) return;
		int ht = owner.GetCompactResizeHitTest(e.Location);
		Cursor = ht switch
		{
			10 or 11 => Cursors.SizeWE,
			12 or 15 => Cursors.SizeNS,
			13 or 17 => Cursors.SizeNWSE,
			14 or 16 => Cursors.SizeNESW,
			_ => Cursors.Default
		};
		if (ht == 0) owner.ForwardBackdropMouseMove(Cursor.Position);
		else owner.ForwardBackdropMouseLeave();
	}

	protected override void OnMouseLeave(EventArgs e)
	{
		base.OnMouseLeave(e);
		Cursor = Cursors.Default;
		owner.ForwardBackdropMouseLeave();
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		base.OnMouseDown(e);
		if (clickThrough) return;
		if (e.Button == MouseButtons.Left)
		{
			int ht = owner.GetCompactResizeHitTest(e.Location);
			if (ht != 0)
			{
				Native.ReleaseCapture();
				Native.SendMessage(owner.Handle, 0xA1, (nint)ht, 0);
				return;
			}
		}
		owner.ForwardBackdropMouseDown(Cursor.Position, e.Button);
	}

	protected override void OnMouseDoubleClick(MouseEventArgs e)
	{
		base.OnMouseDoubleClick(e);
		if (clickThrough) return;
		if (owner.GetCompactResizeHitTest(e.Location) != 0) return;
		owner.ForwardBackdropMouseDoubleClick(Cursor.Position, e.Button);
	}

	protected override void WndProc(ref Message m)
	{
		if (m.Msg == 0x0021) // WM_MOUSEACTIVATE: never activate or rise above ResultForm
		{
			m.Result = (nint)3; // MA_NOACTIVATE
			return;
		}
		if (m.Msg == 0x020A && !clickThrough) // WM_MOUSEWHEEL
		{
			short delta = unchecked((short)((long)m.WParam >> 16));
			owner.ForwardBackdropMouseWheel(delta);
			m.Result = 0;
			return;
		}
		base.WndProc(ref m);
	}
}
