using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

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
                    };

                    btn.MouseLeave += (s, e) =>
                    {
                        btn.BackColor = NormalColor;
                    };
                }

                if (ctrl.HasChildren) //recursively applies to child controls
                    Apply(ctrl);
            }
        }
    }
}
