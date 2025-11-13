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
        
        public int JobID { get; set;}
        public readonly string connectionString = "Data Source=DESKTOP-UJ4UFMF\\MSSQLSERVER03;Initial Catalog=OOPGroup10;Integrated Security=True;";
        private readonly string application;
        
        

        public SupervisorForm()
        {

            InitializeComponent();
            List<Student> students = repo.GetStudents();
            foreach (Student stu in students)
            {
                SPV_studentID.Items.Add(stu.studentID);
                
            }



            List<Job> jobs = repo.GetJobs();
            foreach (Job job in jobs)
            {
                SPV_jobID.Items.Add(job.jobID);
            }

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
                SPV_rtb2.Text = "Marks" + repo.GetEvaluations()[0].marks;
            }
            else
            {
                MessageBox.Show("Zero evaluations.");
            }
        }


        private void circularBtn2_Click(object sender, EventArgs e)
        {
            SPV_cpb1.Visible = true;   //make the 'Progress Bar' visible
           for (int i=0; i<=100; i++)
           {

              Thread.Sleep(1);
              SPV_cpb1.Value = i;
              SPV_cpb1.Update();                        
           }
           MessageBox.Show("Load Complete!");
           
           SPV_cpb1.Visible = false;
          


            List<ApplicationForm> applicationForms = repo.GetApplications();
            foreach (ApplicationForm af in applicationForms)
            {
                SPV_rtb1.Text += "Application Status: " + af.status + "\n" +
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
            SPV_cpb1.Value = 0;     //initial loading value is 0% for the 'Progress Bar'
            SPV_cpb1.Minimum = 0;
            SPV_cpb1.Maximum = 100;


        }


        private void linkButton1_Click(object sender, EventArgs e)
        {


            
          
            
            



            



            Repository repo = new Repository();


            
            List<ApplicationForm> applicationForms = repo.GetApplications();  //<ApplicationForm> is an object that we casted our-selves 

            if (SPV_studentID.Text == "" && SPV_jobID.Text == "")
            {
                MessageBox.Show("Please select StudentI and JobID");
                return;   //stop here.Do not continue running lines below!!
            }
            int jobID = int.Parse(SPV_jobID.Text);    //to obtain JobID from the comboBox NUMBER and 'int.parse' it to int
            int stuID = int.Parse(SPV_studentID.Text); 
            bool found = false;                         //bool = type, found = false
            
            
            foreach (ApplicationForm af in applicationForms)
            {
                if (af.jobID == JobID && af.studentID == stuID)
                {
                    SPV_duration.Text = af.duration.ToString();
                    found = true;
                    break;     //stop searching once found
                }
                else
                {
                    

                }           

            }
            Text += "new line\n";

            //string = write on paper,erase it , rewriting again everytime something is added - 'SLOW'
            //StringBiilder = write in a notebook where you can keep adding lines after mayeb 1st line and u will have 2nd,3rd,4th line
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Available JobID & StudentID:");
            sb.AppendLine("----------------------------------");

            foreach (ApplicationForm af in applicationForms)
            {
                sb.AppendLine("JobID: " + af.jobID + "   |   StudentID: " + af.studentID);
            }

            MessageBox.Show(sb.ToString());

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           

            DataTable datatable = new DataTable();
            datatable.Columns.Add("StudentID");
            datatable.Columns.Add("JobID");
            datatable.Columns.Add("Status");
            datatable.Columns.Add("Details");
            datatable.Columns.Add("StartDate");
            datatable.Columns.Add("Duration");
            datatable.Columns.Add("Salary");

            List<ApplicationForm> info = repo.GetApplications();

            foreach (ApplicationForm af in info)
            {
                DataRow row = datatable.NewRow();
                row["StudentID"] = af.studentID;
                row

            }
        }
    }
    
}

     
    
