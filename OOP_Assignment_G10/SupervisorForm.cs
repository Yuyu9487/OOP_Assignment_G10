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


namespace OOP_Assignment_G10
{
    public partial class SupervisorForm : Form

    {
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
                dgvStudents.DataSource = dt; 

            }
        }

        private void ANS_Click(object sender, EventArgs e)
        {
            ANS.Text = "Accept";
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

            //cmd = command )
            // private readonly string connectionString = "Data Source=LAPTOP-HLN1BGG5\\MSSQL2022;Initial Catalog=OOPGroup10;Integrated Security=True";
            //using (SqlConnection connection = new SqlConnection(connectionString))
            //string ANS_Final = ANS.Text; // ANS_Final is to let student see their final intern pass/fail
            //if (ANS_Final == "Accept")
            //{
            //    MessageBox.Show("You are require for this job");
            //}
            //else if (ANS_Final == "Reject")
            //{
            //    MessageBox.Show("U are not required, need upskill more,I believe U, Keep it up");
            //}
            //else
            //{
            //    MessageBox.Show("Still Pending");
            //}
            //ANS.ForeColor = Color.Blue;
            //ANS.Font = new Font("Mongolian Baiti", 16, FontStyle.Underline);
            //ANS.Text = "Lets gooooooo";

        }

        private void Check_Assign_Click(object sender, EventArgs e)
        {
            //this is to lete student check whether
            //they have successfully assign to any of the company
            //Select studentID, Name, Company,Qualification From Students where supervisor = @id
                // qualifcaiton = check wehther pending / accepted / rejected
        }

        private void dgvStudents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        //To view HR remarks , HR might give some commetns 

    }
}
