using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class RoundedButton : Button
{
    private bool _hover, _pressed;

    [Category("Appearance")]
    public int CornerRadius { get; set; } = 12;

    [Category("Appearance")]
    public Color BorderColor { get; set; } = Color.Black;

    [Category("Appearance")]
    public int BorderThickness { get; set; } = 1;

    [Category("Appearance")]
    public Color HoverBackColor { get; set; } = Color.FromArgb(235, 235, 235);

    [Category("Appearance")]
    public Color PressedBackColor { get; set; } = Color.FromArgb(220, 220, 220);

    public RoundedButton()
    {
        // smoother redraws
        SetStyle(ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw, true);

        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Size = new Size(120, 36);
        BackColor = Color.White;      // base fill
        ForeColor = Color.Black;      // text color
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        Rectangle rect = ClientRectangle;
        rect.Width -= 1;
        rect.Height -= 1;

        using (GraphicsPath path = CreateRoundRect(rect, CornerRadius))
        {
            // choose background for normal / hover / pressed
            Color fill = _pressed ? PressedBackColor :
                         _hover ? HoverBackColor :
                         BackColor;

            using (var brush = new SolidBrush(fill))
                e.Graphics.FillPath(brush, path);

            if (BorderThickness > 0)
            {
                using (var pen = new Pen(BorderColor, BorderThickness))
                    e.Graphics.DrawPath(pen, path);
            }

            // draw text centered
            TextRenderer.DrawText(
                e.Graphics,
                Text,
                Font,
                rect,
                ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        // focus cue (optional but good for accessibility)
        if (Focused && ShowFocusCues)
        {
            var focusRect = Rectangle.Inflate(ClientRectangle, -4, -4);
            using (var path = CreateRoundRect(focusRect, Math.Max(1, CornerRadius - 3)))
            using (var pen = new Pen(Color.Gray) { DashStyle = DashStyle.Dot })
                e.Graphics.DrawPath(pen, path);
        }
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs mevent) { _pressed = true; Invalidate(); base.OnMouseDown(mevent); }
    protected override void OnMouseUp(MouseEventArgs mevent) { _pressed = false; Invalidate(); base.OnMouseUp(mevent); }

    // Small helper to build a rounded rectangle path
    private static GraphicsPath CreateRoundRect(Rectangle r, int radius)
    {
        int d = Math.Max(1, radius * 2);
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);                           // TL
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);                   // TR
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);            // BR
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);                   // BL
        path.CloseFigure();
        return path;
    }
}
