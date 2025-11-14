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
        private User currentuser;
        private Supervisor currentsupervisor;


        public SupervisorForm(User user)
        {
           
            InitializeComponent();
            currentuser = user;
            supervisorID = repo.GetSupervisor(currentuser.userID);
            List<Student> students = repo.GetStudentsWithSupervisorID(currentuser);
            foreach (Student stu in students)
            {
                SPV_studentID.Items.Add(stu.studentID);
                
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

             

        }
    

   

        private void circularBtn1_Click(object sender, EventArgs e)
        {
            

        }


        private void circularBtn2_Click(object sender, EventArgs e)
        {
         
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

            if (string.IsNullOrWhiteSpace(SPV_studentID.Text) || string.IsNullOrWhiteSpace(SPV_jobID.Text))
            {
                MessageBox.Show("Please select StudentI and JobID");
                return;   //stop here.Do not continue running lines below!!
            }
            int JobID = int.Parse(SPV_jobID.Text);    //to obtain JobID from the comboBox NUMBER and 'int.parse' it to int
            int stuID = int.Parse(SPV_studentID.Text); 
            bool found = false;                         //bool = type, found = false
            
            
            foreach (ApplicationForm af in applicationForms)
            {
                if (af.jobID == JobID && af.studentID == stuID)    //if both matches = found  -> true 
                {
                    SPV_duration.Text = af.duration.ToString();
                    SPV_Salary.Text = af.salary.ToString();
                    SPV_startDate.Text = af.startDate.ToString("dd/MM/yyyy");
                    SPV_status.Text = af.status;
                    
                    found = true;     //

                    SPV_endDate.Text = SPV_startDate.Text + SPV_duration.Text;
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
           

             

            
        }

        private void linkButton2_Click(object sender, EventArgs e)
        {
            DataTable datatable = new DataTable();
            datatable.Columns.Add("StudentID");
            datatable.Columns.Add("JobID");
            datatable.Columns.Add("Status");
            datatable.Columns.Add("Details");
            datatable.Columns.Add("StartDate");
            datatable.Columns.Add("Duration");
            datatable.Columns.Add("Salary");
            datatable.Columns.Add("UserResponse");

            List<ApplicationForm> info = repo.GetApplications();

            foreach (ApplicationForm af in info)
            {
                DataRow row = datatable.NewRow();   // this is to clarify that we are creating a new row for each iteration

                row["StudentID"] = af.studentID;
                row["JobID"] = af.jobID;
                row["Status"] = af.status;
                row["Details"] = af.details;
                row["StartDate"] = af.duration;
                row["Salary"] = af.salary;
                row["UserResponse"] = af.userResponse;

                datatable.Rows.Add(row);           // executing new row for each iteration
                                                   // finally ex: datatable.Rows[0]

                SPV_dgv.DataSource = datatable;
                //SPV_panel.Visible = false;
                SPV_panel1.Visible = true;
                
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (SPV_dgv.SelectedRows !=null && SPV_dgv.SelectedRows.Count > 0)
            {
                int U = Convert.ToInt32(SPV_dgv.SelectedRows[0].Cells[0].Value);
               //Cells[0] means 1st column of the datagridview so here meaning 
            }




        }

        private void SPV_Close_Click(object sender, EventArgs e)
        {
            this.Close();
            SPV_panel.Show();
        }

        private void SPV_Edit_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            SPV_panel.Visible = true;
            SPV_panel1.Visible = true;
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void linkButton3_Click(object sender, EventArgs e)
        {
            SPV_cpb1.Visible = true;   //make the 'Progress Bar' visible
            for (int i = 0; i <= 100; i++)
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
                SPV_rtb1.Text = af.userResponse;
            }
            // rtb1.Text = repo.GetApplications()[0].status;
        }

        private void SPV_cpb1_Click(object sender, EventArgs e)
        {

        }
    }
    
}
