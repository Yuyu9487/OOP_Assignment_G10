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
using System.Xml.Linq;

namespace OOP_Assignment_G10.Lee_SPV
{
    public partial class Add_Student : Form
    {
        Repository repo = new Repository(); // so now every of private void can use this -> repo
        private Supervisor _currentSupervisor;         // field to store the real user, if not misitaken this '_currentUser was passed in from 'SupervisorForm'




        public Add_Student(Supervisor supervisor)
        {
            InitializeComponent();
            List<User> students = repo.GetUsersFormStudentsWithHasSupervisor(false);

            LoadUserWithSpvID();
           
           
            _currentSupervisor = supervisor;     //save the user passed in
        }

        private void LoadUserWithSpvID()
        {
            DataTable dv = new DataTable();

            dv.Columns.Add("UserID");
            dv.Columns.Add("Name");
            dv.Columns.Add("SupervisorID");

            List<User> students = repo.GetUsersFormStudentsWithHasSupervisor(false);


            foreach (User af in students)
            {
                DataRow row = dv.NewRow();   // this is to clarify that we are creating a new row for each iteration

                row["UserID"] = af.userID;
                row["Name"] = af.name;

                dv.Rows.Add(row);
            }


            SPV_dgv.DataSource = dv;
        }
        private void Add_Student_Load(object sender, EventArgs e)
        {

        }

        private void add_result()
        {
           

        }
        private void Add_Click(object sender, EventArgs e)
        {
            int userID = Convert.ToInt32(SPV_dgv.SelectedRows[0].Cells[0].Value);
            Student student = repo.GetStudent(userID);
            student.supervisorID = _currentSupervisor.supervisorID;
            repo.UpdateStudent(student);

            // 3. Create STUDENT record using that UserID


            this.Close();
            MessageBox.Show("SupervisorID added successfully!");
            

            
        }

        private void SPV_add_student_userID_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SPV_dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}



/*
            // 2. Create USER record first
            User u = new User();
            u.name = txtName.Text.Trim();
            u.email = txtEmail.Text.Trim();
            u.password = "abc123";      // or take from another textbox
            u.contact = null;           // or from textbox if you have one
            u.role = "Student";

            int newUserId = repo.CreateUser(u);

            if (newUserId == 0)
            {
                MessageBox.Show("Failed to create user.");
                return;
            }
*/
