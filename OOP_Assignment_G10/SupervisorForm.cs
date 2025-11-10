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


        private string supervisorID;
        private Repository repo = new Repository();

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
                foreach(Job job in jobs)
                {
                    if(job.jobID == student.jobID)
                    {
                        row["JobName"] = job.name;
                        break;
                    }
                }

                dataTable.Rows.Add(row);
            }

            sp_studentList.DataSource = dataTable;    

        }
    

   

        private void circularBtn1_Click(object sender, EventArgs e)
        {
            for (int i = 1; i <= 100; i++)
            {
                Thread.Sleep(5);
                circularProgressBar1.Value = i;
                circularProgressBar1.Update();
            }

        }


        private void circularBtn2_Click(object sender, EventArgs e)
        {
            for ( int t = 0; t < 100; t++)
            {
                Thread.Sleep(10);
                circularProgressBar1.Value = t;
                circularProgressBar1.Update();
            }
            rtb1.ResetText();

           


            List<ApplicationForm> applicationForms = repo.GetApplications();
            foreach(ApplicationForm af in applicationForms)
            {
                rtb1.Text += "Application Status: " + af.status + "\n" +
                        "Student ID: " + af.studentID + "\n";
            }
            // rtb1.Text = repo.GetApplications()[0].status;
        }

        private void circularProgressBar1_Click(object sender, EventArgs e)
        {

        }

        private void SupervisorForm_Load(object sender, EventArgs e)
        {
            circularProgressBar1.Value = 0;   //Start Position
            circularProgressBar1.Minimum = 0;  //Lowest possible value( the bar is empty)
            circularProgressBar1.Maximum = 100; //Highest (the bar is full)
            // 0 -100 , 50 is half full
            
        }
    }
}
