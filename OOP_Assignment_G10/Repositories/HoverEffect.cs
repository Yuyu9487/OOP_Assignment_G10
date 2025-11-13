using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace OOP_Assignment_G10.Repositories
{
    internal static class HoverEffect
    {
        private static readonly Color NormalColor = Color.White;
        private static readonly Color HoverColor = Color.LightGoldenrodYellow;

        public static void Apply(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.BackColor = NormalColor;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 1;

                    btn.MouseEnter += (s, e) =>
                    {
                        btn.BackColor = HoverColor;
                    };

                    btn.MouseLeave += (s, e) =>
                    {
                        btn.BackColor = NormalColor;
                    };
                }

                if (ctrl.HasChildren)
                    Apply(ctrl);
            }
        }
    }
}
