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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace OOP_Assignment_G10.AdminInputForm
{
    public partial class StudentProfileForm : Form
    {
        private Student _student;
        private Repository repo = new Repository();
        public StudentProfileForm(Student student)
        {
            InitializeComponent();
            _student = student;
            loadStudentProfile();
        }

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

        private void btnStudentClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnStudentProfileReset_Click(object sender, EventArgs e)
        {
            loadStudentProfile();
        }

        private void btnStudentProfileSave_Click(object sender, EventArgs e)
        {
            int studentUserID = 0, studentJobID = 0, studentSupervisorID = 0;
            int.TryParse(txtStudentUserID.Text.Trim(), out studentUserID);
            int.TryParse(txtStudent_JobID.Text.Trim(), out studentJobID);
            int.TryParse(txtStudent_SupervisorID.Text.Trim(), out studentSupervisorID);
            string studentName = txtStudentName.Text.Trim();
            string studentEmail = txtStudentEmail.Text.Trim();
            string studentContact = txtStudentContact.Text.Trim();
            if (studentUserID == 0 || string.IsNullOrEmpty(studentName) || string.IsNullOrEmpty(studentEmail))
            {
                MessageBox.Show("Please fill in all student details.");
                return;
            }
            else if (repo.checkEmail(studentEmail)) return;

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
                userID = _student.userID,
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
            if (changeJobForm.DialogResult == DialogResult.OK)
            {
                int jobID = changeJobForm.jobIDResult;
                Job studentJob = repo.GetJob(jobID);
                Company studentCompany = repo.GetCompany(studentJob.companyID);
                txtStudent_JobID.Text = studentJob.jobID.ToString();
                txtStudent_JobName.Text = studentJob.name;
                txtStudent_JobCompanyName.Text = studentCompany.name;
            }
        }

        private void btnStudentChangeSupervisor_Click(object sender, EventArgs e)
        {
            ChangeSupervisorForm changeSupervisorForm = new ChangeSupervisorForm();
            changeSupervisorForm.ShowDialog(this);
            if(changeSupervisorForm.DialogResult == DialogResult.OK)
            {
                int supervisorUserID = changeSupervisorForm.supervisorUserIDResult;
                User supervisorUser = repo.GetUser(supervisorUserID);
                txtStudent_SupervisorName.Text = supervisorUser.name;
                txtStudent_SupervisorID.Text = supervisorUser.userID.ToString();
                txtStudent_SupervisorEmail.Text = supervisorUser.email;
                txtStudent_SupervisorContact.Text = supervisorUser.contact;
            }
        }

        private void btnStudent_ChangePassword_Click(object sender, EventArgs e)
        {
            string password = Interaction.InputBox("Enter new password.", "Change Student '" + txtStudentName.Text.Trim() + "' Password", null);
            if (string.IsNullOrEmpty(password)) return;
            repo.UpdateUserPassword(_student.userID, password);
        }
    }
}
