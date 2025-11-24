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
    public partial class CreateUserForm : Form
    {
        private int companyID;
        private Repository repo = new Repository();
        public CreateUserForm()
        {
            InitializeComponent();
            HoverEffect.Apply(this);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        // create user with basic info
        private void btnCreateUser_Click(object sender, EventArgs e)
        {
            string name = txtUserName.Text.Trim();
            string email = txtUserEmail.Text.Trim();
            string contact = txtUserContact.Text.Trim();
            string password1 = txtPassword1.Text.Trim();
            string password2 = txtPassword2.Text.Trim();

            //checking input validity
            if(string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password1))
            {
                MessageBox.Show("Please enter the user details.");
                return;
            }
            if (!repo.checkEmail(email)) return;
            if (password1 != password2)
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
                    user = repo.GetUser(user.email, user.password);
                    Student student = new Student()
                    {
                        userID = user.userID
                    };
                    repo.CreateStudent(student);
                    break;
                case 1:
                    user.role = "Supervisor";
                    repo.CreateUser(user);
                    user = repo.GetUser(user.email, user.password);
                    Supervisor supervisor = new Supervisor()
                    {
                        userID = user.userID
                    };
                    repo.CreateSupervisor(supervisor);
                    break;
                case 2:
                    if(companyID < 1)
                    {
                        MessageBox.Show("Please choice a Company to create a HR.");
                        return;
                    }
                    user.role = "HR";
                    repo.CreateUser(user);
                    user = repo.GetUser(user.email, user.password);
                    HumanResource humanResource = new HumanResource()
                    {
                        userID = user.userID,
                        companyID = companyID
                    };
                    repo.CreateHumanResource(humanResource);
                    break;
                case 3:
                    user.role = "Admin";
                    repo.CreateUser(user);
                    break;
                default:
                    MessageBox.Show("Please choice a Role.");
                    break;
            }

            if(cmbRole.SelectedIndex != -1) Close();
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

        private void btnChoiceCompany_Click(object sender, EventArgs e)
        {
            ChangeCompanyForm changeCompanyForm = new ChangeCompanyForm();
            changeCompanyForm.ShowDialog();
            if (changeCompanyForm.DialogResult != DialogResult.OK) return;
            companyID = changeCompanyForm.companyIDResult;
            Company company = repo.GetCompany(companyID);
            txtCompany.Text = company.name;
        }
    }
}
