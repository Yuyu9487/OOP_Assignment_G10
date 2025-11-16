using OOP_Assignment_G10.Models;
using OOP_Assignment_G10.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOP_Assignment_G10.AdminAdditionForm
{
    public partial class AddUserForm : Form
    {
        private int companyID;
        private Repository repo = new Repository();
        public AddUserForm()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnCreateUser_Click(object sender, EventArgs e)
        {
            string name = txtUserName.Text;
            string email = txtUserEmail.Text;
            string contact = txtUserContact.Text;
            string password1 = txtPassword1.Text;
            string password2 = txtPassword2.Text;
            if(password1 != password2)
            {
                MessageBox.Show("Please enter the same password.");
                return;
            }
            User user = new User()
            {
                name = name,
                email = email,
                contact = contact,
                password = password1
            };
            switch (cmbRole.SelectedIndex)
            {
                case 0:
                    user.role = "Student";
                    repo.CreateUser(user);
                    break;
                case 1:
                    break;
                case 2:
                    break;
                case 3:
                    break;
                default:
                    MessageBox.Show("Please Choice a Role.");
                    break;
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtCompany.ResetText();
            txtPassword1.ResetText();
            txtPassword2.ResetText();
            txtUserContact.ResetText();
            txtUserEmail.ResetText();
            txtUserName.ResetText();
            companyID = 0;
        }
    }
}
