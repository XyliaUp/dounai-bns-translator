using Bns.Core;
using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace Bns.App;

public sealed class ChatCardList : Panel
{
    private sealed class CardLayout
    {
        public Rectangle CardRect;
        public Rectangle ButtonRect;
        public Rectangle SenderRect;
        public Rectangle FirstLineRect;
        public Rectangle RestTextRect;
        public Rectangle SubTextRect;
        public string SenderText = "";
        public string FirstLineText = "";
        public string RestText = "";
        public bool HasSender;
        public bool HasRestText;
        public bool HasSubText;
    }

    private readonly List<ChatLine> items = [];
    private readonly List<CardLayout> layouts = [];
    private readonly ContextMenuStrip itemMenu = new();
    private int selectedIndex = -1;
    private int hoverIndex = -1;
    private bool hoverButton;
    private bool showOriginal;
    private bool compact;
    private bool overlayMode;
    private int overlayScrollY;
    private int overlayContentHeight;
    private bool mouseInside;
    private bool followBottom = true;
    private string emptyText = "准备好阅读聊天了。\r\n\r\n点击「截图翻译」，框选游戏中的韩文聊天区域。";

    internal event Action<int>? TranslateItemRequested;

    internal int SelectedIndex => selectedIndex;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal bool ShowOriginal
    {
        get => showOriginal;
        set
        {
            if (showOriginal == value) return;
            showOriginal = value;
            RebuildLayout(keepScroll: true);
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal bool Compact
    {
        get => compact;
        set
        {
            if (compact == value) return;
            compact = value;
            RebuildLayout(keepScroll: true);
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal bool OverlayMode
    {
        get => overlayMode;
        set
        {
            if (overlayMode == value) return;
            overlayMode = value;
            AutoScroll = !value;
            if (value) AutoScrollMinSize = Size.Empty;
            BackColor = value ? Color.FromArgb(20, 22, 30) : Ui.Canvas;
            RebuildLayout(keepScroll: false);
            if (value) ScrollToBottom();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal string EmptyText
    {
        get => emptyText;
        set
        {
            emptyText = value;
            if (items.Count == 0) Invalidate();
        }
    }

    public ChatCardList()
    {
        DoubleBuffered = true;
        AutoScroll = true;
        BackColor = Ui.Canvas;
        Padding = new Padding(8);
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);

        itemMenu.Items.Add("翻译此条", null, (_, _) =>
        {
            if (selectedIndex >= 0 && selectedIndex < items.Count)
                TranslateItemRequested?.Invoke(selectedIndex);
        });
        itemMenu.Items.Add("复制译文", null, (_, _) =>
        {
            if (selectedIndex >= 0 && selectedIndex < items.Count)
            {
                var it = items[selectedIndex];
                CopyText(string.IsNullOrEmpty(it.Sender) ? it.Translation : $"{it.Sender}: {it.Translation}");
            }
        });
        itemMenu.Items.Add("复制原文", null, (_, _) =>
        {
            if (selectedIndex >= 0 && selectedIndex < items.Count)
            {
                var it = items[selectedIndex];
                CopyText(string.IsNullOrEmpty(it.Sender) ? it.Source : $"{it.Sender}: {it.Source}");
            }
        });
    }

    internal void SetItems(IReadOnlyList<ChatLine> lines, bool scrollToBottom, bool forceScrollToBottom = false)
    {
        bool wasEmpty = items.Count == 0;
        if (!scrollToBottom)
            followBottom = false;
        else if (forceScrollToBottom || wasEmpty || lines.Count == 0)
            followBottom = true;

        bool shouldScrollToBottom = scrollToBottom && followBottom;
        items.Clear();
        items.AddRange(lines);
        if (selectedIndex >= items.Count) selectedIndex = -1;
        hoverIndex = -1;
        hoverButton = false;
        RebuildLayout(keepScroll: !shouldScrollToBottom);
        if (shouldScrollToBottom) ScrollToBottom();
    }

    internal void UpdateItem(int index, ChatLine updated)
    {
        if (index < 0 || index >= items.Count) return;
        items[index] = updated;
        RebuildLayout(keepScroll: !followBottom);
        if (followBottom) ScrollToBottom();
    }

    internal void ScrollToBottom()
    {
        followBottom = true;
        if (overlayMode)
        {
            overlayScrollY = Math.Max(0, overlayContentHeight - ClientSize.Height);
        }
        else if (AutoScrollMinSize.Height > ClientSize.Height)
        {
            AutoScrollPosition = new Point(0, AutoScrollMinSize.Height);
        }
        Invalidate();
    }

    private bool IsAtBottom()
    {
        if (overlayMode)
        {
            int maxScroll = Math.Max(0, overlayContentHeight - ClientSize.Height);
            return maxScroll <= 0 || overlayScrollY >= maxScroll - 4;
        }
        else
        {
            int maxScroll = Math.Max(0, AutoScrollMinSize.Height - ClientSize.Height);
            return maxScroll <= 0 || (-AutoScrollPosition.Y) >= maxScroll - 4;
        }
    }

    private Point CurrentScrollOffset => overlayMode ? new Point(0, -overlayScrollY) : AutoScrollPosition;

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        if (overlayMode && !mouseInside) { mouseInside = true; Invalidate(); }
    }

    protected override void OnScroll(ScrollEventArgs se)
    {
        base.OnScroll(se);
        if (!overlayMode)
            followBottom = IsAtBottom();
    }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        if (overlayMode)
        {
            ScrollOverlayByWheel(e.Delta);
            return;
        }
        base.OnMouseWheel(e);
        followBottom = IsAtBottom();
    }

    internal void ScrollOverlayByWheel(int delta)
    {
        if (!overlayMode) return;
        int maxScroll = Math.Max(0, overlayContentHeight - ClientSize.Height);
        if (maxScroll <= 0)
        {
            followBottom = true;
            return;
        }
        int step = Math.Max(24, (int)(36 * (DeviceDpi / 96f)));
        int next = Math.Clamp(overlayScrollY - Math.Sign(delta) * step, 0, maxScroll);
        followBottom = next >= maxScroll - 4;
        if (next != overlayScrollY)
        {
            overlayScrollY = next;
            Invalidate();
        }
    }

    internal void HandleExternalMouseMove(Point screenPoint)
    {
        if (!overlayMode) return;
        var pt = PointToClient(screenPoint);
        if (!ClientRectangle.Contains(pt))
        {
            HandleExternalMouseLeave();
            return;
        }
        bool changed = !mouseInside;
        mouseInside = true;
        int idx = HitTest(pt, out bool onButton);
        if (idx != hoverIndex || onButton != hoverButton)
        {
            hoverIndex = idx;
            hoverButton = onButton;
            changed = true;
        }
        if (changed) Invalidate();
    }

    internal void HandleExternalMouseLeave()
    {
        if (!overlayMode) return;
        if (ClientRectangle.Contains(PointToClient(Cursor.Position))) return;
        bool changed = mouseInside || hoverIndex != -1 || hoverButton;
        mouseInside = false;
        hoverIndex = -1;
        hoverButton = false;
        if (changed)
        {
            Cursor = Cursors.Default;
            Invalidate();
        }
    }

    internal bool HandleExternalMouseDown(Point screenPoint, MouseButtons button)
    {
        if (!overlayMode) return false;
        var pt = PointToClient(screenPoint);
        if (!ClientRectangle.Contains(pt)) return false;
        HandleMouseDownAt(pt, button);
        return true;
    }

    internal bool HandleExternalMouseDoubleClick(Point screenPoint, MouseButtons button)
    {
        if (!overlayMode || button != MouseButtons.Left) return false;
        var pt = PointToClient(screenPoint);
        if (!ClientRectangle.Contains(pt)) return false;
        HandleDoubleClickAt(pt);
        return true;
    }

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        RebuildLayout(keepScroll: true);
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        RebuildLayout(keepScroll: !followBottom);
        if (followBottom) ScrollToBottom();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (overlayMode && ClientRectangle.Contains(PointToClient(Cursor.Position))) return;
        bool changed = mouseInside || hoverIndex != -1 || hoverButton;
        mouseInside = false;
        hoverIndex = -1;
        hoverButton = false;
        if (changed)
        {
            Cursor = Cursors.Default;
            Invalidate();
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int idx = HitTest(e.Location, out bool onButton);
        if (idx != hoverIndex || onButton != hoverButton)
        {
            hoverIndex = idx;
            hoverButton = onButton;
            Cursor = idx >= 0 ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        Focus();
        HandleMouseDownAt(e.Location, e.Button);
    }

    private void HandleMouseDownAt(Point location, MouseButtons button)
    {
        int idx = HitTest(location, out bool onButton);
        if (idx != selectedIndex)
        {
            selectedIndex = idx;
            Invalidate();
        }

        if (button == MouseButtons.Left && idx >= 0 && onButton)
        {
            TranslateItemRequested?.Invoke(idx);
        }
        else if (button == MouseButtons.Left && idx < 0 && overlayMode && FindForm() is Form form)
        {
            Ui.Drag(form);
        }
        else if (button == MouseButtons.Right && idx >= 0)
        {
            itemMenu.Show(this, location);
        }
    }

    protected override void OnMouseDoubleClick(MouseEventArgs e)
    {
        base.OnMouseDoubleClick(e);
        if (e.Button != MouseButtons.Left) return;
        HandleDoubleClickAt(e.Location);
    }

    private void HandleDoubleClickAt(Point location)
    {
        int idx = HitTest(location, out bool onButton);
        if (idx >= 0 && !onButton)
        {
            selectedIndex = idx;
            Invalidate();
            TranslateItemRequested?.Invoke(idx);
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(BackColor);

        if (items.Count == 0)
        {
            var rect = Rectangle.Inflate(ClientRectangle, -16, -16);
            Color emptyColor = overlayMode ? Color.FromArgb(165, 175, 195) : Ui.Muted;
            TextRenderer.DrawText(g, emptyText, Font, rect, emptyColor, TextFormatFlags.WordBreak | TextFormatFlags.Left | TextFormatFlags.Top);
            return;
        }

        float scale = DeviceDpi / 96f;
        var scrollOffset = CurrentScrollOffset;
        int scrollY = scrollOffset.Y;
        int viewTop = -scrollY;
        int viewBottom = viewTop + ClientSize.Height;

        using var senderFont = new Font(Font, FontStyle.Bold);
        using var subFont = new Font(Font.FontFamily, Math.Max(8.5f, Font.Size - 2f));
        using var btnFont = new Font(Font.FontFamily, Math.Max(8.5f, Math.Min(9.5f, Font.Size - 2f)));
        var senderColor = overlayMode ? Color.FromArgb(125, 211, 252) : Color.FromArgb(79, 86, 178);
        var mainColor = overlayMode ? Color.FromArgb(245, 247, 250) : Ui.Ink;
        var subColor = overlayMode ? Color.FromArgb(160, 170, 190) : Ui.Muted;

        g.TranslateTransform(scrollOffset.X, scrollY);

        for (int i = 0; i < layouts.Count; i++)
        {
            var lay = layouts[i];
            if (lay.CardRect.Bottom < viewTop || lay.CardRect.Top > viewBottom) continue;

            var item = items[i];
            bool isSelected = i == selectedIndex;
            bool isHover = i == hoverIndex;
            bool isTranslated = item.Source != item.Translation;

            if (overlayMode)
            {
                if (isSelected || isHover)
                {
                    Color hiBg = isSelected ? Color.FromArgb(52, 58, 82) : Color.FromArgb(36, 40, 56);
                    using var cardPath = Shapes.Rounded(lay.CardRect, 6f * scale);
                    using var fill = new SolidBrush(hiBg);
                    g.FillPath(fill, cardPath);
                }
            }
            else
            {
                Color cardBg = isSelected
                    ? Color.FromArgb(241, 243, 255)
                    : isHover ? Color.FromArgb(249, 250, 255) : Color.White;
                Color borderColor = isSelected ? Ui.Accent : isHover ? Color.FromArgb(182, 188, 236) : Ui.Line;

                using var cardPath = Shapes.Rounded(lay.CardRect, 8f * scale);
                using var fill = new SolidBrush(cardBg);
                using var pen = new Pen(borderColor, isSelected ? 1.5f * scale : 1f * scale);
                g.FillPath(fill, cardPath);
                g.DrawPath(pen, cardPath);
            }

            if (lay.HasSender)
            {
                TextRenderer.DrawText(g, lay.SenderText, senderFont, OffsetRect(lay.SenderRect, scrollOffset), senderColor,
                    TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
            }

            if (!string.IsNullOrEmpty(lay.FirstLineText))
            {
                TextRenderer.DrawText(g, lay.FirstLineText, Font, OffsetRect(lay.FirstLineRect, scrollOffset), mainColor,
                    TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
            }

            if (lay.HasRestText)
            {
                TextRenderer.DrawText(g, lay.RestText, Font, OffsetRect(lay.RestTextRect, scrollOffset), mainColor,
                    TextFormatFlags.WordBreak | TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            }

            if (lay.HasSubText)
            {
                TextRenderer.DrawText(g, item.Source, subFont, OffsetRect(lay.SubTextRect, scrollOffset), subColor,
                    TextFormatFlags.WordBreak | TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            }

            bool showButton = overlayMode ? (isHover || isSelected) : (isHover || isSelected || !isTranslated);
            if (showButton)
            {
                bool btnHot = isHover && hoverButton;
                Color btnBg = overlayMode
                    ? (btnHot ? Ui.Accent : Color.FromArgb(56, 62, 86))
                    : (btnHot ? Ui.Accent : isTranslated ? Color.FromArgb(236, 248, 241) : Color.FromArgb(237, 239, 255));
                Color btnBorder = overlayMode
                    ? (btnHot ? Ui.Accent : Color.FromArgb(88, 96, 130))
                    : (btnHot ? Ui.Accent : isTranslated ? Color.FromArgb(169, 223, 191) : Color.FromArgb(199, 204, 245));
                Color btnFg = overlayMode
                    ? Color.White
                    : (btnHot ? Color.White : isTranslated ? Color.FromArgb(28, 124, 72) : Ui.Accent);
                string btnText = isTranslated ? (isHover || isSelected ? "重译" : "已译") : "翻译";

                using (var btnPath = Shapes.Rounded(lay.ButtonRect, 5f * scale))
                using (var bFill = new SolidBrush(btnBg))
                using (var bPen = new Pen(btnBorder, 1f * scale))
                {
                    g.FillPath(bFill, btnPath);
                    g.DrawPath(bPen, btnPath);
                }

                TextRenderer.DrawText(g, btnText, btnFont, OffsetRect(lay.ButtonRect, scrollOffset), btnFg,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            }
        }

        // Sleek 4px overlay scrollbar thumb (no white Win32 scrollbar!)
        if (overlayMode && mouseInside && overlayContentHeight > ClientSize.Height && ClientSize.Height > 20)
        {
            g.ResetTransform();
            int barW = Math.Max(3, (int)(4 * scale));
            int trackH = ClientSize.Height - 8;
            int thumbH = Math.Max((int)(24 * scale), (int)((float)ClientSize.Height / overlayContentHeight * trackH));
            int maxScroll = overlayContentHeight - ClientSize.Height;
            int thumbY = 4 + (int)((float)overlayScrollY / maxScroll * (trackH - thumbH));
            var thumbRect = new RectangleF(ClientSize.Width - barW - 2, thumbY, barW, thumbH);
            using var thumbPath = Shapes.Rounded(thumbRect, barW / 2f);
            using var thumbBrush = new SolidBrush(Color.FromArgb(110, 122, 152));
            g.FillPath(thumbBrush, thumbPath);
        }
    }

    private static Rectangle OffsetRect(Rectangle rect, Point offset) =>
        new(rect.X + offset.X, rect.Y + offset.Y, rect.Width, rect.Height);

    private int HitTest(Point clientPoint, out bool onButton)
    {
        onButton = false;
        var scrollOffset = CurrentScrollOffset;
        var pt = new Point(clientPoint.X - scrollOffset.X, clientPoint.Y - scrollOffset.Y);
        for (int i = 0; i < layouts.Count; i++)
        {
            if (layouts[i].CardRect.Contains(pt))
            {
                onButton = layouts[i].ButtonRect.Contains(pt);
                return i;
            }
        }
        return -1;
    }

    private void RebuildLayout(bool keepScroll)
    {
        int oldScrollY = overlayMode ? overlayScrollY : -AutoScrollPosition.Y;
        layouts.Clear();

        if (items.Count == 0)
        {
            overlayContentHeight = 0;
            overlayScrollY = 0;
            if (!overlayMode) AutoScrollMinSize = Size.Empty;
            Invalidate();
            return;
        }

        float scale = DeviceDpi / 96f;
        int padX = (int)((overlayMode ? 4 : compact ? 5 : 8) * scale);
        int padY = (int)((overlayMode ? 4 : compact ? 5 : 8) * scale);
        int gapY = (int)((overlayMode ? 2 : compact ? 4 : 7) * scale);
        int innerPadX = (int)((overlayMode ? 6 : compact ? 9 : 12) * scale);
        int innerPadY = (int)((overlayMode ? 3 : compact ? 6 : 9) * scale);
        int btnW = (int)((compact || overlayMode ? 42 : 48) * scale);
        int btnH = (int)((compact || overlayMode ? 22 : 26) * scale);
        int btnGap = (int)((compact || overlayMode ? 6 : 8) * scale);
        int lineGap = (int)(2 * scale);
        int subGap = (int)(5 * scale);

        int cardWidth = Math.Max(140, ClientSize.Width - padX * 2);
        int firstRowTotalWidth = Math.Max(80, cardWidth - innerPadX * 2 - btnW - btnGap);
        int fullTextWidth = Math.Max(80, cardWidth - innerPadX * 2);

        using var senderFont = new Font(Font, FontStyle.Bold);
        using var subFont = new Font(Font.FontFamily, Math.Max(8.5f, Font.Size - 2f));
        const TextFormatFlags singleFlags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
        const TextFormatFlags wrapFlags = TextFormatFlags.WordBreak | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;

        int singleLineH = Math.Max(18, TextRenderer.MeasureText("가A中", Font, new Size(int.MaxValue, int.MaxValue), singleFlags).Height);
        int y = padY;

        for (int i = 0; i < items.Count; i++)
        {
            var item = items[i];
            int leftX = padX + innerPadX;
            int contentY = y + innerPadY;

            bool hasSender = !string.IsNullOrWhiteSpace(item.Sender);
            string senderText = hasSender ? item.Sender + ": " : "";
            Rectangle senderRect = Rectangle.Empty;
            int firstLineAvailable = firstRowTotalWidth;
            int firstLineX = leftX;

            if (hasSender)
            {
                var senderSize = TextRenderer.MeasureText(senderText, senderFont, new Size(int.MaxValue, int.MaxValue), singleFlags);
                int senderW = Math.Min(senderSize.Width + (int)(2 * scale), firstRowTotalWidth);
                senderRect = new Rectangle(leftX, contentY, senderW, singleLineH);
                firstLineX = leftX + senderW;
                firstLineAvailable = firstRowTotalWidth - senderW;
            }

            string firstLine, restText;
            if (firstLineAvailable >= (int)(24 * scale))
            {
                (firstLine, restText) = SplitFirstLine(item.Translation, Font, firstLineAvailable);
            }
            else
            {
                firstLine = "";
                restText = item.Translation;
            }

            var firstLineRect = new Rectangle(firstLineX, contentY, Math.Max(0, firstLineAvailable), singleLineH);
            int curBottom = contentY + singleLineH;

            bool hasRest = !string.IsNullOrEmpty(restText);
            Rectangle restRect = Rectangle.Empty;
            if (hasRest)
            {
                int restY = curBottom + lineGap;
                var restSize = TextRenderer.MeasureText(restText, Font, new Size(fullTextWidth, int.MaxValue), wrapFlags);
                restRect = new Rectangle(leftX, restY, fullTextWidth, Math.Max(singleLineH, restSize.Height));
                curBottom = restRect.Bottom;
            }

            bool hasSub = showOriginal && item.Source != item.Translation;
            Rectangle subRect = Rectangle.Empty;
            if (hasSub)
            {
                int subY = curBottom + subGap;
                var subSize = TextRenderer.MeasureText(item.Source, subFont, new Size(fullTextWidth, int.MaxValue), wrapFlags);
                subRect = new Rectangle(leftX, subY, fullTextWidth, Math.Max(16, subSize.Height));
                curBottom = subRect.Bottom;
            }

            int cardHeight = Math.Max(btnH + innerPadY * 2, (curBottom - y) + innerPadY);
            var cardRect = new Rectangle(padX, y, cardWidth, cardHeight);
            var btnRect = new Rectangle(cardRect.Right - innerPadX - btnW, y + innerPadY, btnW, btnH);

            layouts.Add(new CardLayout
            {
                CardRect = cardRect,
                ButtonRect = btnRect,
                SenderRect = senderRect,
                FirstLineRect = firstLineRect,
                RestTextRect = restRect,
                SubTextRect = subRect,
                SenderText = senderText,
                FirstLineText = firstLine,
                RestText = restText,
                HasSender = hasSender,
                HasRestText = hasRest,
                HasSubText = hasSub
            });

            y += cardHeight + gapY;
        }

        int totalHeight = y + padY;
        overlayContentHeight = totalHeight;
        if (overlayMode)
        {
            int maxScroll = Math.Max(0, totalHeight - ClientSize.Height);
            overlayScrollY = keepScroll ? Math.Clamp(oldScrollY, 0, maxScroll) : maxScroll;
        }
        else
        {
            AutoScrollMinSize = new Size(0, totalHeight);
            if (keepScroll)
            {
                int maxScroll = Math.Max(0, totalHeight - ClientSize.Height);
                AutoScrollPosition = new Point(0, Math.Clamp(oldScrollY, 0, maxScroll));
            }
        }
        Invalidate();
    }

    private static (string FirstLine, string Remainder) SplitFirstLine(string text, Font font, int maxWidth)
    {
        if (string.IsNullOrEmpty(text) || maxWidth <= 0) return ("", text);

        const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
        int nl = text.IndexOfAny(['\r', '\n']);
        string head = nl >= 0 ? text[..nl] : text;
        string tail = nl >= 0 ? text[nl..].TrimStart('\r', '\n') : "";

        if (head.Length == 0) return ("", tail);
        if (TextRenderer.MeasureText(head, font, new Size(int.MaxValue, int.MaxValue), flags).Width <= maxWidth)
            return (head, tail);

        int lo = 1, hi = head.Length;
        while (lo < hi)
        {
            int mid = (lo + hi + 1) / 2;
            int w = TextRenderer.MeasureText(head[..mid], font, new Size(int.MaxValue, int.MaxValue), flags).Width;
            if (w <= maxWidth) lo = mid;
            else hi = mid - 1;
        }

        int split = lo;
        if (split < head.Length && !char.IsWhiteSpace(head[split]))
        {
            int lastSpace = head.LastIndexOf(' ', split - 1, Math.Min(split, 12));
            if (lastSpace > 0) split = lastSpace;
        }

        string first = head[..split].TrimEnd();
        string remainHead = head[split..].TrimStart();
        string combinedRest = string.IsNullOrEmpty(tail) ? remainHead : (string.IsNullOrEmpty(remainHead) ? tail : remainHead + "\n" + tail);
        return (first, combinedRest);
    }

    private static void CopyText(string value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            try { Clipboard.SetText(value); }
            catch { MessageBox.Show("剪贴板忙，请再试一次。"); }
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) itemMenu.Dispose();
        base.Dispose(disposing);
    }
}
