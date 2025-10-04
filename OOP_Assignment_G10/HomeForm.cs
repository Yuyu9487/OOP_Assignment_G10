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
    public partial class HomeForm : Form
    {
        public HomeForm()
        {
            InitializeComponent();
        }

        private void cboRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(home_cboRole.SelectedIndex != -1)
            {

            }
        }

        // open rigister panel
        private void btnToRegister_Click(object sender, EventArgs e)
        {
            home_panelRegister.Visible = true;
            home_panelLogin.Visible = false;
            home_btnLogin.BackColor = Color.Green;
        }

        // open login panel
        private void btnToLogin_Click(object sender, EventArgs e)
        {
            home_panelLogin.Visible = true;
            home_panelRegister.Visible = false;
        }

        private void HomeForm_Load(object sender, EventArgs e)
        {
            int apple = 0;
        }
    }
}
