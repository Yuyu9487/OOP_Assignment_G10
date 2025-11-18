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
        private static readonly Color HomeNormalColor = Color.SkyBlue;
        private static readonly Color HomeHoverColor = Color.DeepSkyBlue;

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
                        btn.Font = new Font(btn.Font, btn.Font.Style | FontStyle.Underline);
                    };

                    btn.MouseLeave += (s, e) =>
                    {
                        btn.BackColor = NormalColor;
                        //if it is bolded, remain bolded but remove underline
                        btn.Font = new Font(btn.Font, btn.Font.Style & ~FontStyle.Underline);
                    };
                }

                if (ctrl.HasChildren) //recursively applies to child controls
                    Apply(ctrl);
            }
        }

        public static void ApplyHome(Control parent) //applies hover effect
        {
            foreach (Control ctrl in parent.Controls) //iterates through all controls in the parent control
            {
                if (ctrl is Button btn) //checks if control is a button
                {
                    btn.BackColor = HomeNormalColor;

                    btn.MouseEnter += (s, e) =>
                    {
                        btn.BackColor = HomeHoverColor;
                        btn.Cursor = Cursors.Hand;
                        btn.Font = new Font(btn.Font, btn.Font.Style | FontStyle.Underline);
                    };

                    btn.MouseLeave += (s, e) =>
                    {
                        btn.BackColor = HomeNormalColor;
                        //if it is bolded, remain bolded but remove underline
                        btn.Font = new Font(btn.Font, btn.Font.Style & ~FontStyle.Underline);
                    };
                }

                if (ctrl.HasChildren) //recursively applies to child controls
                    ApplyHome(ctrl);
            }
        }
    }
}
