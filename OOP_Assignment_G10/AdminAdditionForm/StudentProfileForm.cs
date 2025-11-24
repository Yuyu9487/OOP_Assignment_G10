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
            HoverEffect.Apply(this);
            _student = student;
            loadStudentProfile();
        }

        // clear all textboxes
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

        // load student profile data into textboxes
        private void loadStudentProfile()
        {
            if (_student == null) return;
            clearStudentProfile();
            _student = repo.GetStudent(_student.userID);
            User studentUser = repo.GetUser(_student.userID);
            Job studentJob = repo.GetJob(_student.jobID);
            Supervisor studentSupervisor = repo.GetSupervisor(_student.supervisorID);
            txtStudentUserID.Text = studentUser.userID.ToString();
            txtStudentName.Text = studentUser.name;
            txtStudentEmail.Text = studentUser.email;
            txtStudentContact.Text = studentUser.contact;
            // load job info
            if (studentJob != null)
            {
                ApplicationForm studentApplication = repo.GetAcceptedApplicationWithStudentID(_student.studentID);
                Company studentCompany = repo.GetCompany(studentJob.companyID);
                txtStudent_JobID.Text = studentJob.jobID.ToString();
                txtStudent_JobName.Text = studentJob.name;
                txtStudent_JobCompanyName.Text = studentCompany.name;
                if(studentApplication != null)
                {
                    txtStudent_JobSalary.Text = studentApplication.salary.ToString();
                    txtStudent_JobStartDate.Text = studentApplication.startDate.ToString("yyyy-MM-dd");
                    txtStudent_JobEndDate.Text = studentApplication.startDate.AddDays(studentApplication.duration).ToString("yyyy-MM-dd");
                }
            }
            // load supervisor info
            if (studentSupervisor != null)
            {
                User supervisorUser = repo.GetUser(studentSupervisor.userID);
                txtStudent_SupervisorName.Text = supervisorUser.name;
                txtStudent_SupervisorID.Text = studentSupervisor.supervisorID.ToString();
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

        // save updated student profile info
        private void btnStudentProfileSave_Click(object sender, EventArgs e)
        {
            int studentJobID = 0, studentSupervisorID = 0;
            int.TryParse(txtStudent_JobID.Text.Trim(), out studentJobID);
            int.TryParse(txtStudent_SupervisorID.Text.Trim(), out studentSupervisorID);
            string studentName = txtStudentName.Text.Trim();
            string studentEmail = txtStudentEmail.Text.Trim();
            string studentContact = txtStudentContact.Text.Trim();
            if (string.IsNullOrEmpty(studentName) || string.IsNullOrEmpty(studentEmail))
            {
                MessageBox.Show("Please fill in all student details.");
                return;
            }
            else if (!repo.checkEmail(studentEmail, _student.userID)) return;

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

            string updateInfo = "";
            if (repo.UpdateUser(updateUser)) updateInfo += "User Update Succesfully.\n";
            else updateInfo += "User Update Fail.\n";
            if (repo.UpdateStudent(updateStudent)) updateInfo += "Student Update Succesfully.\n";
            else updateInfo += "Student Update Fail.\n";

            MessageBox.Show(updateInfo, "Update Infomation", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // open change job form to select new job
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

        // open Change supervisor form to select new supervisor
        private void btnStudentChangeSupervisor_Click(object sender, EventArgs e)
        {
            ChangeSupervisorForm changeSupervisorForm = new ChangeSupervisorForm();
            changeSupervisorForm.ShowDialog(this);
            if(changeSupervisorForm.DialogResult == DialogResult.OK)
            {
                int supervisorID = changeSupervisorForm.supervisorIDResult;
                Supervisor supervisor = repo.GetSupervisor(supervisorID);
                User supervisorUser = repo.GetUser(supervisor.userID);
                txtStudent_SupervisorName.Text = supervisorUser.name;
                txtStudent_SupervisorID.Text = supervisorID.ToString();
                txtStudent_SupervisorEmail.Text = supervisorUser.email;
                txtStudent_SupervisorContact.Text = supervisorUser.contact;
            }
        }

        // change student password
        private void btnStudent_ChangePassword_Click(object sender, EventArgs e)
        {
            string password = Interaction.InputBox("Enter new password.", "Change Student '" + txtStudentName.Text.Trim() + "' Password", null);
            if (string.IsNullOrEmpty(password)) return;
            repo.UpdateUserPassword(_student.userID, password);
        }
    }
}
