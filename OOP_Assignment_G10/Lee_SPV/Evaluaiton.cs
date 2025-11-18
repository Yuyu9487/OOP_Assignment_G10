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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace OOP_Assignment_G10.Lee_SPV
{
    public partial class SPV_form2 : Form
    {
        private Student _student; // FROM Model
        private User _user;      // FROM Model
        private Repository repo = new Repository();

        private SupervisorForm _parent;  //store reference to the SupervisorForm on line 27 '_parent = parent'
        
        public SPV_form2()  
        {
            InitializeComponent();
            //save user for later use 

            
        }

        


        private void ClearStudentProfile()
        {
            SPV2_marks.ResetText();
           
            SPV2_feedback.ResetText();
            SPV2_stuname.ResetText();
            SPV2_eva.ResetText();
           
        }

        private void SPV2_reset_Click(object sender, EventArgs e)
        {
            ClearStudentProfile();
        }

        /*
        private void SPV2_loadform(object sender, EventArgs e)
        {
            
            if (_student == null) return;
            clearStudentProfile();
            User studentUser = repo.GetUser(_student.userID); // _student = Student table (whole row) , userID = column in Student table
            Student studentAll = repo.GetUser(_user.name);
            Supervisor studentSupervisor = repo.GetSupervisor(_student.supervisorID);
            SPV2_status.Text = studentUser.userID.ToString();
            SPV2_startdate.Text = studentUser.name;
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
            
        */
    private void SPV2_Load(object sender, EventArgs e)
    {

    }

    private void textBox1_TextChanged(object sender, EventArgs e)
    {





    }

        /* 
    private void SPV_Save_Click(object sender, EventArgs e)
    {
        int studentUserID = 0, studentJobID = 0, studentSupervisorID = 0;
        int.TryParse(SPV2_stu.Text.Trim(), out studentUserID); //convert -> store value inside studentUserID
        int.TryParse(txtStudent_JobID.Text.Trim(), out studentJobID);
        int.TryParse(txtStudent_SupervisorID.Text.Trim(), out studentSupervisorID);
        string studentName = txtStudentName.Text.Trim();
        string studentEmail = txtStudentEmail.Text.Trim();
        string studentContact = txtStudentContact.Text.Trim();
        if (studentUserID == 0 || string.IsNullOrEmpty(studentName) || string.IsNullOrEmpty(studentEmail) || string.IsNullOrEmpty(studentContact))
        {
            MessageBox.Show("Please fill in all student details.");
            return;
        }
    }

        */
    private void SPV2_cancel_Click(object sender, EventArgs e)
    {

    }

        private void SPV2_exit_Click(object sender, EventArgs e)
        {
            SupervisorForm f1 = new SupervisorForm(_user);
            this.Hide();
            f1.Show();
            
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void SPV_form2_Load(object sender, EventArgs e)
        {

        }

        private void SPV2_Save_Click(object sender, EventArgs e)
        {
            Evaluation save_eva = new Evaluation()
            {
                feedback = SPV2_feedback.Text.ToString(),
                marks = int.Parse(SPV2_marks.Text)
            };
        }
        
       

       
    }
}
           