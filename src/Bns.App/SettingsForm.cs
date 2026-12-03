using Bns.Core;
namespace Bns.App;
internal sealed class SettingsForm:Form
{
    private readonly TextBox address=new(),key=new(){UseSystemPasswordChar=true},vision=new(),reply=new();
    private readonly CheckBox remember=new(){Text="保存 Key 到 Windows 凭据管理器",AutoSize=true};
    private readonly HotkeyCapture hotkey=new(){Width=210},captureHotkey=new(){Width=210,AccessibleName="自定义截图快捷键"};
    private readonly NumericUpDown speed=new(){Minimum=20,Maximum=300,Increment=5};
    private readonly Label status=new(){AutoSize=true,MaximumSize=new Size(580,0),Padding=new Padding(4,6,4,6)};
    private readonly Button save,test,delete,checkUpdates;
    private readonly CancellationTokenSource lifetime=new();
    private bool initializing=true,testing;
    private readonly Action<Settings,string> commit;
    private readonly Func<string,string> readKey;
    private readonly Action<string> deleteKey;
    private readonly ApiClient api;
    private readonly BubbleIconPicker iconPicker;
    internal SettingsForm(Settings settings,string activeKey,ApiClient api,Action<Settings,string> commit,Func<string,string> readKey,Action<string> deleteKey,Action updateRequested,Action repositoryRequested)
    {
        this.api=api;this.commit=commit;this.readKey=readKey;this.deleteKey=deleteKey;
        iconPicker=new BubbleIconPicker(settings);
        Text="豆奶剑灵翻译助手 · 设置 · "+AppVersion.Label;AutoScaleMode=AutoScaleMode.Dpi;Font=new Font("Microsoft YaHei UI",10);ClientSize=new Size(740,780);MinimumSize=new Size(480,360);StartPosition=FormStartPosition.CenterScreen;KeyPreview=true;
        BackColor=Ui.Canvas;ForeColor=Ui.Ink;ShowInTaskbar=true;TopMost=true;MaximizeBox=true;
        var root=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=3,Padding=new Padding(18)};
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));root.RowStyles.Add(new RowStyle(SizeType.Percent,100));root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var scroll=new Panel{Dock=DockStyle.Fill,AutoScroll=true,Margin=new Padding(0)};
        var grid=new TableLayoutPanel{Dock=DockStyle.Top,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,ColumnCount=2,RowCount=10,Padding=new Padding(16),BackColor=Color.White};
        for(int i=0;i<10;i++)grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,125));grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        void Row(int row,string caption,Control control) {grid.Controls.Add(Ui.Label(caption),0,row);control.Dock=DockStyle.Fill;control.Margin=new Padding(4,12,4,12);grid.Controls.Add(control is TextBox?Ui.Field(control):control,1,row);}
        address.Text=settings.BaseUrl;key.Text=activeKey;vision.Text=settings.VisionModel;reply.Text=settings.ReplyModel;remember.Checked=settings.RememberKey;
        Row(0,"悬浮图标",iconPicker);
        Row(1,"API 地址",address);
        var keyRow=new TableLayoutPanel{ColumnCount=2,AutoSize=true};keyRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));keyRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        key.Dock=DockStyle.Fill;var show=new CheckBox{Text="显示",AutoSize=true,Margin=new Padding(8,3,3,3)};show.CheckedChanged+=(_,_)=>key.UseSystemPasswordChar=!show.Checked;
        keyRow.Controls.Add(Ui.Field(key),0,0);keyRow.Controls.Add(show,1,0);Row(2,"API Key",keyRow);
        Row(3,"截图模型",vision);Row(4,"回复模型",reply);Row(5,"密钥保存",remember);
        hotkey.SetBinding(settings.Hotkey,settings.Modifiers);hotkey.Feedback=message=>status.Text=message;
        Control ShortcutRow(HotkeyCapture input,string hint)
        {
            // Give the field its own full-width row; flow layout can collapse a Dock=Fill field.
            var area=new TableLayoutPanel{ColumnCount=1,RowCount=2,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,Margin=new Padding(0)};
            area.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
            area.RowStyles.Add(new RowStyle(SizeType.AutoSize));area.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            input.MinimumSize=Size.Empty;
            var field=Ui.Field(input);field.Margin=new Padding(0);area.Controls.Add(field,0,0);
            var help=Ui.Label(hint);help.Margin=new Padding(0,6,0,0);help.Dock=DockStyle.Fill;area.Controls.Add(help,0,1);
            area.SizeChanged+=(_,_)=>help.MaximumSize=new Size(Math.Max(1,area.ClientSize.Width),0);
            return area;
        }
        Row(6,"输入启动键",ShortcutRow(hotkey,"点击上方输入框，按下新快捷键，再点击保存。"));
        captureHotkey.SetBinding(settings.CaptureHotkey,settings.CaptureModifiers);captureHotkey.Feedback=message=>status.Text=message;
        Row(7,"截图快捷键",ShortcutRow(captureHotkey,"默认 F9，直接框选翻译；点击上方可修改。"));
        speed.Value=Math.Clamp(settings.DelayMs,20,300);Row(8,"每键间隔(ms)",speed);
        var note=Ui.Label("改地址后需重新填写该地址的 Key。只有点击测试或保存后的实际请求才会使用它。\n连接测试会发送一张内置测试图片和一条测试文字，可能产生少量费用。");
        note.MaximumSize=new Size(430,0);Row(9,"提示",note);
        test=Ui.Button("测试两个模型",()=>_=Test());delete=Ui.Button("删除此地址的 Key",Delete);save=Ui.Button("保存",Save);
        save.Text="保存 (Ctrl+S)";Ui.Primary(save);
        var actions=new FlowLayoutPanel{AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,Dock=DockStyle.Top,WrapContents=true,Margin=new Padding(0)};
        actions.Controls.AddRange([save,Ui.Button("取消",Close),test,delete]);
        checkUpdates=Ui.Button("↻ 检查更新",updateRequested);
        var versionRow=new FlowLayoutPanel{AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,Dock=DockStyle.Fill,WrapContents=true};
        versionRow.Controls.AddRange([Ui.Label("当前版本："+AppVersion.Label),checkUpdates,Ui.Button("GitHub",repositoryRequested)]);
        var footer=new TableLayoutPanel{AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,Dock=DockStyle.Fill,ColumnCount=1,RowCount=3,Padding=new Padding(10),Margin=new Padding(0)};
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));for(int row=0;row<3;row++)footer.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        status.Text="填写完成后点击保存；窗口较小时，上方表单可滚动。";
        footer.Controls.Add(versionRow,0,0);footer.Controls.Add(status,0,1);footer.Controls.Add(actions,0,2);
        var card=new Surface{Dock=DockStyle.Top,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,Padding=new Padding(1)};card.Controls.Add(grid);scroll.Controls.Add(card);root.Controls.Add(Ui.Heading("偏好设置", "连接服务 · 快捷输入 · 悬浮图标"),0,0);root.Controls.Add(scroll,0,1);root.Controls.Add(footer,0,2);Controls.Add(root);Ui.Theme(this);status.ForeColor=Ui.Muted;status.Font=new Font(Font.FontFamily,9);
        scroll.SizeChanged+=(_,_)=>{card.Width=Math.Max(1,scroll.ClientSize.Width-SystemInformation.VerticalScrollBarWidth);grid.Width=Math.Max(1,card.ClientSize.Width-2);note.MaximumSize=new Size(Math.Max(100,grid.Width-165),0);status.MaximumSize=new Size(Math.Max(100,ClientSize.Width-45),0);};
        WindowMemory.Attach(this,"settings");
        address.TextChanged+=(_,_)=>{if(!initializing){key.Clear();status.Text="地址已修改，请填写此地址的 Key；也可离开地址栏读取已保存的 Key。";}};
        address.Leave+=(_,_)=>{if(string.IsNullOrEmpty(key.Text)){try{key.Text=readKey(ApiClient.Endpoint(address.Text));}catch{}}};
        initializing=false;
        FormClosed+=(_,_)=>lifetime.Cancel();
    }
    internal void UpdateChecking(bool value){checkUpdates.Enabled=!value;checkUpdates.Text=value?"正在检查…":"↻ 检查更新";}
    protected override bool ProcessCmdKey(ref Message msg,Keys keyData)
    {
        if(hotkey.ContainsFocus||captureHotkey.ContainsFocus)return base.ProcessCmdKey(ref msg,keyData);
        if(keyData==(Keys.Control|Keys.S)){if(!testing)Save();return true;}
        if(keyData==Keys.Escape){Close();return true;}
        return base.ProcessCmdKey(ref msg,keyData);
    }
    private Settings Draft()
    {
        var endpoint=ApiClient.Endpoint(address.Text);
        if(key.Text.Any(char.IsControl))throw new ArgumentException("Key 不能包含换行或控制字符。");
        if(string.IsNullOrWhiteSpace(vision.Text)||string.IsNullOrWhiteSpace(reply.Text))throw new ArgumentException("请填写两个模型名称。");
        HotkeyBinding.ValidatePair(hotkey.VirtualKey,hotkey.HotkeyModifiers,captureHotkey.VirtualKey,captureHotkey.HotkeyModifiers);
        return new Settings{BaseUrl=endpoint,VisionModel=vision.Text.Trim(),ReplyModel=reply.Text.Trim(),RememberKey=remember.Checked,
            Hotkey=hotkey.VirtualKey,Modifiers=hotkey.HotkeyModifiers,CaptureHotkey=captureHotkey.VirtualKey,CaptureModifiers=captureHotkey.HotkeyModifiers,DelayMs=(int)speed.Value,
            BubbleIconId=iconPicker.SelectedId,BubbleCustomFile=iconPicker.CustomFile};
    }
    private void Save()
    {
        string? created=null;
        try{
            var s=Draft();
            if(s.BubbleIconId==BubbleIconChoice.Custom&&iconPicker.PendingPng is byte[] png){
                created=BubbleIcons.Store(png);s=s with{BubbleCustomFile=created};
            }
            commit(s,key.Text.Trim());created=null;DialogResult=DialogResult.OK;Close();
        }catch(Exception e){if(created is not null)BubbleIcons.TryDelete(created);status.Text=Ui.Error(e);}
    }
    private void Delete(){try{deleteKey(ApiClient.Endpoint(address.Text));key.Clear();status.Text="该地址的已保存 Key 已删除。";}catch(Exception e){status.Text=Ui.Error(e);}}
    private async Task Test()
    {
        if(testing)return;
        try {
            var s=Draft();string testKey=key.Text.Trim();if(string.IsNullOrWhiteSpace(testKey))throw new ArgumentException("请填写 API Key。");
            testing=true;test.Enabled=save.Enabled=delete.Enabled=false;address.Enabled=key.Enabled=vision.Enabled=reply.Enabled=false;status.Text="测试截图模型…";
            using var bitmap=new Bitmap(360,90);using(var g=Graphics.FromImage(bitmap)){g.Clear(Color.White);g.DrawString("안녕하세요",new Font("Malgun Gothic",24),Brushes.Black,10,15);}
            using var mem=new MemoryStream();bitmap.Save(mem,System.Drawing.Imaging.ImageFormat.Png);
            await api.Translate(s.Api,testKey,mem.ToArray(),lifetime.Token);
            if(IsDisposed)return;status.Text="截图模型通过，正在测试回复模型…";
            await api.MakeReply(s.Api,testKey,"你好",null,lifetime.Token);
            if(!IsDisposed)status.Text="截图模型与回复模型均已返回有效数据，可以保存。";
        }catch(Exception e){if(!IsDisposed)status.Text=Ui.Error(e);}
        finally {testing=false;if(!IsDisposed){test.Enabled=save.Enabled=delete.Enabled=true;address.Enabled=key.Enabled=vision.Enabled=reply.Enabled=true;}}
    }
}
