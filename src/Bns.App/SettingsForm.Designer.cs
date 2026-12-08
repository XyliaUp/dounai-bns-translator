namespace Bns.App;

internal sealed partial class SettingsForm
{
    private System.ComponentModel.IContainer components = null;

    private TableLayoutPanel root = null!;
    private Panel scroll = null!;
    private Surface card = null!;
    private TableLayoutPanel grid = null!;
    private Label modeCaption = null!;
    private FlowLayoutPanel modeRow = null!;
    private RadioButton apiMode = null!;
    private RadioButton memoryMode = null!;
    private Label iconCaption = null!;
    private Panel iconPickerHost = null!;
    private Label addressCaption = null!;
    private Surface addressField = null!;
    private TextBox address = null!;
    private Label keyCaption = null!;
    private TableLayoutPanel keyRow = null!;
    private Surface keyField = null!;
    private TextBox key = null!;
    private CheckBox showKey = null!;
    private Label visionCaption = null!;
    private Surface visionField = null!;
    private TextBox vision = null!;
    private Label replyCaption = null!;
    private Surface replyField = null!;
    private TextBox reply = null!;
    private Label rememberCaption = null!;
    private CheckBox remember = null!;
    private Label hotkeyCaption = null!;
    private Surface hotkeyField = null!;
    private HotkeyCapture hotkey = null!;
    private Label captureHotkeyCaption = null!;
    private Surface captureHotkeyField = null!;
    private HotkeyCapture captureHotkey = null!;
    private Label speedCaption = null!;
    private TableLayoutPanel speedRow = null!;
    private NumericUpDown speed = null!;
    private Label speedUnit = null!;
    private TableLayoutPanel footer = null!;
    private FlowLayoutPanel versionRow = null!;
    private Label versionLabel = null!;
    private SoftButton checkUpdates = null!;
    private SoftButton githubButton = null!;
    private Label status = null!;
    private FlowLayoutPanel actions = null!;
    private SoftButton save = null!;
    private SoftButton cancelButton = null!;
    private SoftButton test = null!;
    private SoftButton delete = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            DisposeOwnedResources();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        root = new TableLayoutPanel();
        scroll = new Panel();
        card = new Surface();
        grid = new TableLayoutPanel();
        modeCaption = new Label();
        modeRow = new FlowLayoutPanel();
        apiMode = new RadioButton();
        memoryMode = new RadioButton();
        iconCaption = new Label();
        iconPickerHost = new Panel();
        addressCaption = new Label();
        addressField = new Surface();
        address = new TextBox();
        keyCaption = new Label();
        keyRow = new TableLayoutPanel();
        keyField = new Surface();
        key = new TextBox();
        showKey = new CheckBox();
        visionCaption = new Label();
        visionField = new Surface();
        vision = new TextBox();
        replyCaption = new Label();
        replyField = new Surface();
        reply = new TextBox();
        rememberCaption = new Label();
        remember = new CheckBox();
        hotkeyCaption = new Label();
        hotkeyField = new Surface();
        hotkey = new HotkeyCapture();
        captureHotkeyCaption = new Label();
        captureHotkeyField = new Surface();
        captureHotkey = new HotkeyCapture();
        speedCaption = new Label();
        speedRow = new TableLayoutPanel();
        speed = new NumericUpDown();
        speedUnit = new Label();
        footer = new TableLayoutPanel();
        versionRow = new FlowLayoutPanel();
        versionLabel = new Label();
        checkUpdates = new SoftButton();
        githubButton = new SoftButton();
        status = new Label();
        actions = new FlowLayoutPanel();
        save = new SoftButton();
        cancelButton = new SoftButton();
        test = new SoftButton();
        delete = new SoftButton();

        root.SuspendLayout();
        scroll.SuspendLayout();
        card.SuspendLayout();
        grid.SuspendLayout();
        modeRow.SuspendLayout();
        addressField.SuspendLayout();
        keyRow.SuspendLayout();
        keyField.SuspendLayout();
        visionField.SuspendLayout();
        replyField.SuspendLayout();
        hotkeyField.SuspendLayout();
        captureHotkeyField.SuspendLayout();
        speedRow.SuspendLayout();
        footer.SuspendLayout();
        versionRow.SuspendLayout();
        actions.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)speed).BeginInit();
        SuspendLayout();

        // modeCaption
        modeCaption.AutoSize = true;
        modeCaption.ForeColor = Color.FromArgb(104, 116, 139);
        modeCaption.Margin = new Padding(5, 10, 5, 7);
        modeCaption.Name = "modeCaption";
        modeCaption.Text = "数据获取";

        // apiMode
        apiMode.AutoSize = true;
        apiMode.Checked = true;
        apiMode.Margin = new Padding(0, 4, 16, 4);
        apiMode.Name = "apiMode";
        apiMode.TabStop = true;
        apiMode.Text = "截图识别";

        // memoryMode
        memoryMode.AutoSize = true;
        memoryMode.Margin = new Padding(0, 4, 0, 4);
        memoryMode.Name = "memoryMode";
        memoryMode.Text = "读取游戏内存";

        // modeRow
        modeRow.AutoSize = true;
        modeRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        modeRow.Controls.Add(apiMode);
        modeRow.Controls.Add(memoryMode);
        modeRow.Dock = DockStyle.Fill;
        modeRow.Margin = new Padding(4, 12, 4, 12);
        modeRow.Name = "modeRow";
        modeRow.WrapContents = true;

        // iconCaption
        iconCaption.AutoSize = true;
        iconCaption.ForeColor = Color.FromArgb(104, 116, 139);
        iconCaption.Margin = new Padding(5, 10, 5, 7);
        iconCaption.Name = "iconCaption";
        iconCaption.Text = "悬浮图标";

        // iconPickerHost
        iconPickerHost.AutoSize = true;
        iconPickerHost.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        iconPickerHost.Dock = DockStyle.Fill;
        iconPickerHost.Margin = new Padding(4, 12, 4, 12);
        iconPickerHost.Name = "iconPickerHost";

        // addressCaption
        addressCaption.AutoSize = true;
        addressCaption.ForeColor = Color.FromArgb(104, 116, 139);
        addressCaption.Margin = new Padding(5, 10, 5, 7);
        addressCaption.Name = "addressCaption";
        addressCaption.Text = "API 地址";

        // address
        address.BackColor = Color.White;
        address.BorderStyle = BorderStyle.None;
        address.Dock = DockStyle.Fill;
        address.ForeColor = Color.FromArgb(30, 39, 59);
        address.Margin = new Padding(0);
        address.Name = "address";

        // addressField
        addressField.AutoSize = true;
        addressField.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        addressField.BackColor = Color.White;
        addressField.Controls.Add(address);
        addressField.Dock = DockStyle.Fill;
        addressField.Margin = new Padding(4, 12, 4, 12);
        addressField.MinimumSize = new Size(0, 40);
        addressField.Name = "addressField";
        addressField.Padding = new Padding(10, 7, 10, 7);

        // keyCaption
        keyCaption.AutoSize = true;
        keyCaption.ForeColor = Color.FromArgb(104, 116, 139);
        keyCaption.Margin = new Padding(5, 10, 5, 7);
        keyCaption.Name = "keyCaption";
        keyCaption.Text = "API Key";

        // key
        key.BackColor = Color.White;
        key.BorderStyle = BorderStyle.None;
        key.Dock = DockStyle.Fill;
        key.ForeColor = Color.FromArgb(30, 39, 59);
        key.Margin = new Padding(0);
        key.Name = "key";
        key.UseSystemPasswordChar = true;

        // keyField
        keyField.AutoSize = true;
        keyField.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        keyField.BackColor = Color.White;
        keyField.Controls.Add(key);
        keyField.Dock = DockStyle.Fill;
        keyField.Margin = new Padding(0);
        keyField.MinimumSize = new Size(0, 40);
        keyField.Name = "keyField";
        keyField.Padding = new Padding(10, 7, 10, 7);

        // showKey
        showKey.AutoSize = true;
        showKey.Cursor = Cursors.Hand;
        showKey.ForeColor = Color.FromArgb(104, 116, 139);
        showKey.Margin = new Padding(8, 3, 3, 3);
        showKey.Name = "showKey";
        showKey.Text = "显示";

        // keyRow
        keyRow.AutoSize = true;
        keyRow.ColumnCount = 2;
        keyRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        keyRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        keyRow.Controls.Add(keyField, 0, 0);
        keyRow.Controls.Add(showKey, 1, 0);
        keyRow.Dock = DockStyle.Fill;
        keyRow.Margin = new Padding(4, 12, 4, 12);
        keyRow.Name = "keyRow";

        // visionCaption
        visionCaption.AutoSize = true;
        visionCaption.ForeColor = Color.FromArgb(104, 116, 139);
        visionCaption.Margin = new Padding(5, 10, 5, 7);
        visionCaption.Name = "visionCaption";
        visionCaption.Text = "截图模型";

        // vision
        vision.BackColor = Color.White;
        vision.BorderStyle = BorderStyle.None;
        vision.Dock = DockStyle.Fill;
        vision.ForeColor = Color.FromArgb(30, 39, 59);
        vision.Margin = new Padding(0);
        vision.Name = "vision";

        // visionField
        visionField.AutoSize = true;
        visionField.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        visionField.BackColor = Color.White;
        visionField.Controls.Add(vision);
        visionField.Dock = DockStyle.Fill;
        visionField.Margin = new Padding(4, 12, 4, 12);
        visionField.MinimumSize = new Size(0, 40);
        visionField.Name = "visionField";
        visionField.Padding = new Padding(10, 7, 10, 7);

        // replyCaption
        replyCaption.AutoSize = true;
        replyCaption.ForeColor = Color.FromArgb(104, 116, 139);
        replyCaption.Margin = new Padding(5, 10, 5, 7);
        replyCaption.Name = "replyCaption";
        replyCaption.Text = "回复模型";

        // reply
        reply.BackColor = Color.White;
        reply.BorderStyle = BorderStyle.None;
        reply.Dock = DockStyle.Fill;
        reply.ForeColor = Color.FromArgb(30, 39, 59);
        reply.Margin = new Padding(0);
        reply.Name = "reply";

        // replyField
        replyField.AutoSize = true;
        replyField.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        replyField.BackColor = Color.White;
        replyField.Controls.Add(reply);
        replyField.Dock = DockStyle.Fill;
        replyField.Margin = new Padding(4, 12, 4, 12);
        replyField.MinimumSize = new Size(0, 40);
        replyField.Name = "replyField";
        replyField.Padding = new Padding(10, 7, 10, 7);

        // rememberCaption
        rememberCaption.AutoSize = true;
        rememberCaption.ForeColor = Color.FromArgb(104, 116, 139);
        rememberCaption.Margin = new Padding(5, 10, 5, 7);
        rememberCaption.Name = "rememberCaption";
        rememberCaption.Text = "密钥保存";

        // remember
        remember.AutoSize = true;
        remember.Cursor = Cursors.Hand;
        remember.Dock = DockStyle.Fill;
        remember.ForeColor = Color.FromArgb(104, 116, 139);
        remember.Margin = new Padding(4, 12, 4, 12);
        remember.Name = "remember";
        remember.Text = "保存 Key 到 Windows 凭据管理器";

        // hotkeyCaption
        hotkeyCaption.AutoSize = true;
        hotkeyCaption.ForeColor = Color.FromArgb(104, 116, 139);
        hotkeyCaption.Margin = new Padding(5, 10, 5, 7);
        hotkeyCaption.Name = "hotkeyCaption";
        hotkeyCaption.Text = "输入启动键";

        // hotkey
        hotkey.BackColor = Color.White;
        hotkey.BorderStyle = BorderStyle.None;
        hotkey.Dock = DockStyle.Fill;
        hotkey.ForeColor = Color.FromArgb(30, 39, 59);
        hotkey.Margin = new Padding(0);
        hotkey.Name = "hotkey";

        // hotkeyField
        hotkeyField.AutoSize = true;
        hotkeyField.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        hotkeyField.BackColor = Color.White;
        hotkeyField.Controls.Add(hotkey);
        hotkeyField.Dock = DockStyle.Fill;
        hotkeyField.Margin = new Padding(4, 12, 4, 12);
        hotkeyField.MinimumSize = new Size(0, 40);
        hotkeyField.Name = "hotkeyField";
        hotkeyField.Padding = new Padding(10, 7, 10, 7);

        // captureHotkeyCaption
        captureHotkeyCaption.AutoSize = true;
        captureHotkeyCaption.ForeColor = Color.FromArgb(104, 116, 139);
        captureHotkeyCaption.Margin = new Padding(5, 10, 5, 7);
        captureHotkeyCaption.Name = "captureHotkeyCaption";
        captureHotkeyCaption.Text = "截图快捷键";

        // captureHotkey
        captureHotkey.AccessibleName = "自定义截图快捷键";
        captureHotkey.BackColor = Color.White;
        captureHotkey.BorderStyle = BorderStyle.None;
        captureHotkey.Dock = DockStyle.Fill;
        captureHotkey.ForeColor = Color.FromArgb(30, 39, 59);
        captureHotkey.Margin = new Padding(0);
        captureHotkey.Name = "captureHotkey";

        // captureHotkeyField
        captureHotkeyField.AutoSize = true;
        captureHotkeyField.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        captureHotkeyField.BackColor = Color.White;
        captureHotkeyField.Controls.Add(captureHotkey);
        captureHotkeyField.Dock = DockStyle.Fill;
        captureHotkeyField.Margin = new Padding(4, 12, 4, 12);
        captureHotkeyField.MinimumSize = new Size(0, 40);
        captureHotkeyField.Name = "captureHotkeyField";
        captureHotkeyField.Padding = new Padding(10, 7, 10, 7);

        // speedCaption
        speedCaption.AutoSize = true;
        speedCaption.ForeColor = Color.FromArgb(104, 116, 139);
        speedCaption.Margin = new Padding(5, 10, 5, 7);
        speedCaption.Name = "speedCaption";
        speedCaption.Text = "每键间隔";

        // speed
        speed.BackColor = Color.White;
        speed.BorderStyle = BorderStyle.FixedSingle;
        speed.Dock = DockStyle.Fill;
        speed.ForeColor = Color.FromArgb(30, 39, 59);
        speed.Increment = new decimal(new int[] { 5, 0, 0, 0 });
        speed.Margin = new Padding(0);
        speed.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
        speed.Minimum = new decimal(new int[] { 20, 0, 0, 0 });
        speed.Name = "speed";
        speed.Value = new decimal(new int[] { 55, 0, 0, 0 });

        // speedUnit
        speedUnit.AutoSize = true;
        speedUnit.ForeColor = Color.FromArgb(104, 116, 139);
        speedUnit.Margin = new Padding(8, 4, 0, 0);
        speedUnit.Name = "speedUnit";
        speedUnit.Text = "ms";

        // speedRow
        speedRow.AutoSize = true;
        speedRow.ColumnCount = 2;
        speedRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        speedRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        speedRow.Controls.Add(speed, 0, 0);
        speedRow.Controls.Add(speedUnit, 1, 0);
        speedRow.Dock = DockStyle.Fill;
        speedRow.Margin = new Padding(4, 12, 4, 12);
        speedRow.Name = "speedRow";

        // grid
        grid.AutoSize = true;
        grid.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        grid.BackColor = Color.White;
        grid.ColumnCount = 2;
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125F));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        grid.Controls.Add(modeCaption, 0, 0);
        grid.Controls.Add(modeRow, 1, 0);
        grid.Controls.Add(iconCaption, 0, 1);
        grid.Controls.Add(iconPickerHost, 1, 1);
        grid.Controls.Add(addressCaption, 0, 2);
        grid.Controls.Add(addressField, 1, 2);
        grid.Controls.Add(keyCaption, 0, 3);
        grid.Controls.Add(keyRow, 1, 3);
        grid.Controls.Add(visionCaption, 0, 4);
        grid.Controls.Add(visionField, 1, 4);
        grid.Controls.Add(replyCaption, 0, 5);
        grid.Controls.Add(replyField, 1, 5);
        grid.Controls.Add(rememberCaption, 0, 6);
        grid.Controls.Add(remember, 1, 6);
        grid.Controls.Add(hotkeyCaption, 0, 7);
        grid.Controls.Add(hotkeyField, 1, 7);
        grid.Controls.Add(captureHotkeyCaption, 0, 8);
        grid.Controls.Add(captureHotkeyField, 1, 8);
        grid.Controls.Add(speedCaption, 0, 9);
        grid.Controls.Add(speedRow, 1, 9);
        grid.Dock = DockStyle.Top;
        grid.Name = "grid";
        grid.Padding = new Padding(14, 10, 14, 10);
        grid.RowCount = 10;
        grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));


        // card
        card.AutoSize = true;
        card.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        card.BackColor = Color.White;
        card.Controls.Add(grid);
        card.Dock = DockStyle.Top;
        card.Name = "card";
        card.Padding = new Padding(1);

        // scroll
        scroll.AutoScroll = true;
        scroll.Controls.Add(card);
        scroll.Dock = DockStyle.Fill;
        scroll.Margin = new Padding(0);
        scroll.Name = "scroll";

        // versionLabel
        versionLabel.AutoSize = true;
        versionLabel.ForeColor = Color.FromArgb(104, 116, 139);
        versionLabel.Margin = new Padding(5, 10, 5, 7);
        versionLabel.Name = "versionLabel";
        versionLabel.Text = "当前版本";

        // checkUpdates
        checkUpdates.AutoSize = true;
        checkUpdates.BackColor = Color.White;
        checkUpdates.Cursor = Cursors.Hand;
        checkUpdates.FlatAppearance.BorderColor = Color.FromArgb(224, 229, 239);
        checkUpdates.FlatAppearance.MouseDownBackColor = Color.FromArgb(223, 226, 252);
        checkUpdates.FlatAppearance.MouseOverBackColor = Color.FromArgb(237, 239, 255);
        checkUpdates.FlatStyle = FlatStyle.Flat;
        checkUpdates.ForeColor = Color.FromArgb(30, 39, 59);
        checkUpdates.Margin = new Padding(4);
        checkUpdates.MinimumSize = new Size(76, 36);
        checkUpdates.Name = "checkUpdates";
        checkUpdates.Padding = new Padding(10, 4, 10, 4);
        checkUpdates.Text = "↻ 检查更新";

        // githubButton
        githubButton.AutoSize = true;
        githubButton.BackColor = Color.White;
        githubButton.Cursor = Cursors.Hand;
        githubButton.FlatAppearance.BorderColor = Color.FromArgb(224, 229, 239);
        githubButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(223, 226, 252);
        githubButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(237, 239, 255);
        githubButton.FlatStyle = FlatStyle.Flat;
        githubButton.ForeColor = Color.FromArgb(30, 39, 59);
        githubButton.Margin = new Padding(4);
        githubButton.MinimumSize = new Size(76, 36);
        githubButton.Name = "githubButton";
        githubButton.Padding = new Padding(10, 4, 10, 4);
        githubButton.Text = "GitHub";

        // versionRow
        versionRow.AutoSize = true;
        versionRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        versionRow.Controls.Add(versionLabel);
        versionRow.Controls.Add(checkUpdates);
        versionRow.Controls.Add(githubButton);
        versionRow.Dock = DockStyle.Fill;
        versionRow.Name = "versionRow";
        versionRow.WrapContents = true;

        // status
        status.AutoSize = true;
        status.Font = new Font("Microsoft YaHei UI", 9F);
        status.ForeColor = Color.FromArgb(104, 116, 139);
        status.MaximumSize = new Size(580, 0);
        status.Name = "status";
        status.Padding = new Padding(4, 6, 4, 6);
        status.Text = "填写完成后点击保存；窗口较小时，上方表单可滚动。";

        // save
        save.AutoSize = true;
        save.BackColor = Color.FromArgb(83, 87, 222);
        save.Cursor = Cursors.Hand;
        save.FlatAppearance.BorderColor = Color.FromArgb(83, 87, 222);
        save.FlatAppearance.MouseDownBackColor = Color.FromArgb(54, 58, 177);
        save.FlatAppearance.MouseOverBackColor = Color.FromArgb(67, 71, 199);
        save.FlatStyle = FlatStyle.Flat;
        save.ForeColor = Color.White;
        save.Margin = new Padding(4);
        save.MinimumSize = new Size(76, 36);
        save.Name = "save";
        save.Padding = new Padding(10, 4, 10, 4);
        save.Text = "保存 (Ctrl+S)";

        // cancelButton
        cancelButton.AutoSize = true;
        cancelButton.BackColor = Color.White;
        cancelButton.Cursor = Cursors.Hand;
        cancelButton.FlatAppearance.BorderColor = Color.FromArgb(224, 229, 239);
        cancelButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(223, 226, 252);
        cancelButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(237, 239, 255);
        cancelButton.FlatStyle = FlatStyle.Flat;
        cancelButton.ForeColor = Color.FromArgb(30, 39, 59);
        cancelButton.Margin = new Padding(4);
        cancelButton.MinimumSize = new Size(76, 36);
        cancelButton.Name = "cancelButton";
        cancelButton.Padding = new Padding(10, 4, 10, 4);
        cancelButton.Text = "取消";

        // test
        test.AutoSize = true;
        test.BackColor = Color.White;
        test.Cursor = Cursors.Hand;
        test.FlatAppearance.BorderColor = Color.FromArgb(224, 229, 239);
        test.FlatAppearance.MouseDownBackColor = Color.FromArgb(223, 226, 252);
        test.FlatAppearance.MouseOverBackColor = Color.FromArgb(237, 239, 255);
        test.FlatStyle = FlatStyle.Flat;
        test.ForeColor = Color.FromArgb(30, 39, 59);
        test.Margin = new Padding(4);
        test.MinimumSize = new Size(76, 36);
        test.Name = "test";
        test.Padding = new Padding(10, 4, 10, 4);
        test.Text = "测试两个模型";

        // delete
        delete.AutoSize = true;
        delete.BackColor = Color.White;
        delete.Cursor = Cursors.Hand;
        delete.FlatAppearance.BorderColor = Color.FromArgb(224, 229, 239);
        delete.FlatAppearance.MouseDownBackColor = Color.FromArgb(223, 226, 252);
        delete.FlatAppearance.MouseOverBackColor = Color.FromArgb(237, 239, 255);
        delete.FlatStyle = FlatStyle.Flat;
        delete.ForeColor = Color.FromArgb(30, 39, 59);
        delete.Margin = new Padding(4);
        delete.MinimumSize = new Size(76, 36);
        delete.Name = "delete";
        delete.Padding = new Padding(10, 4, 10, 4);
        delete.Text = "删除此地址的 Key";

        // actions
        actions.AutoSize = true;
        actions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        actions.Controls.Add(save);
        actions.Controls.Add(cancelButton);
        actions.Controls.Add(test);
        actions.Controls.Add(delete);
        actions.Dock = DockStyle.Fill;
        actions.Margin = new Padding(0);
        actions.Name = "actions";
        actions.WrapContents = true;

        // footer
        footer.AutoSize = true;
        footer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        footer.ColumnCount = 1;
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        footer.Controls.Add(versionRow, 0, 0);
        footer.Controls.Add(status, 0, 1);
        footer.Controls.Add(actions, 0, 2);
        footer.Dock = DockStyle.Fill;
        footer.Margin = new Padding(0);
        footer.Name = "footer";
        footer.Padding = new Padding(4, 8, 4, 2);
        footer.RowCount = 3;
        footer.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        footer.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        footer.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        // root
        root.ColumnCount = 1;
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        root.Controls.Add(scroll, 0, 0);
        root.Controls.Add(footer, 0, 1);
        root.Dock = DockStyle.Fill;
        root.Name = "root";
        root.Padding = new Padding(18, 14, 18, 12);
        root.RowCount = 2;
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        // SettingsForm
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(245, 247, 251);
        ClientSize = new Size(740, 780);
        Controls.Add(root);
        Font = new Font("Microsoft YaHei UI", 10F);
        ForeColor = Color.FromArgb(30, 39, 59);
        KeyPreview = true;
        MaximizeBox = true;
        MinimumSize = new Size(480, 360);
        Name = "SettingsForm";
        ShowInTaskbar = true;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "豆奶剑灵翻译助手 · 设置";
        TopMost = true;

        root.ResumeLayout(false);
        root.PerformLayout();
        scroll.ResumeLayout(false);
        scroll.PerformLayout();
        card.ResumeLayout(false);
        card.PerformLayout();
        grid.ResumeLayout(false);
        grid.PerformLayout();
        modeRow.ResumeLayout(false);
        modeRow.PerformLayout();
        addressField.ResumeLayout(false);
        addressField.PerformLayout();
        keyRow.ResumeLayout(false);
        keyRow.PerformLayout();
        keyField.ResumeLayout(false);
        keyField.PerformLayout();
        visionField.ResumeLayout(false);
        visionField.PerformLayout();
        replyField.ResumeLayout(false);
        replyField.PerformLayout();
        hotkeyField.ResumeLayout(false);
        hotkeyField.PerformLayout();
        captureHotkeyField.ResumeLayout(false);
        captureHotkeyField.PerformLayout();
        speedRow.ResumeLayout(false);
        speedRow.PerformLayout();
        footer.ResumeLayout(false);
        footer.PerformLayout();
        versionRow.ResumeLayout(false);
        versionRow.PerformLayout();
        actions.ResumeLayout(false);
        actions.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)speed).EndInit();
        ResumeLayout(false);
    }
}
