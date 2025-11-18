using System;
using System.Drawing;
using System.Windows.Forms;

namespace YourNamespace
{
    public class LinkButton : Label
    {
        public LinkButton()
        {
            this.ForeColor = Color.Blue;
            this.Cursor = Cursors.Hand;
            this.Font = new Font(this.Font, FontStyle.Underline);
            this.AutoSize = true; // you can disable this if you want to resize manually

            this.MouseEnter += (s, e) =>
            {
                this.ForeColor = Color.RoyalBlue;
            };

            this.MouseLeave += (s, e) =>
            {
                this.ForeColor = Color.Blue;
            };

            this.Click += (s, e) =>
            {
                OnClick(EventArgs.Empty);
            };
        }
    }
}
