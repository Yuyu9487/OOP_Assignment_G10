using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class CircularButton : Button
{
    private bool _hover, _pressed;

    private Color _borderColor = Color.Black;
    private int _borderThickness = 2;
    private Color _hoverBackColor = Color.FromArgb(230, 230, 230);
    private Color _pressedBackColor = Color.FromArgb(210, 210, 210);

    [Category("Appearance")]
    public Color BorderColor
    {
        get => _borderColor;
        set { _borderColor = value; Invalidate(); }
    }

    [Category("Appearance")]
    public int BorderThickness
    {
        get => _borderThickness;
        set { _borderThickness = Math.Max(0, value); Invalidate(); }
    }

    [Category("Appearance")]
    public Color HoverBackColor
    {
        get => _hoverBackColor;
        set { _hoverBackColor = value; Invalidate(); }
    }

    [Category("Appearance")]
    public Color PressedBackColor
    {
        get => _pressedBackColor;
        set { _pressedBackColor = value; Invalidate(); }
    }

    public CircularButton()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw, true);

        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        TextAlign = ContentAlignment.MiddleCenter;
        Size = new Size(60, 60); // default size
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        // Keep region circular based on the smallest side
        int d = Math.Min(Width, Height);
        var rect = new Rectangle((Width - d) / 2, (Height - d) / 2, d, d);

        using (var path = new GraphicsPath())
        {
            path.AddEllipse(rect);
            Region = new Region(path);
        }
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        var g = pevent.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Determine circle bounds (account for border)
        int d = Math.Min(Width, Height);
        var circle = new Rectangle((Width - d) / 2, (Height - d) / 2, d - 1, d - 1);

        // Background (normal / hover / pressed)
        Color bg =
            _pressed ? _pressedBackColor :
            _hover ? _hoverBackColor :
            BackColor;

        using (var brush = new SolidBrush(bg))
            g.FillEllipse(brush, circle);

        // Border
        if (_borderThickness > 0)
        {
            using (var pen = new Pen(_borderColor, _borderThickness))
            {
                pen.Alignment = PenAlignment.Inset;
                g.DrawEllipse(pen, circle);
            }
        }

        // Draw text centered
        TextRenderer.DrawText(
            g,
            Text,
            Font,
            circle,
            ForeColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

        // Optional: focus cue
        if (Focused && ShowFocusCues)
        {
            var focusInset = 4 + _borderThickness;
            var focusRect = Rectangle.Inflate(circle, -focusInset, -focusInset);
            using (var pen = new Pen(Color.Black) { DashStyle = DashStyle.Dot })
                g.DrawEllipse(pen, focusRect);
        }
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs mevent) { _pressed = true; Invalidate(); base.OnMouseDown(mevent); }
    protected override void OnMouseUp(MouseEventArgs mevent) { _pressed = false; Invalidate(); base.OnMouseUp(mevent); }
}
