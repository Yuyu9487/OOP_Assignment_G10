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
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            HoverEffect.ApplyHome(this);
            this.ActiveControl = home_txt_loginEmail; //set initial focus to email textbox
        }

        private void home_btnLogin_Click(object sender, EventArgs e) // login button
        {
            string email = home_txt_loginEmail.Text;
            string password = home_txt_loginPassword.Text;
            User user = repo.GetUser(email, password);
            if(user == null)
            {
                MessageBox.Show("User doesn't exist");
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

        private void home_txtPassword_Show_Click(object sender, EventArgs e)
        {
            home_txt_loginPassword.UseSystemPasswordChar = false;
            home_txtPassword_Hide.Visible = true;
            home_txtPassword_Show.Visible = false;
        }

        private void home_txtPassword_Hide_Click(object sender, EventArgs e)
        {
            home_txt_loginPassword.UseSystemPasswordChar = true;
            home_txtPassword_Hide.Visible = false;
            home_txtPassword_Show.Visible = true;
        }

        private void home_lbl_register_Click(object sender, EventArgs e)
        {
            home_panelRegister.Visible = true;
            home_panelLogin.Visible = false;
        }

        private void home_lbl_login_Click(object sender, EventArgs e)
        {
            home_panelLogin.Visible = true;
            home_panelRegister.Visible = false;
        }

        private void home_lbl_login_Forget_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Please contact admin to reset your password.");
        }

        private void home_pb_show1_Click(object sender, EventArgs e)
        {
            home_txt_registerPassword1.UseSystemPasswordChar = false;
            home_pb_show1.Visible = false;
            home_pb_hide1.Visible = true;
        }

        private void home_pb_show2_Click(object sender, EventArgs e)
        {
            home_txt_registerPassword2.UseSystemPasswordChar = false;
            home_pb_show2.Visible = false;
            home_pb_hide2.Visible = true;
        }

        private void home_pb_hide1_Click(object sender, EventArgs e)
        {
            home_txt_registerPassword1.UseSystemPasswordChar = true;
            home_pb_hide1.Visible = false;
            home_pb_show1.Visible = true;
        }

        private void home_pb_hide2_Click(object sender, EventArgs e)
        {
            home_txt_registerPassword2.UseSystemPasswordChar = true;
            home_pb_hide2.Visible = false;
            home_pb_show2.Visible = true;
        }

        private void home_btnRegister_Click(object sender, EventArgs e)
        {
            if (home_txt_registerName.Text == "")
                MessageBox.Show("Name cannot be empty.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else if (home_txt_registerEmail.Text == "")
                MessageBox.Show("Email cannot be empty.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else if (repo.checkEmail(home_txt_registerEmail.Text) == false) //email validation
                ; //message handled in repo
            else if (home_txt_registerPassword1.Text == "" || home_txt_registerPassword2.Text == "")
                MessageBox.Show("Password cannot be empty.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else if (home_txt_registerPassword1.Text != home_txt_registerPassword2.Text)
                MessageBox.Show("Passwords do not match.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else if (home_txt_registerContact.Text != "" && !home_txt_registerContact.Text.All(char.IsDigit)) //contact can be empty but must be number
                MessageBox.Show("Contact must be numeric.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
            {
                User newUser = new User
                {
                    name = home_txt_registerName.Text,
                    email = home_txt_registerEmail.Text,
                    password = home_txt_registerPassword1.Text,
                    role = "Student",
                    contact = home_txt_registerContact.Text
                };
                repo.CreateUser(newUser);
                newUser = repo.GetUser(newUser.email, newUser.password);
                Student newStudent = new Student
                {
                    userID = newUser.userID,
                    jobID = 0,
                    supervisorID = 0
                };
                repo.CreateStudent(newStudent);
                MessageBox.Show("Registration successful. You can now log in.");
                home_panelLogin.Visible = true;
                home_panelRegister.Visible = false;
                home_txt_loginEmail.Focus();

                //initialize login and register fields
                home_txt_registerName.Text = "";
                home_txt_registerEmail.Text = "";
                home_txt_registerPassword1.Text = "";
                home_txt_registerPassword2.Text = "";
                home_txt_registerContact.Text = "";
                home_txt_loginEmail.Text = "";
                home_txt_loginPassword.Text = "";
            }
        }

        private void home_lbl_loginExit_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to exit?", "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void home_lbl_registerExit_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to exit?", "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void home_txt_registerName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                home_txt_registerEmail.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void home_txt_registerEmail_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                home_txt_registerPassword1.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void home_txt_registerPassword1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                home_txt_registerPassword2.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void home_txt_registerPassword2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                home_txt_registerContact.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void home_txt_registerContact_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                home_btnRegister.PerformClick();
                e.SuppressKeyPress = true;
            }
        }

        private void home_txt_loginEmail_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                home_txt_loginPassword.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void home_txt_loginPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                home_btnLogin.PerformClick();
                e.SuppressKeyPress = true;
            }
        }
    }
}
