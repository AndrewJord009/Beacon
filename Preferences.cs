using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

internal sealed class OrbSettings : Panel
{
    static readonly Color[] Palette = {
        Color.FromArgb(72,225,132), Color.FromArgb(65,221,211),
        Color.FromArgb(103,172,255), Color.FromArgb(182,143,255),
        Color.FromArgb(255,133,190), Color.FromArgb(255,142,102),
        Color.FromArgb(255,211,91)
    };
    static readonly string[] Names = { "Mint", "Lagoon", "Sky", "Lilac", "Rose", "Coral", "Honey" };
    static readonly bool HighContrast = SystemInformation.HighContrast;
    readonly float scale;
    readonly Action<Color> changed;
    readonly Swatch[] presets = new Swatch[Palette.Length];
    readonly Label caption = new Label();
    readonly Font heading = new Font("Segoe UI", 13, FontStyle.Bold);
    readonly Font body = new Font("Segoe UI", 9);
    public Color SelectedColor { get; private set; }

    public OrbSettings(float scale, Color initial, Action<Color> changed)
    {
        this.scale = scale;
        this.changed = changed;
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = HighContrast ? SystemColors.Window : Color.FromArgb(20,21,22);
        ForeColor = HighContrast ? SystemColors.WindowText : Color.FromArgb(246,247,246);
        AccessibleName = "Orb appearance";
        Size = new Size(Px(464), Px(188));
        SuspendLayout();
        Place(new Label { Text = "Orb color", Font = heading }, 164, 18, 286, 29);
        caption.Font = body;
        caption.ForeColor = HighContrast ? ForeColor : Color.FromArgb(195,198,196);
        Place(caption, 166, 49, 284, 22);
        for (int i = 0; i < presets.Length; i++)
        {
            int index = i;
            var button = new Swatch { Shade = Palette[i], TabIndex = i };
            button.Click += (s,e) => SelectColor(Palette[index], true);
            presets[i] = button;
            Place(button, 164 + 41*i, 74, 38, 38);
        }
        AddButton("Custom color...", 166, 149, 7, ChooseCustom);
        AddButton("Reset", 325, 123, 8, () => SelectColor(Palette[0], true));
        SelectColor(initial.IsEmpty ? Palette[0] : initial, false);
        ResumeLayout(false);
    }

    int Px(int n) { return (int)Math.Round(n * scale); }

    void Place(Control control, int x, int y, int width, int height)
    {
        control.SetBounds(Px(x), Px(y), Px(width), Px(height));
        control.Anchor = AnchorStyles.None;
        Controls.Add(control);
    }

    void AddButton(string text, int x, int width, int order, Action action)
    {
        var button = new Button {
            Text = text, Font = body, Cursor = Cursors.Hand, TabIndex = order,
            BackColor = HighContrast ? SystemColors.Control : Color.FromArgb(43,45,46),
            ForeColor = HighContrast ? SystemColors.ControlText : ForeColor,
            FlatStyle = HighContrast ? FlatStyle.System : FlatStyle.Flat
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += (s,e) => action();
        Place(button, x, 127, width, 36);
    }

    void ChooseCustom()
    {
        using (var dialog = new ColorDialog { Color = SelectedColor, FullOpen = true, AnyColor = true })
            if (dialog.ShowDialog(this) == DialogResult.OK) SelectColor(dialog.Color, true);
    }

    void SelectColor(Color color, bool notify)
    {
        Color next = Color.FromArgb(color.R, color.G, color.B);
        if (SelectedColor.ToArgb() == next.ToArgb()) return;
        SelectedColor = next;
        string name = "Custom";
        for (int i = 0; i < presets.Length; i++)
        {
            var button = presets[i];
            button.Chosen = button.Shade.ToArgb() == next.ToArgb();
            if (button.Chosen) name = Names[i];
            button.AccessibleName = Names[i] + (button.Chosen ? ", selected" : "");
            button.Invalidate();
        }
        caption.Text = String.Format("{0}    #{1:X2}{2:X2}{3:X2}", name, next.R, next.G, next.B);
        Invalidate();
        if (notify && changed != null) changed(next);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        int size = Px(128);
        var bounds = new Rectangle((Width-Px(464))/2 + Px(16), (Height-size)/2, size, size);
        BeaconOrb.Draw(e.Graphics, bounds, SelectedColor);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) { heading.Dispose(); body.Dispose(); }
    }

    sealed class Swatch : Button
    {
        public Color Shade { get; set; }
        public bool Chosen;

        public Swatch()
        {
            DoubleBuffered = true;
            Cursor = Cursors.Hand;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent.BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float unit = Width / 38f;
            using (var fill = new SolidBrush(Shade))
                g.FillEllipse(fill, 5*unit, 5*unit, 28*unit, 28*unit);
            if (Chosen || HighContrast || ClientRectangle.Contains(PointToClient(MousePosition)))
            {
                using (var pen = new Pen(Parent.ForeColor, (Chosen ? 2 : 1)*unit))
                    g.DrawEllipse(pen, 2*unit, 2*unit, 34*unit, 34*unit);
            }
            if (Chosen)
            {
                using (var pen = new Pen(Color.FromArgb(20,21,22), 2.4f*unit))
                {
                    pen.StartCap = pen.EndCap = LineCap.Round;
                    g.DrawLines(pen, new[] { new PointF(13*unit,19*unit),
                        new PointF(17*unit,23*unit), new PointF(25*unit,15*unit) });
                }
            }
            if (Focused && ShowFocusCues)
                ControlPaint.DrawFocusRectangle(g, ClientRectangle, Parent.ForeColor, Parent.BackColor);
        }
    }
}
