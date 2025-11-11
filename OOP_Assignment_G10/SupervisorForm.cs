using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;
using OOP_Assignment_G10.Models;
using OOP_Assignment_G10.Repositories;
using System.Security.Cryptography.X509Certificates;
using System.Threading;

namespace OOP_Assignment_G10
{
    
    public partial class SupervisorForm : Form

    {

        public readonly string connectionString = "Data Source=DESKTOP-UJ4UFMF\\MSSQLSERVER03;Initial Catalog=OOPGroup10;Integrated Security=True;";
        private readonly string application;
        

        public SupervisorForm()
        {

            InitializeComponent();

        }

       

        private string supervisorID;                   // private = only use in this class , 
        private Repository repo = new Repository();    // this two is a variables declarations
 
        private void btn_view_student_Click(object sender, EventArgs e)
        {
            using (SqlConnection database_connection = new SqlConnection("OOPGroup10"))
            {
                string sql = "Select student ID,Name,Company from students where supervisorID = @id";
                //create a sqlcommand object
                SqlCommand cmd = new SqlCommand(sql, database_connection); //cmd is the middleman between C# program and ur database //a “message” ready to be sent to the SQL Server, containing both the SQL text and the database address.
                //replace @id with actual supervisor id 
                cmd.Parameters.AddWithValue("@id", supervisorID);
                //fetch the data 
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                //display in DataGridView


            }
        }


        private void sp_btnListStudent_Click(object sender, EventArgs e)
        {
            DataTable dataTable = new DataTable();

            dataTable.Columns.Add("ID");
            dataTable.Columns.Add("UID");
            dataTable.Columns.Add("JobName");

            List<Student> students = repo.GetStudents();
            List<Job> jobs = repo.GetJobs();

            foreach (Student student in students)
            {
                DataRow row = dataTable.NewRow();
                row["ID"] = student.studentID;
                row["UID"] = student.userID;
                foreach (Job job in jobs)
                {
                    if (job.jobID == student.jobID)
                    {
                        row["JobName"] = job.name;
                        break;
                    }
                }

                dataTable.Rows.Add(row);
            }



        }




        private void circularBtn1_Click(object sender, EventArgs e)
        {
            List<Evaluation> evaluations = repo.GetEvaluations();
            if (evaluations.Count > 0)
            {
                rtb2.Text = "Marks" + repo.GetEvaluations()[0].marks;
            }
            else
            {
                MessageBox.Show("Zero evaluations.");
            }
        }


        private void circularBtn2_Click(object sender, EventArgs e)
        {



            List<ApplicationForm> applicationForms = repo.GetApplications();
            foreach (ApplicationForm af in applicationForms)
            {
                rtb1.Text += "Application Status: " + af.status + "\n" +
                        "Student ID: " + af.studentID + "\n" +
                        "User Response: " + af.userResponse;
            }
            // rtb1.Text = repo.GetApplications()[0].status;
        }





        private void circularProgressBar1_Click(object sender, EventArgs e)
        {

        }

        private void SupervisorForm_Load(object sender, EventArgs e)
        {
            cpb1.Value = 0;     //initial loading value is 0% for the 'Progress Bar'
            cpb1.Minimum = 0;
            cpb1.Maximum = 100;


        }


        private void linkButton1_Click(object sender, EventArgs e)
        {
            linkButton1.Enabled = false;    //it prevent users click multiple times so it will keep loading after a laoding 
            cpb1.Visible = true;           //make the 'Progress Bar' visible when starts loading
            for (int i=0; i<=100; i++)
            {
                Thread.Sleep(2);
                cpb1.Value = i;
                cpb1.Update();                        
            }
            MessageBox.Show("Load Complete!");
            linkButton1.Enabled = true;
            cpb1.Visible = false;



            Repository repo = new Repository();


            

            List<ApplicationForm> applicationForms = repo.GetApplications();
            foreach (ApplicationForm af in applicationForms)
            {
               
               




            }
        }

        private void SPV_stu_SelectedIndexChanged(object sender, EventArgs e)
        {
            repo.
        }
    }
}

     
    
