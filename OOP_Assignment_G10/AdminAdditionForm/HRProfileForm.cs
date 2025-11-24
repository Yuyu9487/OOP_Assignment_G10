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
            HoverEffect.Apply(this);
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
            txtCompanyID.ResetText();
            txtCompanyName.ResetText();
            txtCompanyLocation.ResetText();
        }

        private void loadHRProfile()
        {
            clearHRProfile();
            _HR = repo.GetHumanResource(_user.userID);
            _user = repo.GetUser(_HR.userID);
            txtHRUserID.Text = _user.userID.ToString();
            txtHRName.Text = _user.name;
            txtHREmail.Text = _user.email;
            txtHRContact.Text = _user.contact;

            Company company = repo.GetCompany(_HR.companyID);
            txtCompanyID.Text = company.companyID.ToString();
            txtCompanyName.Text = company.name;
            txtCompanyLocation.Text = company.location;
        }

        private void btnHRClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnHRProfileSave_Click(object sender, EventArgs e)
        {
            int companyID = 0;
            int.TryParse(txtCompanyID.Text, out companyID);
            string name = txtHRName.Text.Trim(), email = txtHREmail.Text.Trim(), contact = txtHRContact.Text.Trim();
            if(string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please enter all profile detail.");
                return;
            }
            else if (!repo.checkEmail(email, _HR.userID)) return;

            User updateUser = new User()
            {
                userID = _user.userID,
                name = name,
                email = email,
                contact = contact
            };

            HumanResource updateHR = new HumanResource()
            {
                HRID = _HR.HRID,
                userID = _user.userID,
                companyID = companyID
            };
            string updateInfo = "";
            if(repo.UpdateUser(updateUser)) updateInfo += "User Update Sussesfully.\n";
            else updateInfo += "User Update Fail.\n";
            if(repo.UpdateHumanResource(updateHR)) updateInfo += "HR Update Sussesfully.\n";
            else updateInfo += "HR Update Fail.\n";
            loadHRProfile();
            MessageBox.Show(updateInfo, "Update Infomation", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnHR_ChangePassword_Click(object sender, EventArgs e)
        {
            string password = Interaction.InputBox("Enter new password.", "Change HR '" + txtHRName.Text.Trim() + "' Password", null);
            if (string.IsNullOrEmpty(password)) return;
            repo.UpdateUserPassword(_user.userID, password);
        }

        private void btnChangeCompany_Click(object sender, EventArgs e)
        {
            ChangeCompanyForm changeCompanyForm = new ChangeCompanyForm();
            changeCompanyForm.ShowDialog();
            if(changeCompanyForm.DialogResult == DialogResult.OK)
            {
                int companyID = changeCompanyForm.companyIDResult;
                Company company = repo.GetCompany(companyID);
                txtCompanyID.Text = company.companyID.ToString();
                txtCompanyName.Text = company.name;
                txtCompanyLocation.Text = company.location;
            }
        }

        private void btnHRProfileReset_Click(object sender, EventArgs e)
        {
            loadHRProfile();
        }
    }
}
