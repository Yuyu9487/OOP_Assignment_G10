using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class GhostButton : Button
{
    private bool _hover, _pressed;

    [Category("Appearance")]
    public int CornerRadius { get; set; } = 12;

    [Category("Appearance")]
    public Color BorderColor { get; set; } = Color.Black;

    [Category("Appearance")]
    public int BorderThickness { get; set; } = 1;

    // Slight tints for feedback (alpha = transparency)
    [Category("Appearance")]
    public Color HoverFill { get; set; } = Color.FromArgb(18, 0, 0, 0);   // ~7% black

    [Category("Appearance")]
    public Color PressedFill { get; set; } = Color.FromArgb(36, 0, 0, 0); // ~14% black

    public GhostButton()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw, true);

        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;

        BackColor = Color.Transparent; // keep it “ghost”
        ForeColor = Color.Black;
        Size = new Size(120, 36);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        Rectangle rect = ClientRectangle;
        rect.Width -= 1;
        rect.Height -= 1;

        using (GraphicsPath path = CreateRoundRect(rect, CornerRadius))
        {
            // Fill only as a subtle feedback layer
            if (_pressed || _hover)
            {
                using (var brush = new SolidBrush(_pressed ? PressedFill : HoverFill))
                    e.Graphics.FillPath(brush, path);
            }

            // Outline
            if (BorderThickness > 0)
            {
                using (var pen = new Pen(BorderColor, BorderThickness))
                    e.Graphics.DrawPath(pen, path);
            }

            // Text centered
            TextRenderer.DrawText(
                e.Graphics,
                Text,
                Font,
                rect,
                ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        // Optional focus cue
        if (Focused && ShowFocusCues)
        {
            var r = Rectangle.Inflate(ClientRectangle, -4, -4);
            using (var path = CreateRoundRect(r, Math.Max(1, CornerRadius - 3)))
            using (var pen = new Pen(Color.Gray) { DashStyle = DashStyle.Dot })
                e.Graphics.DrawPath(pen, path);
        }
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs mevent) { _pressed = true; Invalidate(); base.OnMouseDown(mevent); }
    protected override void OnMouseUp(MouseEventArgs mevent) { _pressed = false; Invalidate(); base.OnMouseUp(mevent); }

    private static GraphicsPath CreateRoundRect(Rectangle r, int radius)
    {
        int d = Math.Max(1, radius * 2);
        var p = new GraphicsPath();
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }
}

