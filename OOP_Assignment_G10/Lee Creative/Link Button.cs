using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public class LinkButton : Button
{
    private bool _hover;

    [Category("Appearance")]
    public Color HoverColor { get; set; } = Color.RoyalBlue;

    [Category("Appearance")]
    public bool UnderlineOnHover { get; set; } = true;

    private Font _baseFont;

    public LinkButton()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = Color.Transparent;  // no fill
        ForeColor = Color.DodgerBlue;   // link color
        Cursor = Cursors.Hand;
        TabStop = true;
    }

    protected override void OnCreateControl()
    {
        base.OnCreateControl();
        _baseFont = Font; // remember original
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _hover = true;
        if (UnderlineOnHover)
            Font = new Font(_baseFont, FontStyle.Underline);
        ForeColor = HoverColor;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hover = false;
        Font = _baseFont;
        // restore original forecolor (Designer may override this)
        ForeColor = Color.DodgerBlue;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        // Let base draw text; no border/fill
        base.OnPaint(pevent);

        // Optional tiny focus rectangle for accessibility
        if (Focused && ShowFocusCues)
        {
            var r = Rectangle.Inflate(ClientRectangle, -2, -2);
            using (var pen = new Pen(Color.Gray) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot })
                pevent.Graphics.DrawRectangle(pen, r);
        }
    }
}
