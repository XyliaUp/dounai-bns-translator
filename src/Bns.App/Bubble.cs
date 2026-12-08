using Bns.Core;

namespace Bns.App;

internal sealed class Bubble : Form
{
    private Image avatar;
    private readonly ToolTip tip = new();
    internal bool IconFellBack { get; private set; }
    internal Action? CaptureRequested;
    private Point down, position;
    private bool dragging;

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var p = base.CreateParams;
            p.ExStyle |= 0x08000000 | 0x00000080;
            return p;
        }
    }

    internal Bubble(ContextMenuStrip menu, Settings settings)
    {
        avatar = BubbleIcons.Load(settings.BubbleIconId, settings.BubbleCustomFile, out bool fellBack);
        IconFellBack = fellBack;
        Text = "豆奶剑灵翻译助手";
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        TopMost = true;
        Size = new Size(64, 64);
        AutoScaleMode = AutoScaleMode.None;
        StartPosition = FormStartPosition.Manual;
        var area = Screen.PrimaryScreen?.WorkingArea ?? Screen.FromPoint(Cursor.Position).WorkingArea;
        Location = new Point(area.Right - Width - 24, area.Top + 80);
        BackColor = Color.White;
        ContextMenuStrip = menu;
        DoubleBuffered = true;
        Cursor = Cursors.Hand;
        using var path = new System.Drawing.Drawing2D.GraphicsPath();
        path.AddEllipse(0, 0, 64, 64);
        Region = new Region(path);
        SetMode(ChatSourceModes.IsMemory(settings.ChatSourceMode));
    }

    internal void SetMode(bool memoryMode) =>
        tip.SetToolTip(this, memoryMode ? "点击读取游戏聊天 · 拖动移动 · 右键设置" : "点击截图翻译 · 拖动移动 · 右键设置");

    internal void ApplyIcon(Settings settings)
    {
        var next = BubbleIcons.Load(settings.BubbleIconId, settings.BubbleCustomFile, out bool fellBack);
        var old = avatar;
        avatar = next;
        IconFellBack = fellBack;
        Invalidate();
        old.Dispose();
    }

    internal void RestoreVisible(bool reset = false)
    {
        if (IsDisposed) return;
        var area = reset ? Screen.FromPoint(Cursor.Position).WorkingArea : Screen.FromRectangle(Bounds).WorkingArea;
        var source = reset ? new Point(area.Right - Width - 24, area.Top + 80) : Location;
        Location = new Point(
            Math.Clamp(source.X, area.Left, Math.Max(area.Left, area.Right - Width)),
            Math.Clamp(source.Y, area.Top, Math.Max(area.Top, area.Bottom - Height)));
        if (WindowState != FormWindowState.Normal) WindowState = FormWindowState.Normal;
        if (!Visible) Show();
        // Reassert topmost without stealing focus from the game's chat box.
        Native.SetWindowPos(Handle, (nint)(-1), 0, 0, 0, 0, 0x0013 | 0x0040);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x21)
        {
            m.Result = (nint)3;
            return;
        }
        base.WndProc(ref m);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Left)
        {
            down = Cursor.Position;
            position = Location;
            dragging = false;
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (e.Button == MouseButtons.Left)
        {
            var delta = new Size(Cursor.Position.X - down.X, Cursor.Position.Y - down.Y);
            if (Math.Abs(delta.Width) + Math.Abs(delta.Height) > 5) dragging = true;
            if (dragging) Location = position + delta;
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button == MouseButtons.Left)
        {
            if (!dragging) CaptureRequested?.Invoke();
            else RestoreVisible();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
        e.Graphics.Clear(Color.White);
        e.Graphics.DrawImage(avatar, ClientRectangle);
        base.OnPaint(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            avatar.Dispose();
            tip.Dispose();
        }
        base.Dispose(disposing);
    }
}
