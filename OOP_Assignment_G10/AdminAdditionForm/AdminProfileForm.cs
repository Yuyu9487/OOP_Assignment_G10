using Microsoft.VisualBasic;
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
    public partial class AdminProfileForm : Form
    {
        private User _user;
        private Repository repo = new Repository();
        public AdminProfileForm(User user)
        {
            InitializeComponent();
            HoverEffect.Apply(this);
            _user = user;
            loadProfile();
        }

        private void btnAdminClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void loadProfile()
        {
            _user = repo.GetUser(_user.userID);
            txtAdminUserID.Text = _user.userID.ToString();
            txtAdminName.Text = _user.name;
            txtAdminContact.Text = _user.contact;
            txtAdminEmail.Text = _user.email;
        }

        private void btnAdminProfileSave_Click(object sender, EventArgs e)
        {
            string name = txtAdminName.Text.Trim(), contact = txtAdminContact.Text.Trim(), email = txtAdminEmail.Text.Trim();
            if(string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please fill all profile detail.");
                return;
            }
            else if (!repo.checkEmail(email, _user.userID)) return;

            User user = new User()
            {
                userID = _user.userID,
                name = name,
                contact = contact,
                email = email
            };
            if (repo.UpdateUser(user)) MessageBox.Show("Update User Sussesfully.");
            else MessageBox.Show("Update User Fail.");
        }

        private void btnAdminProfileReset_Click(object sender, EventArgs e)
        {
            loadProfile();
        }

        private void btnAdmin_ChangePassword_Click(object sender, EventArgs e)
        {
            string password = Interaction.InputBox("Enter new password.", "Change Admin '" + txtAdminName.Text.Trim() + "' Password", null);
            if (string.IsNullOrEmpty(password)) return;
            repo.UpdateUserPassword(_user.userID, password);
        }
    }
}
