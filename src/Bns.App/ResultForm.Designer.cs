namespace Bns.App;

internal sealed partial class ResultForm
{
    private System.ComponentModel.IContainer components = null;

    private TableLayoutPanel root = null!;
    private FlowLayoutPanel compactBar = null!;
    private Label compactDrag = null!;
    private TrackBar compactAlpha = null!;
    private Button compactRefreshButton = null!;
    private Button compactTranslateButton = null!;
    private Button compactClickThroughButton = null!;
    private Button expandButton = null!;
    private TableLayoutPanel compactReplyPanel = null!;
    private Label compactReplyPreview = null!;
    private TableLayoutPanel compactInputRow = null!;
    private Panel compactInputBox = null!;
    private TextBox compactInput = null!;
    private Button compactSendButton = null!;
    private FlowLayoutPanel header = null!;
    private SoftButton primaryAction = null!;
    private ComboBox modeBox = null!;
    private SoftButton settingsButton = null!;
    private SoftButton bindButton = null!;
    private ToolTip toneTip = null!;
    private Label target = null!;
    private FlatTabControl tabs = null!;
    private TabPage transTab = null!;
    private FlowLayoutPanel memoryTabBar = null!;
    private ComboBox memoryTabs = null!;
    private CheckBox autoRefresh = null!;
    private CheckBox chatOnly = null!;
    private ChatCardList chatCards = null!;
    private FlowLayoutPanel transActions = null!;
    private CheckBox original = null!;
    private SoftButton copyChineseButton = null!;
    private SoftButton retry = null!;
    private SoftButton cancel = null!;
    private TabPage replyTab = null!;
    private Panel replyScroll = null!;
    private TableLayoutPanel replyGrid = null!;
    private FlowLayoutPanel toneRow = null!;
    private Label toneLabel = null!;
    private ComboBox tone = null!;
    private Label promptLabel = null!;
    private Surface chineseField = null!;
    internal TextBox Chinese = null!;
    internal CheckBox Context = null!;
    private FlowLayoutPanel genRow = null!;
    private SoftButton generate = null!;
    private SoftButton copyKoreanButton = null!;
    private Label koreanLabel = null!;
    private Surface koreanField = null!;
    private TextBox korean = null!;
    private Label chineseBackLabel = null!;
    private Surface chineseBackField = null!;
    private TextBox chineseBack = null!;
    private Label sequenceLabel = null!;
    private Surface sequenceField = null!;
    private TextBox sequence = null!;
    internal CheckBox Approved = null!;
    private Label help = null!;
    private Label status = null!;
    private FlowLayoutPanel appearance = null!;
    private Label alphaLabel = null!;
    private TrackBar alpha = null!;
    private Label sizeLabel = null!;
    private NumericUpDown fontSize = null!;
    private SoftButton clickThroughButton = null!;
    private SoftButton compactButton = null!;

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
        compactBar = new FlowLayoutPanel();
        compactDrag = new Label();
        compactAlpha = new TrackBar();
        compactRefreshButton = new Button();
        compactTranslateButton = new Button();
        compactClickThroughButton = new Button();
        expandButton = new Button();
        compactReplyPanel = new TableLayoutPanel();
        compactReplyPreview = new Label();
        compactInputRow = new TableLayoutPanel();
        compactInputBox = new Panel();
        compactInput = new TextBox();
        compactSendButton = new Button();
        header = new FlowLayoutPanel();
        primaryAction = new SoftButton();
        modeBox = new ComboBox();
        settingsButton = new SoftButton();
        bindButton = new SoftButton();
        toneTip = new ToolTip(components);
        target = new Label();
        tabs = new FlatTabControl();
        transTab = new TabPage();
        chatCards = new ChatCardList();
        memoryTabBar = new FlowLayoutPanel();
        memoryTabs = new ComboBox();
        autoRefresh = new CheckBox();
        chatOnly = new CheckBox();
        transActions = new FlowLayoutPanel();
        original = new CheckBox();
        copyChineseButton = new SoftButton();
        retry = new SoftButton();
        cancel = new SoftButton();
        replyTab = new TabPage();
        replyScroll = new Panel();
        replyGrid = new TableLayoutPanel();
        toneRow = new FlowLayoutPanel();
        toneLabel = new Label();
        tone = new ComboBox();
        promptLabel = new Label();
        chineseField = new Surface();
        Chinese = new TextBox();
        Context = new CheckBox();
        genRow = new FlowLayoutPanel();
        generate = new SoftButton();
        copyKoreanButton = new SoftButton();
        koreanLabel = new Label();
        koreanField = new Surface();
        korean = new TextBox();
        chineseBackLabel = new Label();
        chineseBackField = new Surface();
        chineseBack = new TextBox();
        sequenceLabel = new Label();
        sequenceField = new Surface();
        sequence = new TextBox();
        Approved = new CheckBox();
        help = new Label();
        status = new Label();
        appearance = new FlowLayoutPanel();
        alphaLabel = new Label();
        alpha = new TrackBar();
        sizeLabel = new Label();
        fontSize = new NumericUpDown();
        clickThroughButton = new SoftButton();
        compactButton = new SoftButton();

        root.SuspendLayout();
        compactBar.SuspendLayout();
        compactReplyPanel.SuspendLayout();
        compactInputRow.SuspendLayout();
        compactInputBox.SuspendLayout();
        header.SuspendLayout();
        tabs.SuspendLayout();
        transTab.SuspendLayout();
        memoryTabBar.SuspendLayout();
        transActions.SuspendLayout();
        replyTab.SuspendLayout();
        replyScroll.SuspendLayout();
        replyGrid.SuspendLayout();
        toneRow.SuspendLayout();
        chineseField.SuspendLayout();
        genRow.SuspendLayout();
        koreanField.SuspendLayout();
        chineseBackField.SuspendLayout();
        sequenceField.SuspendLayout();
        appearance.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)compactAlpha).BeginInit();
        ((System.ComponentModel.ISupportInitialize)alpha).BeginInit();
        ((System.ComponentModel.ISupportInitialize)fontSize).BeginInit();
        SuspendLayout();

        // compactDrag
        compactDrag.Anchor = AnchorStyles.Left;
        compactDrag.AutoSize = true;
        compactDrag.Cursor = Cursors.SizeAll;
        compactDrag.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
        compactDrag.ForeColor = Color.FromArgb(148, 163, 184);
        compactDrag.Margin = new Padding(2, 0, 4, 0);
        compactDrag.Name = "compactDrag";
        compactDrag.Text = "⋮⋮";

        // compactAlpha
        compactAlpha.Anchor = AnchorStyles.Left;
        compactAlpha.AutoSize = false;
        compactAlpha.BackColor = Color.FromArgb(28, 32, 44);
        compactAlpha.Margin = new Padding(0, 1, 6, 0);
        compactAlpha.Maximum = 95;
        compactAlpha.Minimum = 0;
        compactAlpha.Name = "compactAlpha";
        compactAlpha.Size = new Size(58, 20);
        compactAlpha.TickStyle = TickStyle.None;
        compactAlpha.Value = 65;

        // compactRefreshButton
        compactRefreshButton.Anchor = AnchorStyles.Left;
        compactRefreshButton.AutoSize = true;
        compactRefreshButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        compactRefreshButton.BackColor = Color.FromArgb(83, 87, 222);
        compactRefreshButton.Cursor = Cursors.Hand;
        compactRefreshButton.FlatAppearance.BorderSize = 0;
        compactRefreshButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(54, 58, 177);
        compactRefreshButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(99, 102, 241);
        compactRefreshButton.FlatStyle = FlatStyle.Flat;
        compactRefreshButton.Font = new Font("Microsoft YaHei UI", 8.5F);
        compactRefreshButton.ForeColor = Color.White;
        compactRefreshButton.Margin = new Padding(0, 0, 4, 0);
        compactRefreshButton.MinimumSize = new Size(28, 26);
        compactRefreshButton.Name = "compactRefreshButton";
        compactRefreshButton.Padding = new Padding(5, 2, 5, 2);
        compactRefreshButton.Text = "↻";

        // compactTranslateButton
        compactTranslateButton.Anchor = AnchorStyles.Left;
        compactTranslateButton.AutoSize = true;
        compactTranslateButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        compactTranslateButton.BackColor = Color.FromArgb(40, 45, 62);
        compactTranslateButton.Cursor = Cursors.Hand;
        compactTranslateButton.FlatAppearance.BorderSize = 0;
        compactTranslateButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 70, 96);
        compactTranslateButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 60, 84);
        compactTranslateButton.FlatStyle = FlatStyle.Flat;
        compactTranslateButton.Font = new Font("Microsoft YaHei UI", 8.5F);
        compactTranslateButton.ForeColor = Color.FromArgb(226, 232, 240);
        compactTranslateButton.Margin = new Padding(0, 0, 4, 0);
        compactTranslateButton.MinimumSize = new Size(42, 26);
        compactTranslateButton.Name = "compactTranslateButton";
        compactTranslateButton.Padding = new Padding(6, 2, 6, 2);
        compactTranslateButton.Text = "全译";

        // compactClickThroughButton
        compactClickThroughButton.Anchor = AnchorStyles.Left;
        compactClickThroughButton.AutoSize = true;
        compactClickThroughButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        compactClickThroughButton.BackColor = Color.FromArgb(40, 45, 62);
        compactClickThroughButton.Cursor = Cursors.Hand;
        compactClickThroughButton.FlatAppearance.BorderSize = 0;
        compactClickThroughButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 70, 96);
        compactClickThroughButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 60, 84);
        compactClickThroughButton.FlatStyle = FlatStyle.Flat;
        compactClickThroughButton.Font = new Font("Microsoft YaHei UI", 8.5F);
        compactClickThroughButton.ForeColor = Color.FromArgb(226, 232, 240);
        compactClickThroughButton.Margin = new Padding(0, 0, 4, 0);
        compactClickThroughButton.MinimumSize = new Size(42, 26);
        compactClickThroughButton.Name = "compactClickThroughButton";
        compactClickThroughButton.Padding = new Padding(6, 2, 6, 2);
        compactClickThroughButton.Text = "穿透";

        // expandButton
        expandButton.Anchor = AnchorStyles.Left;
        expandButton.AutoSize = true;
        expandButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        expandButton.BackColor = Color.FromArgb(40, 45, 62);
        expandButton.Cursor = Cursors.Hand;
        expandButton.FlatAppearance.BorderSize = 0;
        expandButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(62, 70, 96);
        expandButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 60, 84);
        expandButton.FlatStyle = FlatStyle.Flat;
        expandButton.Font = new Font("Microsoft YaHei UI", 8.5F);
        expandButton.ForeColor = Color.FromArgb(226, 232, 240);
        expandButton.Margin = new Padding(0);
        expandButton.MinimumSize = new Size(42, 26);
        expandButton.Name = "expandButton";
        expandButton.Padding = new Padding(6, 2, 6, 2);
        expandButton.Text = "完整";

        // compactReplyPreview
        compactReplyPreview.AutoEllipsis = true;
        compactReplyPreview.AutoSize = true;
        compactReplyPreview.BackColor = Color.FromArgb(26, 42, 48);
        compactReplyPreview.Cursor = Cursors.Hand;
        compactReplyPreview.Dock = DockStyle.Fill;
        compactReplyPreview.Font = new Font("Microsoft YaHei UI", 9F);
        compactReplyPreview.ForeColor = Color.FromArgb(110, 231, 183);
        compactReplyPreview.Margin = new Padding(0, 0, 0, 5);
        compactReplyPreview.Name = "compactReplyPreview";
        compactReplyPreview.Padding = new Padding(8, 5, 8, 5);
        compactReplyPreview.Visible = false;

        // compactInput
        compactInput.BackColor = Color.FromArgb(35, 40, 56);
        compactInput.BorderStyle = BorderStyle.None;
        compactInput.Dock = DockStyle.Fill;
        compactInput.Font = new Font("Microsoft YaHei UI", 9.5F);
        compactInput.ForeColor = Color.FromArgb(245, 247, 250);
        compactInput.Margin = new Padding(0);
        compactInput.MaxLength = 1500;
        compactInput.Name = "compactInput";
        compactInput.PlaceholderText = "输入中文回车生成韩文…";

        // compactInputBox
        compactInputBox.AutoSize = true;
        compactInputBox.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        compactInputBox.BackColor = Color.FromArgb(35, 40, 56);
        compactInputBox.Controls.Add(compactInput);
        compactInputBox.Dock = DockStyle.Fill;
        compactInputBox.Margin = new Padding(0, 0, 5, 0);
        compactInputBox.MinimumSize = new Size(0, 28);
        compactInputBox.Name = "compactInputBox";
        compactInputBox.Padding = new Padding(8, 5, 8, 5);

        // compactSendButton
        compactSendButton.AutoSize = true;
        compactSendButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        compactSendButton.BackColor = Color.FromArgb(83, 87, 222);
        compactSendButton.Cursor = Cursors.Hand;
        compactSendButton.Dock = DockStyle.Fill;
        compactSendButton.FlatAppearance.BorderSize = 0;
        compactSendButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(54, 58, 177);
        compactSendButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(99, 102, 241);
        compactSendButton.FlatStyle = FlatStyle.Flat;
        compactSendButton.Font = new Font("Microsoft YaHei UI", 8.5F);
        compactSendButton.ForeColor = Color.White;
        compactSendButton.Margin = new Padding(0);
        compactSendButton.MinimumSize = new Size(48, 28);
        compactSendButton.Name = "compactSendButton";
        compactSendButton.Padding = new Padding(8, 2, 8, 2);
        compactSendButton.Text = "生成";

        // compactInputRow
        compactInputRow.AutoSize = true;
        compactInputRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        compactInputRow.BackColor = Color.FromArgb(28, 32, 44);
        compactInputRow.ColumnCount = 2;
        compactInputRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        compactInputRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        compactInputRow.Controls.Add(compactInputBox, 0, 0);
        compactInputRow.Controls.Add(compactSendButton, 1, 0);
        compactInputRow.Dock = DockStyle.Fill;
        compactInputRow.Margin = new Padding(0);
        compactInputRow.Name = "compactInputRow";
        compactInputRow.RowCount = 1;
        compactInputRow.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        // compactReplyPanel
        compactReplyPanel.AutoSize = true;
        compactReplyPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        compactReplyPanel.BackColor = Color.FromArgb(28, 32, 44);
        compactReplyPanel.ColumnCount = 1;
        compactReplyPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        compactReplyPanel.Controls.Add(compactReplyPreview, 0, 0);
        compactReplyPanel.Controls.Add(compactInputRow, 0, 1);
        compactReplyPanel.Dock = DockStyle.Fill;
        compactReplyPanel.Margin = new Padding(0);
        compactReplyPanel.Name = "compactReplyPanel";
        compactReplyPanel.Padding = new Padding(5, 5, 5, 5);
        compactReplyPanel.RowCount = 2;
        compactReplyPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        compactReplyPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        compactReplyPanel.Visible = false;

        // compactBar
        compactBar.AutoSize = true;
        compactBar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        compactBar.BackColor = Color.FromArgb(28, 32, 44);
        compactBar.Controls.Add(compactDrag);
        compactBar.Controls.Add(compactAlpha);
        compactBar.Controls.Add(compactRefreshButton);
        compactBar.Controls.Add(compactTranslateButton);
        compactBar.Controls.Add(compactClickThroughButton);
        compactBar.Controls.Add(expandButton);
        compactBar.Dock = DockStyle.Fill;
        compactBar.Margin = new Padding(0);
        compactBar.Name = "compactBar";
        compactBar.Padding = new Padding(4, 3, 4, 3);
        compactBar.Visible = false;
        compactBar.WrapContents = false;

        // primaryAction
        primaryAction.AutoSize = true;
        primaryAction.BackColor = Color.FromArgb(83, 87, 222);
        primaryAction.Cursor = Cursors.Hand;
        primaryAction.FlatAppearance.BorderColor = Color.FromArgb(83, 87, 222);
        primaryAction.FlatAppearance.MouseDownBackColor = Color.FromArgb(54, 58, 177);
        primaryAction.FlatAppearance.MouseOverBackColor = Color.FromArgb(67, 71, 199);
        primaryAction.FlatStyle = FlatStyle.Flat;
        primaryAction.ForeColor = Color.White;
        primaryAction.Margin = new Padding(4);
        primaryAction.MinimumSize = new Size(76, 36);
        primaryAction.Name = "primaryAction";
        primaryAction.Padding = new Padding(10, 4, 10, 4);
        primaryAction.Text = "＋ 截图翻译";

        // modeBox
        modeBox.AccessibleName = "聊天获取方式";
        modeBox.DropDownStyle = ComboBoxStyle.DropDownList;
        modeBox.FormattingEnabled = true;
        modeBox.Items.AddRange(new object[] { "截图 API", "内存直读" });
        modeBox.Margin = new Padding(4, 7, 4, 4);
        modeBox.Name = "modeBox";
        modeBox.Width = 136;

        // settingsButton
        settingsButton.AutoSize = true;
        settingsButton.BackColor = Color.White;
        settingsButton.Cursor = Cursors.Hand;
        settingsButton.FlatAppearance.BorderColor = Color.FromArgb(224, 229, 239);
        settingsButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(223, 226, 252);
        settingsButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(237, 239, 255);
        settingsButton.FlatStyle = FlatStyle.Flat;
        settingsButton.ForeColor = Color.FromArgb(30, 39, 59);
        settingsButton.Margin = new Padding(4);
        settingsButton.MinimumSize = new Size(76, 36);
        settingsButton.Name = "settingsButton";
        settingsButton.Padding = new Padding(10, 4, 10, 4);
        settingsButton.Text = "设置";

        // bindButton
        bindButton.AutoSize = true;
        bindButton.BackColor = Color.White;
        bindButton.Cursor = Cursors.Hand;
        bindButton.FlatAppearance.BorderColor = Color.FromArgb(224, 229, 239);
        bindButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(223, 226, 252);
        bindButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(237, 239, 255);
        bindButton.FlatStyle = FlatStyle.Flat;
        bindButton.ForeColor = Color.FromArgb(30, 39, 59);
        bindButton.Margin = new Padding(4);
        bindButton.MinimumSize = new Size(76, 36);
        bindButton.Name = "bindButton";
        bindButton.Padding = new Padding(10, 4, 10, 4);
        bindButton.Text = "绑定游戏";

        // header
        header.AutoSize = true;
        header.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        header.BackColor = Color.FromArgb(245, 247, 251);
        header.Controls.Add(primaryAction);
        header.Controls.Add(modeBox);
        header.Controls.Add(settingsButton);
        header.Controls.Add(bindButton);
        header.Dock = DockStyle.Fill;
        header.Margin = new Padding(0);
        header.Name = "header";
        header.Padding = new Padding(0, 4, 0, 4);
        header.WrapContents = true;

        // target
        target.AutoSize = true;
        target.Dock = DockStyle.Fill;
        target.Font = new Font("Microsoft YaHei UI", 9F);
        target.ForeColor = Color.FromArgb(104, 116, 139);
        target.Margin = new Padding(0);
        target.MaximumSize = new Size(470, 0);
        target.Name = "target";
        target.Padding = new Padding(8, 10, 8, 12);
        target.Text = "未绑定游戏窗口";

        // chatCards
        chatCards.BackColor = Color.FromArgb(245, 247, 251);
        chatCards.Dock = DockStyle.Fill;
        chatCards.Font = new Font("Microsoft YaHei UI", 12F);
        chatCards.Margin = new Padding(0);
        chatCards.MinimumSize = new Size(0, 100);
        chatCards.Name = "chatCards";

        // memoryTabs
        memoryTabs.AccessibleName = "游戏聊天页签";
        memoryTabs.Anchor = AnchorStyles.Left;
        memoryTabs.DropDownStyle = ComboBoxStyle.DropDownList;
        memoryTabs.FormattingEnabled = true;
        memoryTabs.Margin = new Padding(0, 2, 10, 2);
        memoryTabs.Name = "memoryTabs";
        memoryTabs.Width = 170;

        // autoRefresh
        autoRefresh.Anchor = AnchorStyles.Left;
        autoRefresh.AutoSize = true;
        autoRefresh.Cursor = Cursors.Hand;
        autoRefresh.ForeColor = Color.FromArgb(104, 116, 139);
        autoRefresh.Margin = new Padding(0, 2, 10, 2);
        autoRefresh.Name = "autoRefresh";
        autoRefresh.Text = "自动刷新";

        // chatOnly
        chatOnly.Anchor = AnchorStyles.Left;
        chatOnly.AutoSize = true;
        chatOnly.Checked = true;
        chatOnly.CheckState = CheckState.Checked;
        chatOnly.Cursor = Cursors.Hand;
        chatOnly.ForeColor = Color.FromArgb(104, 116, 139);
        chatOnly.Margin = new Padding(0, 2, 0, 2);
        chatOnly.Name = "chatOnly";
        chatOnly.Text = "只显示聊天";

        // memoryTabBar
        memoryTabBar.AutoSize = true;
        memoryTabBar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        memoryTabBar.Controls.Add(memoryTabs);
        memoryTabBar.Controls.Add(autoRefresh);
        memoryTabBar.Controls.Add(chatOnly);
        memoryTabBar.Dock = DockStyle.Top;
        memoryTabBar.Name = "memoryTabBar";
        memoryTabBar.Padding = new Padding(0, 0, 0, 8);
        memoryTabBar.Visible = false;
        memoryTabBar.WrapContents = true;

        // original
        original.Anchor = AnchorStyles.Left;
        original.AutoSize = true;
        original.Cursor = Cursors.Hand;
        original.Font = new Font("Microsoft YaHei UI", 9F);
        original.ForeColor = Color.FromArgb(104, 116, 139);
        original.Margin = new Padding(0, 0, 10, 0);
        original.Name = "original";
        original.Text = "同时显示韩文原文";

        // copyChineseButton
        copyChineseButton.Anchor = AnchorStyles.Left;
        copyChineseButton.AutoSize = true;
        copyChineseButton.BackColor = Color.White;
        copyChineseButton.Cursor = Cursors.Hand;
        copyChineseButton.FlatAppearance.BorderColor = Color.FromArgb(224, 229, 239);
        copyChineseButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(223, 226, 252);
        copyChineseButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(237, 239, 255);
        copyChineseButton.FlatStyle = FlatStyle.Flat;
        copyChineseButton.Font = new Font("Microsoft YaHei UI", 9F);
        copyChineseButton.ForeColor = Color.FromArgb(30, 39, 59);
        copyChineseButton.Margin = new Padding(0, 0, 8, 0);
        copyChineseButton.MinimumSize = new Size(64, 30);
        copyChineseButton.Name = "copyChineseButton";
        copyChineseButton.Padding = new Padding(8, 2, 8, 2);
        copyChineseButton.Text = "复制中文";

        // retry
        retry.Anchor = AnchorStyles.Left;
        retry.AutoSize = true;
        retry.BackColor = Color.White;
        retry.Cursor = Cursors.Hand;
        retry.FlatAppearance.BorderColor = Color.FromArgb(224, 229, 239);
        retry.FlatAppearance.MouseDownBackColor = Color.FromArgb(223, 226, 252);
        retry.FlatAppearance.MouseOverBackColor = Color.FromArgb(237, 239, 255);
        retry.FlatStyle = FlatStyle.Flat;
        retry.Font = new Font("Microsoft YaHei UI", 9F);
        retry.ForeColor = Color.FromArgb(30, 39, 59);
        retry.Margin = new Padding(0, 0, 8, 0);
        retry.MinimumSize = new Size(64, 30);
        retry.Name = "retry";
        retry.Padding = new Padding(8, 2, 8, 2);
        retry.Text = "重试翻译";

        // cancel
        cancel.Anchor = AnchorStyles.Left;
        cancel.AutoSize = true;
        cancel.BackColor = Color.White;
        cancel.Cursor = Cursors.Hand;
        cancel.FlatAppearance.BorderColor = Color.FromArgb(224, 229, 239);
        cancel.FlatAppearance.MouseDownBackColor = Color.FromArgb(223, 226, 252);
        cancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(237, 239, 255);
        cancel.FlatStyle = FlatStyle.Flat;
        cancel.Font = new Font("Microsoft YaHei UI", 9F);
        cancel.ForeColor = Color.FromArgb(30, 39, 59);
        cancel.Margin = new Padding(0);
        cancel.MinimumSize = new Size(64, 30);
        cancel.Name = "cancel";
        cancel.Padding = new Padding(8, 2, 8, 2);
        cancel.Text = "取消请求";
        cancel.Visible = false;

        // transActions
        transActions.AutoSize = true;
        transActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        transActions.Controls.Add(original);
        transActions.Controls.Add(copyChineseButton);
        transActions.Controls.Add(retry);
        transActions.Controls.Add(cancel);
        transActions.Dock = DockStyle.Bottom;
        transActions.Name = "transActions";
        transActions.Padding = new Padding(0, 8, 0, 0);

        // transTab
        transTab.BackColor = Color.White;
        transTab.Controls.Add(chatCards);
        transTab.Controls.Add(memoryTabBar);
        transTab.Controls.Add(transActions);
        transTab.Name = "transTab";
        transTab.Padding = new Padding(16);
        transTab.Text = "聊天翻译";

        // toneLabel
        toneLabel.AutoSize = true;
        toneLabel.ForeColor = Color.FromArgb(104, 116, 139);
        toneLabel.Margin = new Padding(5, 10, 5, 7);
        toneLabel.Name = "toneLabel";
        toneLabel.Text = "回复语气";

        // tone
        tone.AccessibleName = "回复语气";
        tone.DropDownStyle = ComboBoxStyle.DropDownList;
        tone.FormattingEnabled = true;
        tone.Items.AddRange(new object[] { "礼貌敬语", "正常对话" });
        tone.Name = "tone";
        tone.Width = 175;

        // toneRow
        toneRow.AutoSize = true;
        toneRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        toneRow.Controls.Add(toneLabel);
        toneRow.Controls.Add(tone);
        toneRow.Dock = DockStyle.Fill;
        toneRow.Margin = new Padding(0, 0, 0, 8);
        toneRow.Name = "toneRow";
        toneRow.WrapContents = true;

        // promptLabel
        promptLabel.AutoSize = true;
        promptLabel.ForeColor = Color.FromArgb(104, 116, 139);
        promptLabel.Margin = new Padding(5, 10, 5, 7);
        promptLabel.Name = "promptLabel";
        promptLabel.Text = "你想说的中文";

        // Chinese
        Chinese.BackColor = Color.White;
        Chinese.BorderStyle = BorderStyle.None;
        Chinese.Dock = DockStyle.Fill;
        Chinese.Font = new Font("Microsoft YaHei UI", 11F);
        Chinese.ForeColor = Color.FromArgb(30, 39, 59);
        Chinese.Margin = new Padding(0);
        Chinese.MaxLength = 1500;
        Chinese.Multiline = true;
        Chinese.Name = "Chinese";
        Chinese.ScrollBars = ScrollBars.Vertical;

        // chineseField
        chineseField.BackColor = Color.White;
        chineseField.Controls.Add(Chinese);
        chineseField.Dock = DockStyle.Fill;
        chineseField.Height = 96;
        chineseField.Margin = new Padding(3, 2, 3, 8);
        chineseField.MinimumSize = new Size(0, 96);
        chineseField.Name = "chineseField";
        chineseField.Padding = new Padding(10, 7, 10, 7);

        // Context
        Context.AutoSize = true;
        Context.Cursor = Cursors.Hand;
        Context.ForeColor = Color.FromArgb(104, 116, 139);
        Context.Margin = new Padding(4, 4, 4, 8);
        Context.Name = "Context";
        Context.Text = "结合刚才聊天";

        // generate
        generate.AutoSize = true;
        generate.BackColor = Color.FromArgb(83, 87, 222);
        generate.Cursor = Cursors.Hand;
        generate.FlatAppearance.BorderColor = Color.FromArgb(83, 87, 222);
        generate.FlatAppearance.MouseDownBackColor = Color.FromArgb(54, 58, 177);
        generate.FlatAppearance.MouseOverBackColor = Color.FromArgb(67, 71, 199);
        generate.FlatStyle = FlatStyle.Flat;
        generate.ForeColor = Color.White;
        generate.Margin = new Padding(4);
        generate.MinimumSize = new Size(76, 36);
        generate.Name = "generate";
        generate.Padding = new Padding(10, 4, 10, 4);
        generate.Text = "生成韩文回复";

        // copyKoreanButton
        copyKoreanButton.AutoSize = true;
        copyKoreanButton.BackColor = Color.White;
        copyKoreanButton.Cursor = Cursors.Hand;
        copyKoreanButton.FlatAppearance.BorderColor = Color.FromArgb(224, 229, 239);
        copyKoreanButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(223, 226, 252);
        copyKoreanButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(237, 239, 255);
        copyKoreanButton.FlatStyle = FlatStyle.Flat;
        copyKoreanButton.ForeColor = Color.FromArgb(30, 39, 59);
        copyKoreanButton.Margin = new Padding(4);
        copyKoreanButton.MinimumSize = new Size(76, 36);
        copyKoreanButton.Name = "copyKoreanButton";
        copyKoreanButton.Padding = new Padding(10, 4, 10, 4);
        copyKoreanButton.Text = "复制韩文";

        // genRow
        genRow.AutoSize = true;
        genRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        genRow.Controls.Add(generate);
        genRow.Controls.Add(copyKoreanButton);
        genRow.Dock = DockStyle.Fill;
        genRow.Name = "genRow";
        genRow.WrapContents = true;

        // koreanLabel
        koreanLabel.AutoSize = true;
        koreanLabel.ForeColor = Color.FromArgb(104, 116, 139);
        koreanLabel.Margin = new Padding(5, 10, 5, 7);
        koreanLabel.Name = "koreanLabel";
        koreanLabel.Text = "韩文回复";

        // korean
        korean.BackColor = Color.White;
        korean.BorderStyle = BorderStyle.None;
        korean.Dock = DockStyle.Fill;
        korean.Font = new Font("Microsoft YaHei UI", 12F);
        korean.ForeColor = Color.FromArgb(30, 39, 59);
        korean.Margin = new Padding(0);
        korean.Multiline = true;
        korean.Name = "korean";
        korean.ReadOnly = true;
        korean.ScrollBars = ScrollBars.Vertical;

        // koreanField
        koreanField.BackColor = Color.White;
        koreanField.Controls.Add(korean);
        koreanField.Dock = DockStyle.Fill;
        koreanField.Height = 90;
        koreanField.Margin = new Padding(3, 2, 3, 8);
        koreanField.MinimumSize = new Size(0, 90);
        koreanField.Name = "koreanField";
        koreanField.Padding = new Padding(10, 7, 10, 7);

        // chineseBackLabel
        chineseBackLabel.AutoSize = true;
        chineseBackLabel.ForeColor = Color.FromArgb(104, 116, 139);
        chineseBackLabel.Margin = new Padding(5, 10, 5, 7);
        chineseBackLabel.Name = "chineseBackLabel";
        chineseBackLabel.Text = "中文回译";

        // chineseBack
        chineseBack.BackColor = Color.White;
        chineseBack.BorderStyle = BorderStyle.None;
        chineseBack.Dock = DockStyle.Fill;
        chineseBack.Font = new Font("Microsoft YaHei UI", 12F);
        chineseBack.ForeColor = Color.FromArgb(30, 39, 59);
        chineseBack.Margin = new Padding(0);
        chineseBack.Multiline = true;
        chineseBack.Name = "chineseBack";
        chineseBack.ReadOnly = true;
        chineseBack.ScrollBars = ScrollBars.Vertical;

        // chineseBackField
        chineseBackField.BackColor = Color.White;
        chineseBackField.Controls.Add(chineseBack);
        chineseBackField.Dock = DockStyle.Fill;
        chineseBackField.Height = 78;
        chineseBackField.Margin = new Padding(3, 2, 3, 8);
        chineseBackField.MinimumSize = new Size(0, 78);
        chineseBackField.Name = "chineseBackField";
        chineseBackField.Padding = new Padding(10, 7, 10, 7);

        // sequenceLabel
        sequenceLabel.AutoSize = true;
        sequenceLabel.ForeColor = Color.FromArgb(104, 116, 139);
        sequenceLabel.Margin = new Padding(5, 10, 5, 7);
        sequenceLabel.Name = "sequenceLabel";
        sequenceLabel.Text = "按键顺序（标准韩文 두벌식）";

        // sequence
        sequence.BackColor = Color.White;
        sequence.BorderStyle = BorderStyle.None;
        sequence.Dock = DockStyle.Fill;
        sequence.Font = new Font("Consolas", 12F);
        sequence.ForeColor = Color.FromArgb(30, 39, 59);
        sequence.Margin = new Padding(0);
        sequence.Multiline = true;
        sequence.Name = "sequence";
        sequence.ReadOnly = true;
        sequence.ScrollBars = ScrollBars.Vertical;

        // sequenceField
        sequenceField.BackColor = Color.White;
        sequenceField.Controls.Add(sequence);
        sequenceField.Dock = DockStyle.Fill;
        sequenceField.Height = 124;
        sequenceField.Margin = new Padding(3, 2, 3, 8);
        sequenceField.MinimumSize = new Size(0, 124);
        sequenceField.Name = "sequenceField";
        sequenceField.Padding = new Padding(10, 7, 10, 7);

        // Approved
        Approved.AutoSize = true;
        Approved.Cursor = Cursors.Hand;
        Approved.ForeColor = Color.FromArgb(104, 116, 139);
        Approved.Margin = new Padding(4, 10, 4, 8);
        Approved.Name = "Approved";
        Approved.Text = "允许热键输入（生成后自动勾选）";

        // help
        help.AutoSize = true;
        help.ForeColor = Color.FromArgb(104, 116, 139);
        help.Margin = new Padding(5, 10, 5, 7);
        help.MaximumSize = new Size(430, 0);
        help.Name = "help";
        help.Text = "先打开游戏聊天输入框并切到韩文；Esc 停止，回车自行发送。";

        // replyGrid
        replyGrid.AutoSize = true;
        replyGrid.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        replyGrid.ColumnCount = 1;
        replyGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        replyGrid.Controls.Add(toneRow, 0, 0);
        replyGrid.Controls.Add(promptLabel, 0, 1);
        replyGrid.Controls.Add(chineseField, 0, 2);
        replyGrid.Controls.Add(Context, 0, 3);
        replyGrid.Controls.Add(genRow, 0, 4);
        replyGrid.Controls.Add(koreanLabel, 0, 5);
        replyGrid.Controls.Add(koreanField, 0, 6);
        replyGrid.Controls.Add(chineseBackLabel, 0, 7);
        replyGrid.Controls.Add(chineseBackField, 0, 8);
        replyGrid.Controls.Add(sequenceLabel, 0, 9);
        replyGrid.Controls.Add(sequenceField, 0, 10);
        replyGrid.Controls.Add(Approved, 0, 11);
        replyGrid.Controls.Add(help, 0, 12);
        replyGrid.Dock = DockStyle.Top;
        replyGrid.Name = "replyGrid";
        replyGrid.Padding = new Padding(16);
        replyGrid.RowCount = 13;
        replyGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        replyGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        replyGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        replyGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        replyGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        replyGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        replyGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        replyGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        replyGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        replyGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        replyGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        replyGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        replyGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        // replyScroll
        replyScroll.AutoScroll = true;
        replyScroll.BackColor = Color.White;
        replyScroll.Controls.Add(replyGrid);
        replyScroll.Dock = DockStyle.Fill;
        replyScroll.Name = "replyScroll";

        // replyTab
        replyTab.BackColor = Color.White;
        replyTab.Controls.Add(replyScroll);
        replyTab.Name = "replyTab";
        replyTab.Text = "撰写回复";

        // tabs
        tabs.Controls.Add(transTab);
        tabs.Controls.Add(replyTab);
        tabs.Dock = DockStyle.Fill;
        tabs.DrawMode = TabDrawMode.OwnerDrawFixed;
        tabs.ItemSize = new Size(150, 42);
        tabs.Name = "tabs";
        tabs.SizeMode = TabSizeMode.Fixed;

        // status
        status.AutoSize = true;
        status.Dock = DockStyle.Fill;
        status.Font = new Font("Microsoft YaHei UI", 9F);
        status.ForeColor = Color.FromArgb(104, 116, 139);
        status.Margin = new Padding(0);
        status.MaximumSize = new Size(470, 0);
        status.Name = "status";
        status.Padding = new Padding(8, 10, 8, 4);
        status.Text = "就绪 · 点击悬浮按钮框选截图；右键悬浮按钮可打开设置。";

        // alphaLabel
        alphaLabel.Anchor = AnchorStyles.Left;
        alphaLabel.AutoSize = true;
        alphaLabel.Font = new Font("Microsoft YaHei UI", 9F);
        alphaLabel.ForeColor = Color.FromArgb(104, 116, 139);
        alphaLabel.Margin = new Padding(0, 0, 6, 0);
        alphaLabel.Name = "alphaLabel";
        alphaLabel.Text = "不透明度";

        // alpha
        alpha.Anchor = AnchorStyles.Left;
        alpha.AutoSize = false;
        alpha.Margin = new Padding(0, 3, 12, 0);
        alpha.Maximum = 100;
        alpha.Minimum = 20;
        alpha.Name = "alpha";
        alpha.Size = new Size(90, 24);
        alpha.TickStyle = TickStyle.None;
        alpha.Value = 100;

        // sizeLabel
        sizeLabel.Anchor = AnchorStyles.Left;
        sizeLabel.AutoSize = true;
        sizeLabel.Font = new Font("Microsoft YaHei UI", 9F);
        sizeLabel.ForeColor = Color.FromArgb(104, 116, 139);
        sizeLabel.Margin = new Padding(0, 0, 6, 0);
        sizeLabel.Name = "sizeLabel";
        sizeLabel.Text = "字号";

        // fontSize
        fontSize.Anchor = AnchorStyles.Left;
        fontSize.BackColor = Color.White;
        fontSize.BorderStyle = BorderStyle.FixedSingle;
        fontSize.Font = new Font("Microsoft YaHei UI", 9F);
        fontSize.ForeColor = Color.FromArgb(30, 39, 59);
        fontSize.Margin = new Padding(0, 0, 12, 0);
        fontSize.Maximum = new decimal(new int[] { 28, 0, 0, 0 });
        fontSize.Minimum = new decimal(new int[] { 12, 0, 0, 0 });
        fontSize.Name = "fontSize";
        fontSize.Value = new decimal(new int[] { 12, 0, 0, 0 });
        fontSize.Width = 54;

        // clickThroughButton
        clickThroughButton.Anchor = AnchorStyles.Left;
        clickThroughButton.AutoSize = true;
        clickThroughButton.BackColor = Color.White;
        clickThroughButton.Cursor = Cursors.Hand;
        clickThroughButton.FlatAppearance.BorderColor = Color.FromArgb(224, 229, 239);
        clickThroughButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(223, 226, 252);
        clickThroughButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(237, 239, 255);
        clickThroughButton.FlatStyle = FlatStyle.Flat;
        clickThroughButton.Font = new Font("Microsoft YaHei UI", 9F);
        clickThroughButton.ForeColor = Color.FromArgb(30, 39, 59);
        clickThroughButton.Margin = new Padding(0, 0, 8, 0);
        clickThroughButton.MinimumSize = new Size(60, 28);
        clickThroughButton.Name = "clickThroughButton";
        clickThroughButton.Padding = new Padding(8, 2, 8, 2);
        clickThroughButton.Text = "穿透";

        // compactButton
        compactButton.Anchor = AnchorStyles.Left;
        compactButton.AutoSize = true;
        compactButton.BackColor = Color.White;
        compactButton.Cursor = Cursors.Hand;
        compactButton.FlatAppearance.BorderColor = Color.FromArgb(224, 229, 239);
        compactButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(223, 226, 252);
        compactButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(237, 239, 255);
        compactButton.FlatStyle = FlatStyle.Flat;
        compactButton.Font = new Font("Microsoft YaHei UI", 9F);
        compactButton.ForeColor = Color.FromArgb(30, 39, 59);
        compactButton.Margin = new Padding(0);
        compactButton.MinimumSize = new Size(60, 28);
        compactButton.Name = "compactButton";
        compactButton.Padding = new Padding(8, 2, 8, 2);
        compactButton.Text = "简洁";

        // appearance
        appearance.AutoSize = true;
        appearance.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        appearance.Controls.Add(alphaLabel);
        appearance.Controls.Add(alpha);
        appearance.Controls.Add(sizeLabel);
        appearance.Controls.Add(fontSize);
        appearance.Controls.Add(clickThroughButton);
        appearance.Controls.Add(compactButton);
        appearance.Dock = DockStyle.Fill;
        appearance.Margin = new Padding(0);
        appearance.Name = "appearance";
        appearance.Padding = new Padding(4, 6, 4, 2);
        appearance.WrapContents = true;

        // root
        root.ColumnCount = 1;
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        root.Controls.Add(compactBar, 0, 0);
        root.Controls.Add(header, 0, 1);
        root.Controls.Add(target, 0, 2);
        root.Controls.Add(tabs, 0, 3);
        root.Controls.Add(compactReplyPanel, 0, 4);
        root.Controls.Add(status, 0, 5);
        root.Controls.Add(appearance, 0, 6);
        root.Dock = DockStyle.Fill;
        root.Margin = new Padding(0);
        root.Name = "root";
        root.Padding = new Padding(12);
        root.RowCount = 7;
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        // ResultForm
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(245, 247, 251);
        ClientSize = new Size(580, 740);
        Controls.Add(root);
        Font = new Font("Microsoft YaHei UI", 10F);
        ForeColor = Color.FromArgb(30, 39, 59);
        Location = new Point(420, 250);
        MinimumSize = new Size(440, 440);
        Name = "ResultForm";
        StartPosition = FormStartPosition.Manual;
        Text = "豆奶剑灵翻译助手 · 翻译 / 回复";
        TopMost = true;

        root.ResumeLayout(false);
        root.PerformLayout();
        compactBar.ResumeLayout(false);
        compactBar.PerformLayout();
        compactReplyPanel.ResumeLayout(false);
        compactReplyPanel.PerformLayout();
        compactInputRow.ResumeLayout(false);
        compactInputRow.PerformLayout();
        compactInputBox.ResumeLayout(false);
        compactInputBox.PerformLayout();
        header.ResumeLayout(false);
        header.PerformLayout();
        tabs.ResumeLayout(false);
        transTab.ResumeLayout(false);
        transTab.PerformLayout();
        memoryTabBar.ResumeLayout(false);
        memoryTabBar.PerformLayout();
        transActions.ResumeLayout(false);
        transActions.PerformLayout();
        replyTab.ResumeLayout(false);
        replyScroll.ResumeLayout(false);
        replyScroll.PerformLayout();
        replyGrid.ResumeLayout(false);
        replyGrid.PerformLayout();
        toneRow.ResumeLayout(false);
        toneRow.PerformLayout();
        chineseField.ResumeLayout(false);
        chineseField.PerformLayout();
        genRow.ResumeLayout(false);
        genRow.PerformLayout();
        koreanField.ResumeLayout(false);
        koreanField.PerformLayout();
        chineseBackField.ResumeLayout(false);
        chineseBackField.PerformLayout();
        sequenceField.ResumeLayout(false);
        sequenceField.PerformLayout();
        appearance.ResumeLayout(false);
        appearance.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)compactAlpha).EndInit();
        ((System.ComponentModel.ISupportInitialize)alpha).EndInit();
        ((System.ComponentModel.ISupportInitialize)fontSize).EndInit();
        ResumeLayout(false);
    }
}
