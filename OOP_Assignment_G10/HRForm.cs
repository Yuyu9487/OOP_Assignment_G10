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
    public partial class HRForm : Form
    {
        public HRForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            HR_closeMenu.Hide();
            HR_mainMenu.Hide();
            HR_openMenu.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void HR_openMainBar_Click(object sender, EventArgs e)
        {
            HR_closeMenu.Show();
            HR_mainMenu.Show();
            HR_openMenu.Hide();

        }

        private void HR_btnCancelAddJob_Click(object sender, EventArgs e)
        {
            HR_btnCancelAddJob.Hide();
            HR_AddRoleTextBox.Hide();
            HR_btnWriteAddJob.Hide();
        }

        private void HR_btnAddJob_Click(object sender, EventArgs e)
        {
            HR_btnCancelAddJob.Show();
            HR_AddRoleTextBox.Show();
            HR_btnWriteAddJob.Show();
        }

        private void HR_btnRevApply_Click(object sender, EventArgs e)
        {
            if (HR_panel_internOffer.Visible)
            {
                HR_panel_internOffer.Hide();
            }
            else
            {
                HR_panel_internOffer.Show();
            }
            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }
    }
}