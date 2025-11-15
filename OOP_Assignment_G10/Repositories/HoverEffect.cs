using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.CompilerServices;

namespace OOP_Assignment_G10.Repositories
{
    internal static class HoverEffect //provides hover effect functionality
    {
        private static readonly Color NormalColor = Color.White;
        private static readonly Color HoverColor = Color.LightCyan;

        public static void Apply(Control parent) //applies hover effect
        {
            
            foreach (Control ctrl in parent.Controls) //iterates through all controls in the parent control
            {
                if (ctrl is Button btn) //checks if control is a button
                {
                    btn.BackColor = NormalColor;

                    btn.MouseEnter += (s, e) =>
                    {
                        btn.BackColor = HoverColor;
                        btn.Cursor = Cursors.Hand;
                        btn.Font = new Font(btn.Font, FontStyle.Underline);
                    };

                    btn.MouseLeave += (s, e) =>
                    {
                        btn.BackColor = NormalColor;
                        //if it is bolded, remain bolded but remove underline
                        btn.Font = btn.Font.Style.HasFlag(FontStyle.Bold) ? new Font(btn.Font, FontStyle.Bold) : new Font(btn.Font, FontStyle.Regular);


                    };
                }

                if (ctrl.HasChildren) //recursively applies to child controls
                    Apply(ctrl);
            }
        }
    }
}
