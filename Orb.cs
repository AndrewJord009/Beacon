using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

// A compact launcher only. No recognizer, timer, global hook or screen capture.
sealed class BeaconOrb : Form
{
    readonly Action<Point> restore;
    readonly Color color;
    Point offset;
    Rectangle dragThreshold;
    bool pressed, moved, restoring, hovering;

    public BeaconOrb(Color color, int diameter, Action<Point> restore)
    {
        if (restore == null) throw new ArgumentNullException("restore");
        this.restore = restore;
        this.color = color;
        Text = "Restore Beacon";
        AccessibleName = Text;
        AccessibleDescription = "Click to open Beacon, or drag to move. Enter, Space or Escape restores.";
        AccessibleRole = AccessibleRole.PushButton;
        AutoScaleMode = AutoScaleMode.None;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = true;
        DoubleBuffered = true;
        Cursor = Cursors.Hand;
        diameter = Math.Max(24, Math.Min(256, diameter));
        ClientSize = new Size(diameter, diameter);
        BackColor = SystemInformation.HighContrast ? SystemColors.Highlight : Rim;
        using (var circle = new GraphicsPath())
        {
            circle.AddEllipse(ClientRectangle);
            Region = new Region(circle);
        }
    }

    static readonly Color Rim = Color.FromArgb(22, 25, 29);
    static Color Tint(Color a, Color b, float amount)
    {
        return Color.FromArgb((int)(a.R + (b.R - a.R) * amount),
                              (int)(a.G + (b.G - a.G) * amount),
                              (int)(a.B + (b.B - a.B) * amount));
    }

    // Shared with the settings preview. Keep the light source above the waveform.
    public static void Draw(Graphics g, Rectangle bounds, Color color)
    {
        int side = Math.Min(bounds.Width, bounds.Height);
        if (side < 1) return;
        var state = g.Save();
        try
        {
            g.TranslateTransform(bounds.X + (bounds.Width-side)/2f, bounds.Y + (bounds.Height-side)/2f);
            g.ScaleTransform(side / 100f, side / 100f);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            bool hc = SystemInformation.HighContrast;
            Color face = hc ? SystemColors.Highlight : Color.FromArgb(color.R, color.G, color.B);
            Color ink = hc ? SystemColors.HighlightText :
                (face.GetBrightness() > .8 || 299*face.R + 587*face.G + 114*face.B > 142000
                    ? Color.FromArgb(12, 16, 20) : Color.White);
            using (var outer = new SolidBrush(hc ? ink : Rim))
                g.FillEllipse(outer, 0, 0, 100, 100);
            using (var gradient = new LinearGradientBrush(new Rectangle(0, 0, 100, 100),
                hc ? face : Tint(face, Color.White, .24f),
                hc ? face : Tint(face, Color.Black, .26f), 70f))
            {
                if (!hc) gradient.InterpolationColors = new ColorBlend {
                    Colors = new[] {Tint(face, Color.White, .29f), face, Tint(face, Color.Black, .29f)},
                    Positions = new[] {0f, .48f, 1f}
                };
                g.FillEllipse(gradient, 3, 3, 94, 94);
            }
            if (!hc)
                using (var light = new Pen(Color.FromArgb(104, Color.White), 1.7f))
                    g.DrawArc(light, 5, 5, 90, 90, 197, 113);
            using (var wave = new Pen(ink, 7.4f))
            {
                wave.StartCap = wave.EndCap = LineCap.Round;
                int[] heights = {5, 15, 23, 10, 17, 5};
                for (int i = 0; i < heights.Length; i++)
                {
                    float x = 22.5f + i * 11;
                    g.DrawLine(wave, x, 50-heights[i], x, 50+heights[i]);
                }
            }
        }
        finally { g.Restore(state); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Draw(e.Graphics, ClientRectangle, color);
        if (hovering || (Focused && ShowFocusCues))
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            float width = Math.Max(1f, Width / 32f);
            using (var highlight = new Pen(SystemInformation.HighContrast
                ? SystemColors.HighlightText : Color.White, width))
                e.Graphics.DrawEllipse(highlight, width, width, Width-2*width, Height-2*width);
        }
    }

    void Place(Point position, Screen screen)
    {
        Rectangle area = screen.WorkingArea;
        Location = new Point(Math.Max(area.Left, Math.Min(position.X, area.Right-Width)),
                             Math.Max(area.Top, Math.Min(position.Y, area.Bottom-Height)));
    }

    protected override void OnShown(EventArgs e)
    {
        Place(Location, Screen.FromRectangle(Bounds));
        base.OnShown(e);
    }

    protected override void WndProc(ref Message m)
    {
        base.WndProc(ref m);
        // WM_DISPLAYCHANGE and WM_SETTINGCHANGE include monitor removal and taskbar changes.
        if ((m.Msg == 0x007e || m.Msg == 0x001a) && Visible && !IsDisposed)
            Place(Location, Screen.FromRectangle(Bounds));
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        hovering = true;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        hovering = false;
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left) return;
        offset = e.Location;
        Point anchor = PointToScreen(offset);
        Size threshold = SystemInformation.DragSize;
        dragThreshold = new Rectangle(anchor.X-threshold.Width/2, anchor.Y-threshold.Height/2,
                                      threshold.Width, threshold.Height);
        pressed = true;
        moved = false;
        Capture = true;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (!pressed || !Capture) return;
        Point pointer = PointToScreen(e.Location);
        if (!moved && dragThreshold.Contains(pointer)) return;
        moved = true;
        Cursor = Cursors.SizeAll;
        Place(new Point(pointer.X-offset.X, pointer.Y-offset.Y), Screen.FromPoint(pointer));
    }

    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        base.OnMouseCaptureChanged(e);
        if (!Capture) { pressed = false; Cursor = Cursors.Hand; }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button != MouseButtons.Left || !pressed) return;
        bool click = !moved && dragThreshold.Contains(PointToScreen(e.Location)) && Region.IsVisible(e.Location);
        pressed = false;
        Capture = false;
        if (click) RestorePanel();
    }

    void RestorePanel()
    {
        if (restoring || IsDisposed) return;
        restoring = true;
        Point position = Location;
        // Let WinForms finish the current pointer or close event before the owner disposes us.
        BeginInvoke((Action)(() => { if (!IsDisposed) restore(position); }));
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Enter || keyData == Keys.Space || keyData == Keys.Escape)
        {
            RestorePanel();
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            RestorePanel();
        }
    }
}
