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
    }
}