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
    public partial class HRProfileForm : Form
    {
        private HumanResource _HR;
        private User _user;
        private Repository repo = new Repository();
        public HRProfileForm(HumanResource HR)
        {
            InitializeComponent();
            _HR = HR;
            _user = repo.GetUser(HR.userID);
            loadHRProfile();
        }

        private void clearHRProfile()
        {
            txtHRUserID.ResetText();
            txtHRName.ResetText();
            txtHREmail.ResetText();
            txtHRContact.ResetText();
        }

        private void loadHRProfile()
        {
            clearHRProfile();
            _user = repo.GetUser(_HR.userID);
            txtHRUserID.Text = _user.userID.ToString();
            txtHRName.Text = _user.name;
            txtHREmail.Text = _user.email;
            txtHRContact.Text = _user.contact;
        }

        private void btnHRClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnHRProfileSave_Click(object sender, EventArgs e)
        {
            int HRUserID = 0;
            int.TryParse(txtHRUserID.Text, out HRUserID);
            string name = txtHRName.Text.Trim(), email = txtHRContact.Text.Trim(), contact = txtHRContact.Text.Trim();
            if(string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(contact))
            {
                MessageBox.Show("Please enter all profile detail.");
                return;
            }

            User updateUser = new User()
            {
                userID = _user.userID,
                name = name,
                email = email,
                contact = contact
            };
            repo.UpdateUser(updateUser);
        }

        private void btnHR_ChangePassword_Click(object sender, EventArgs e)
        {
            string password = Interaction.InputBox("Enter new password.", "Change HR '" + txtHRName.Text.Trim() + "' Password", null);
            if (string.IsNullOrEmpty(password)) return;
            repo.UpdateUserPassword(_user.userID, password);
        }
    }
}
