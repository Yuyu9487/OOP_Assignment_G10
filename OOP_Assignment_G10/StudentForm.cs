using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOP_Assignment_G10
{
    public partial class StudentForm : Form
    {
        public StudentForm()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void stu_btn_hideMenu_Click(object sender, EventArgs e)
        {
            stu_panel_menu.Hide();
            stu_panel_internSub.Hide();
        }

        private void stu_btn_showMenu_Click(object sender, EventArgs e)
        {
            stu_panel_menu.Show();
        }

        private void stu_btn_internMain_Click(object sender, EventArgs e)
        {
            if (!stu_panel_internSub.Visible)
            {
                stu_panel_internSub.Show();
            }
            else
            {
                stu_panel_internSub.Hide();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

    }
}
