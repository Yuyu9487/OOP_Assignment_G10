using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using OOP_Assignment_G10.AdminInputForm;
using OOP_Assignment_G10.Models;
using OOP_Assignment_G10.Repositories;

namespace OOP_Assignment_G10
{
    public partial class AdminForm : Form
    {
        public static string[] userRoles = new string[] { null, "Student", "Supervisor", "HR", "Admin" };

        private User _user;
        private int panelIndex = 0;
        private Panel[] panels;
        private Repository repo = new Repository();

        private Student _student;
        private Supervisor _supervisor;
        private HumanResource _humanResource;

        private int currentRoleIndex = 0;
        public AdminForm(User user)
        {
            InitializeComponent();
            panels = new Panel[]{ admin_panel_User };
            this._user = user;
            cmbUserRole.SelectedIndex = 0;
        }

        // Main Admin Menu

        private void admin_btnOpenProfile_Click(object sender, EventArgs e)
        {

        }

        private void admin_btnOpenUserPanel_Click(object sender, EventArgs e)
        {
            admin_panel_User.Visible = !admin_panel_User.Visible;
            if (admin_panel_User.Visible) displayUser_dgvUsers();
        }

        private void admin_btnOpenCompanyPanel_Click(object sender, EventArgs e)
        {
            admin_panel_Company.Visible = !admin_panel_Company.Visible;
            if (admin_panel_Company.Visible) displayCompany_dgvCompanies();
        }

        private void admin_btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
            HomeForm homeForm = new HomeForm();
            homeForm.Show();
        }

        // User Management

        private void displayUser_dgvUsers()
        {
            string userNameFilter = txtUserNameFilter.Text.Trim();
            if (string.IsNullOrEmpty(userNameFilter)) userNameFilter = "";

            DataTable datatable = new DataTable();

            datatable.Columns.Add("ID");
            datatable.Columns.Add("Name");
            datatable.Columns.Add("Role");
            datatable.Columns.Add("Contact");
            datatable.Columns.Add("Email");
            datatable.Columns.Add("Password");

            List<User> users = repo.GetUsers(userNameFilter, userRoles[currentRoleIndex]);

            foreach (User user in users)
            {
                DataRow row = datatable.NewRow();
                row["ID"] = user.userID;
                row["Name"] = user.name;
                row["Email"] = user.email;
                row["Password"] = user.password;
                row["Contact"] = user.contact;
                row["Role"] = user.role;

                datatable.Rows.Add(row);
            }
            dgvUsers.DataSource = datatable;
        }

        private void btn_DeleteUser_Click(object sender, EventArgs e)
        {
            //find the selected user ID from the datagridview
            if(dgvUsers.SelectedRows != null && dgvUsers.SelectedRows.Count > 0)
            {
                int userID = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells[0].Value);
                repo.DeleteUser(userID);
            }
        }

        private void cmbUserRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentRoleIndex = cmbUserRole.SelectedIndex;
        }

        private void btnUserSearch_Click(object sender, EventArgs e)
        {
            displayUser_dgvUsers();
        }

        private void btnUserList_EditUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows == null || dgvUsers.SelectedRows.Count < 1) return;
            switch (dgvUsers.SelectedRows[0].Cells["Role"].Value.ToString())
            {
                case "Student":
                    int userID = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells[0].Value);
                    Student student = repo.GetStudent(userID);
                    if (student != null)
                    {
                        this._student = student;
                    }
                    loadStudentProfile();
                    break;
                default:
                    break;
            }
        }

        // Student Profile

        private void clearStudentProfile()
        {
            txtStudentUserID.ResetText();
            txtStudentName.ResetText();
            txtStudentEmail.ResetText();
            txtStudentContact.ResetText();
            txtStudent_JobID.ResetText();
            txtStudent_JobName.ResetText();
            txtStudent_JobSalary.ResetText();
            txtStudent_JobCompanyName.ResetText();
            txtStudent_JobStartDate.ResetText();
            txtStudent_JobEndDate.ResetText();
            txtStudent_SupervisorName.ResetText();
            txtStudent_SupervisorID.ResetText();
            txtStudent_SupervisorEmail.ResetText();
            txtStudent_SupervisorContact.ResetText();
        }

        private void loadStudentProfile()
        {
            if (_student == null) return;
            clearStudentProfile();
            admin_panelStudentProfile.Show();
            User studentUser = repo.GetUser(_student.userID);
            Job studentJob = repo.GetJob(_student.jobID);
            Supervisor studentSupervisor = repo.GetSupervisor(_student.supervisorID);
            txtStudentUserID.Text = studentUser.userID.ToString();
            txtStudentName.Text = studentUser.name;
            txtStudentEmail.Text = studentUser.email;
            txtStudentContact.Text = studentUser.contact;
            if (studentJob != null)
            {
                ApplicationForm studentApplication = repo.GetAcceptedApplicationWithStudentID(_student.studentID);
                Company studentCompany = repo.GetCompany(studentJob.companyID);
                txtStudent_JobID.Text = studentJob.jobID.ToString();
                txtStudent_JobName.Text = studentJob.name;
                txtStudent_JobSalary.Text = studentApplication.salary.ToString();
                txtStudent_JobCompanyName.Text = studentCompany.name;
                txtStudent_JobStartDate.Text = studentApplication.startDate.ToString("yyyy-MM-dd");
                txtStudent_JobEndDate.Text = studentApplication.startDate.AddDays(studentApplication.duration).ToString("yyyy-MM-dd");
            }
            if (studentSupervisor != null)
            {
                User supervisorUser = repo.GetUser(studentSupervisor.userID);
                txtStudent_SupervisorName.Text = supervisorUser.name;
                txtStudent_SupervisorID.Text = supervisorUser.userID.ToString();
                txtStudent_SupervisorEmail.Text = supervisorUser.email;
                txtStudent_SupervisorContact.Text = supervisorUser.contact;
            }
        }

        private void admin_btnStudentClose_Click(object sender, EventArgs e)
        {
            admin_panelStudentProfile.Visible = false;
        }

        private void btnStudentProfileReset_Click(object sender, EventArgs e)
        {
            loadStudentProfile();
        }

        private void btnStudentProfileSave_Click(object sender, EventArgs e)
        {
            int studentUserID = 0, studentJobID = 0, studentSupervisorID = 0;
            int.TryParse(txtStudentUserID.Text.Trim(), out studentUserID);
            int.TryParse(txtStudentUserID.Text.Trim(), out studentJobID);
            int.TryParse(txtStudentUserID.Text.Trim(), out studentSupervisorID);
            string studentName = txtStudentName.Text.Trim();
            string studentEmail = txtStudentEmail.Text.Trim();
            string studentContact = txtStudentContact.Text.Trim();
            if (studentUserID == 0 || string.IsNullOrEmpty(studentName) || string.IsNullOrEmpty(studentEmail) || string.IsNullOrEmpty(studentContact))
            {
                MessageBox.Show("Please fill in all student details.");
                return;
            }

            User updateUser = new User()
            {
                userID = _student.userID,
                name = studentName,
                email = studentEmail,
                contact = studentContact
            };
            Student updateStudent = new Student()
            {
                studentID = _student.studentID,
                userID = studentUserID,
                jobID = studentJobID,
                supervisorID = studentSupervisorID
            };
            repo.UpdateUser(updateUser);
            repo.UpdateStudent(updateStudent);
        }

        private void btnStudentChangeJob_Click(object sender, EventArgs e)
        {
            ChangeJobForm changeJobForm = new ChangeJobForm();
            changeJobForm.ShowDialog(this);
            if(changeJobForm.DialogResult == DialogResult.OK)
            {
                int jobID = changeJobForm.jobIDResult;
                repo.GetJob(jobID);
                Job studentJob = repo.GetJob(jobID);
                Company studentCompany = repo.GetCompany(studentJob.companyID);
                txtStudent_JobID.Text = studentJob.jobID.ToString();
                txtStudent_JobName.Text = studentJob.name;
                txtStudent_JobCompanyName.Text = studentCompany.name;
            }
        }

        private void btnStudent_ChangePassword_Click(object sender, EventArgs e)
        {
            string password = Interaction.InputBox("Enter new password.", "Change Student '" + txtStudentName.Text.Trim() + "' Password", null);
            if (string.IsNullOrEmpty(password)) return;
            repo.UpdateUserPassword(_student.userID, password);
        }

        // company management

        private void displayCompany_dgvCompanies()
        {
            string companyNameFilter = txtCompanyNameFilter.Text.Trim();
            if (string.IsNullOrEmpty(companyNameFilter)) companyNameFilter = "";

            DataTable datatable = new DataTable();

            datatable.Columns.Add("ID");
            datatable.Columns.Add("Name");
            datatable.Columns.Add("Location");

            List<Company> companies = repo.GetCompanies();

            foreach (Company company in companies)
            {
                var row = datatable.NewRow();
                row["ID"] = company.companyID;
                row["Name"] = company.name;
                row["Location"] = company.location;

                datatable.Rows.Add(row);
            }
            dgvCompanies.DataSource = datatable;
        }

        private void btnCompanySearch_Click(object sender, EventArgs e)
        {

        }
    }
}
