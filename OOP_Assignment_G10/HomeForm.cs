using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using OOP_Assignment_G10.Models;
using OOP_Assignment_G10.Repositories;

namespace OOP_Assignment_G10
{
    public partial class HomeForm : Form
    {
        Repository repo = new Repository();
        public HomeForm()
        {
            InitializeComponent();
            HoverEffect.Apply(this);
            home_txtEmail_l.Focus();
        }

        // open register panel
        private void btnToRegister_Click(object sender, EventArgs e)
        {
            home_panelRegister.Visible = true;
            home_panelLogin.Visible = false;
        }

        // open login panel
        private void btnToLogin_Click(object sender, EventArgs e)
        {
            home_panelLogin.Visible = true;
            home_panelRegister.Visible = false;
        }

        private void home_btnRegister_Click(object sender, EventArgs e)
        {
        }

        private void home_btnLogin_Click(object sender, EventArgs e) // login button
        {
            string email = home_txtEmail_l.Text;
            string password = home_txtPassword_l.Text;
            User user = repo.GetUser(email, password);
            if(user == null)
            {
                MessageBox.Show("can't found user");
                return;
            }
            if (user.role == "Admin")
            {
                this.Hide();
                AdminForm adminForm = new AdminForm(user);
                adminForm.ShowDialog();
            }
            if (user.role == "Student")
            {
                this.Hide();
                StudentForm studentForm = new StudentForm(user);
                studentForm.ShowDialog();
            }
            if (user.role == "Supervisor")
            {
                this.Hide();
                SupervisorForm supervisorForm = new SupervisorForm(user);
                supervisorForm.ShowDialog();
            }
            if (user.role == "HR")
            {
                this.Hide();
                HRForm _HRForm = new HRForm(user);
                _HRForm.ShowDialog();
            }

        }

        private void HomeForm_Load(object sender, FormClosedEventArgs e)
        {
           
        }

        private void home_txtPassword_Show_Click(object sender, EventArgs e)
        {
            home_txtPassword_l.UseSystemPasswordChar = false;
            home_txtPassword_Hide.Visible = true;
            home_txtPassword_Show.Visible = false;
        }

        private void home_txtPassword_Hide_Click(object sender, EventArgs e)
        {
            home_txtPassword_l.UseSystemPasswordChar = true;
            home_txtPassword_Hide.Visible = false;
            home_txtPassword_Show.Visible = true;
        }

        private void home_txtPassword_Forget_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Please contact admin to reset your password.");
        }

        private void home_txtEmail_l_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                home_txtPassword_l.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void home_txtPassword_l_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                home_btnLogin.PerformClick();
                e.SuppressKeyPress = true;
            }
        }
    }
}
