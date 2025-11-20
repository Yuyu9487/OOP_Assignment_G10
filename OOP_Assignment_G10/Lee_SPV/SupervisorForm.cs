using OOP_Assignment_G10.AdminAdditionForm;
using OOP_Assignment_G10.Lee_SPV;
using OOP_Assignment_G10.Models;
using OOP_Assignment_G10.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOP_Assignment_G10
{

    public partial class SupervisorForm : Form

    {
        
        
        public readonly string connectionString = "Data Source=DESKTOP-UJ4UFMF\\MSSQLSERVER03;Initial Catalog=OOPGroup10;Integrated Security=True;";
        private readonly string application;
        private readonly string Evaluation;
        private User currentuser;                                     //currentuser = object, User = Class/Blueprint
        private Supervisor currentsupervisor;
        private Student _student;
       

                                                                   // private = only use in this class , 
        private Repository repo = new Repository();               // Create a Repository object, save it into repo,so we can call database functions anywhere in this form.
        DataTable datatable;                                     // real field , must be outside I guess so everyone can use it
        public SupervisorForm(User user)
        {
           
            InitializeComponent();
            //
            SPV_cpb1.Value = 0;
            SPV_cpb1.Minimum = 0;
            SPV_cpb1.Maximum = 100;

            SPV2_add.Enabled = false;
            SPV_edit.Enabled = false;    //FOR EVALUATION button
            //

            HoverEffect.Apply(this);
            currentuser = user;
            currentsupervisor = repo.GetSupervisorWithUserID(currentuser.userID);

            List<Student> students = repo.GetStudentsWithSupervisorID(currentsupervisor.supervisorID);
            foreach (Student stu in students)
            {
                SPV_studentID.Items.Add(stu.studentID);
                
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
    

   

      

        private void SupervisorForm_Load(object sender, EventArgs e)
        {
            SPV_cpb1.Value = 0;     //initial loading value is 0% for the 'Progress Bar'
            SPV_cpb1.Minimum = 0;
            SPV_cpb1.Maximum = 100;


        }


        private void linkButton1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SPV_studentID.Text))
            {
                MessageBox.Show("Please select StudentID");
                return;   //stop here.Do not continue running lines below!!
            }

                //to obtain JobID from the comboBox NUMBER and 'int.parse' it to int
            int stuID = int.Parse(SPV_studentID.Text);
            Student student = repo.GetStudentWithStudentID(stuID);
            User user = repo.GetUser(student.userID);
            SPV_Name.Text = user.name;

            ApplicationForm applicationForm = repo.GetAcceptedApplicationWithStudentID(stuID);
            if (applicationForm == null)
            {
                SPV_duration.ResetText();
            }
            else
            {
                SPV_duration.Text = applicationForm.duration.ToString();
                SPV_Salary.Text = applicationForm.salary.ToString();
                SPV_startDate.Text = applicationForm.startDate.ToString("dd/MM/yyyy");
                SPV_status.Text = applicationForm.status;
                SPV_endDate.Text = SPV_startDate.Text + SPV_duration.Text;
            }
            

            //string = write on paper,erase it , rewriting again everytime something is added - 'SLOW'
            //StringBiilder = write in a notebook where you can keep adding lines after mayeb 1st line and u will have 2nd,3rd,4th line
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Available JobID & StudentID:");
            sb.AppendLine("----------------------------------");

            List<ApplicationForm> applicationForms = repo.GetApplications();
            foreach (ApplicationForm af in applicationForms)
            {
                sb.AppendLine("JobID: " + af.jobID + "   |   StudentID: " + af.studentID);
            }

            MessageBox.Show(sb.ToString());

        }

  
     

        private void SPV_Delete_Click(object sender, EventArgs e)
        {
            if (SPV_dgv.SelectedRows !=null && SPV_dgv.SelectedRows.Count > 0)
            {
                int StudentID = Convert.ToInt32(SPV_dgv.SelectedRows[0].Cells[0].Value);
                Student student = repo.GetStudentWithStudentID(StudentID);
                student.supervisorID = 0;
                repo.UpdateStudent(student);

                SPV_panel.Visible = false;
                MessageBox.Show("Delete SupervisorID successfully");

            }
        }

        private void SPV_Close_Click(object sender, EventArgs e)
        {
            SPV_panel1.Hide();
            SPV_panel.Show();
        }

        private void SPV_Edit_Click(object sender, EventArgs e)
        {
            
        }

        private void seeApplication()
        {
            DataTable datatable = new DataTable();     // to give all columns name 
            datatable.Columns.Add("StudentID");
            datatable.Columns.Add("JobID");
            datatable.Columns.Add("Status");
            datatable.Columns.Add("Details");
            datatable.Columns.Add("StartDate");
            datatable.Columns.Add("Duration");
            datatable.Columns.Add("Salary");
            datatable.Columns.Add("UserResponse");

            //List<ApplicationForm> 
            
            List<ApplicationForm> info = repo.GetStudentAcceptedJobList();  //Select * from Applications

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
            }
        }


        private void Student_Info()
        {
            
            DataTable datatable = new DataTable();     // to give all columns name 
            datatable.Columns.Add("StudentID");
            datatable.Columns.Add("Name");
            datatable.Columns.Add("UserID");
            datatable.Columns.Add("JobID");
            datatable.Columns.Add("SupervisorID");
         

            //List<ApplicationForm> 

           

            List<Student>  info = repo.GetStudentsWithSupervisorID(currentsupervisor.supervisorID);  //Get students -> to show studentID

            foreach (Student af in info)              
            {
                DataRow row = datatable.NewRow();   // this is to clarify that we are creating a new row for each iteration

                row["StudentID"] = af.studentID;    //studentID 
                
                //ApplicationForm application = repo.GetAcceptedApplicationWithStudentID(af.studentID);
                User us = repo.GetUser(af.userID);




                row["Name"] = us.name.ToString();
                row["UserID"] = af.userID;
                row["JobID"] = af.jobID;
                row["SupervisorID"] = af.supervisorID;
                

                datatable.Rows.Add(row);           // executing new row for each iteration
                                                   // finally ex: datatable.Rows[0]

                SPV_dgv.DataSource = datatable;
            }
        }
        private void Student_Info_Click_1 (object sender, EventArgs e)
        {
            SPV_panel.Visible = true;
            SPV_panel_evaluation.Visible = false;
            SPV_panel1.Visible = false;
            Student_Info();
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
                SPV_user_response.Text = af.userResponse;
            }
            // rtb1.Text = repo.GetApplications()[0].status;
        }

        private void SPV_cpb1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void SPV_Check_Click(object sender, EventArgs e)
        {



            //get student_ID put inside "obtian"
            if (SPV_studentID.Text == "" || SPV_studentID.Text == null)
            {
                MessageBox.Show("Please select StudentID");
                return;

            }
            int obtain = int.Parse(SPV_studentID.Text);
            Student studentList;
            studentList = repo.GetStudentWithStudentID(int.Parse(SPV_studentID.Text));
            /* 
            Ex: studentList.StudentID = 1
                studentList.UserID = 2       <-- We want to get 'name' from 'User Table' using this UserID
                studentList.JobID = 1
                studentList.SupervisorID = 1
            */

            User studentNameResult = repo.GetUser(obtain); //Expalin(GetUser) -> GetUser is to get 'name' under User Table
            //  Explain(Obtain) -> GetUser query = "SELECT * FROM Users WHERE UserID = @id"; -> @id example inside obtain is 'ex: id = 1' then will correspond to the row that hit this 'where userid = 1'  requirement then obtain name on this particular row                                                                        
            //  Result: If you want to show “1 – Ali”, “2 – Siti”, etc.

            SPV_Name.Text = studentNameResult.name;    // Explanation(.name) -> .name is to get 'name' under 'User Table' , ex: GetUser(studentID =1 )
            SPV_studentID.ValueMember = "StudentID";     // internal value

        }

        
        
        
        

      
        

        private void button3_Click(object sender, EventArgs e)
        {
            this.SPV_panel_side.Hide();
            SPV_btn_show.Show();
            



        }

        private void button4_Click(object sender, EventArgs e)
        {
            SPV_btn_show.Visible = false;
            SPV_panel_side.Show();

        }

        

        private void SPV_dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           // SPV_studentID.Text.Clear();
        }


        private void GetAcceptedApplicationWithStudentID()
        {
            if (SPV_dgv.SelectedRows == null || SPV_dgv.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Please Select a StudentID, : ) ");

                return;

            }
            int stuID = (Convert.ToInt32(SPV_dgv.SelectedRows[0].Cells[0].Value));

            ApplicationForm applicationForm = repo.GetAcceptedApplicationWithStudentID(stuID);
            

            if (applicationForm == null)
            {
                MessageBox.Show("You haven't Accepted the company or you did not get accepted by the company");
                // no application found: clear fields
                SPV_status.Text = "";
                SPV_details.Text = "";
                SPV_startDate.Text = "";
                SPV_duration.Text = "";
                SPV_Salary.Text = "";
                SPV_endDate.Text = "";
                SPV_studentID.Text = "";
                SPV_panel1.Hide();
                SPV_panel.Show();
                return;
            }

            // 6) Fill all left-side textboxes from ApplicationForm
            SPV_panel.Hide();
            SPV_panel1.Show();
            SPV_status.Text = applicationForm.status;
            SPV_details.Text = applicationForm.details;
            SPV_startDate.Text = applicationForm.startDate.ToString("dd/MM/yyyy");
            SPV_duration.Text = applicationForm.duration.ToString();
            SPV_Salary.Text = applicationForm.salary.ToString();

            DateTime endDate = applicationForm.startDate.AddDays(applicationForm.duration);
            // Example: calculate EndDate = StartDate + Duration days
            SPV_endDate.Text = endDate.ToString("dd/MM/yyyy");

            SPV_studentID.Text = applicationForm.studentID.ToString();
        }

      


        private void Internship_Info_Click(object sender, EventArgs e)
        {
            //SPV_panel.Visible = false;
        
            //SPV_panel1.Visible = true; //Internship panel
            SPV_panel.BringToFront();

            GetAcceptedApplicationWithStudentID();
        }


      
     
        private void ClearStudentFields()
        {
            //SPV_studentID.Text = "";

        }




        private void Edit_Click_2(object sender, EventArgs e)  //edit btn
        {
            int studentID = int.Parse(SPV_studentID.Text);   // or SelectedValue if ComboBox
            string studentName = SPV_Name.Text;

            
            

            //New



            // 2. Create SPV2 and pass the values


            // 3. Show the form
            
             

            
        }
        private void Get_Evaluation()
        {
            SPV_panel.Visible = false;                                                            //SPV_form2 f2 = new SPV_form2(currentuser);  //(new -> create an object)
            SPV_panel_evaluation.Visible = true;
            int stu = (Convert.ToInt32(SPV_dgv.SelectedRows[0].Cells[0].Value)); //2)Get student from grid
                                                                                 // SelectedRows[0] mean can only select one row only, always

            List<Evaluation> eva_list = repo.GetEvaluationsWithStudentID(stu);  //3)Get evaluations for this student
            //User user 
            if (SPV_dgv.SelectedRows == null || SPV_dgv.SelectedRows.Count <= 0)  //1)Make sure a row is selected
            {
                MessageBox.Show("Please Select a StudentID, : ) ");
                return;

            }

            if (SPV_dgv.SelectedRows[0].Cells[2].Value == null || SPV_dgv.SelectedRows[0].Cells[2].Value == null)
            {
                MessageBox.Show("This Student does not Exist");
                return;
            }

            if (eva_list.Count == 0)  //4)No Evaluation -> Add = true , Edit = false
            {
                SPV2_add.Enabled = true;
                SPV2_save.Enabled = false;


                Reset();


                SPV2_stuID.Text = stu.ToString();          //studentID

                int userID_1 = Convert.ToInt32(SPV_dgv.SelectedRows[0].Cells[2].Value);
                User user = repo.GetUser(userID_1);
                SPV2_eva_stuname.Text = user.name.ToString();     //StudentName



                MessageBox.Show("This ID has no evaluation, pls proceed to add a new one or EXIT");
                return;

            }
            else //Got evaluation -> Add = false, Edit = True 
            {
                SPV2_add.Enabled = false;
                SPV2_save.Enabled = true;



                Evaluation eva = eva_list[0]; //cause 1 student oonly have 1 evaluation so always loop the first one '[0]' -> first rowof the 'eva_list'

                int userID = Convert.ToInt32(SPV_dgv.SelectedRows[0].Cells[2].Value);
                User us = repo.GetUser(userID);
                MessageBox.Show(us.userID.ToString());





                // 6) Fill all left-side textboxes from ApplicationForm
                SPV2_stuID.Text = eva.studentID.ToString();
                SPV2_eva.Text = eva.evaluationID.ToString();
                SPV2_marks.Text = eva.marks.ToString();
                SPV2_feedback.Text = eva.feedback.ToString();
                SPV2_eva_stuname.Text = us.name.ToString();
            }    
        }
        private void Reset()
        {
            SPV2_stuID.Text = "";
            SPV2_eva.Text = "";
            SPV2_marks.Text = "";
            SPV2_feedback.Text = "";
            SPV2_eva_stuname.Text = "";
        }
        private void Evaluation_Click_1(object sender, EventArgs e)
        {
            Reset();
            Get_Evaluation();
        }
        private void linkButton1_Click_1(object sender, EventArgs e)
        {
           
        }

        private void SPV_cbp_panel_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click_1(object sender, EventArgs e)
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
        }

        private void circularProgressBar1_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            SPV_panel1.Visible = false;
            SPV_panel.Visible = true;
        }

        private void SPV_details_TextChanged(object sender, EventArgs e)
        {

        }

        private void SPV_panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void SPV2_studentname_TextChanged(object sender, EventArgs e)
        {

            int get_stuID = Convert.ToInt32(SPV_dgv.SelectedRows[0].Cells[0].Value);
            SPV2_stuID.Text = get_stuID.ToString();

        }

        private void SPV2_marks_TextChanged(object sender, EventArgs e)
        {

        }

        private void SPV_eva_btn_Click(object sender, EventArgs e)
        {
            SPV_panel_evaluation.Visible = false;
            SPV_panel.Visible = true;

        }

        private void SPV2_evalaution_Save_Click(object sender, EventArgs e)
        {
            // 1. Validate required fields
            if (string.IsNullOrWhiteSpace(SPV2_marks.Text) || string.IsNullOrWhiteSpace(SPV2_feedback.Text))
            {
                MessageBox.Show("Please fill in both the marks and feedback fields.");
                return;
            }
            // 2. Validate numeric input for marks
            if (!int.TryParse(SPV2_marks.Text, out int mark))
            {
                MessageBox.Show("Marks must be a numeric value.");
                return;
            }
            if (mark < 0 || mark > 100)
            {
                MessageBox.Show("Marks must be between 0 and 100.");
                return;
            }

            // 3. Create a new Evaluation object or gather values
            Evaluation updateEval = new Evaluation
            {
                evaluationID = Convert.ToInt32(SPV2_eva.Text.Trim()),
                marks = mark,
                feedback = SPV2_feedback.Text.Trim()
            };

            repo.UpdateEvaluation(updateEval);

            MessageBox.Show("Update successfully!!");
            SPV_panel_evaluation.Hide();


        }

        private void SPV2_exit_Click(object sender, EventArgs e)
        {

        }

        private void SPV_Test_Click(object sender, EventArgs e)
        {
            ApplicationFormUI f3 = new ApplicationFormUI(currentuser);

            
            f3.Show();               // display new form
            this.Hide();
        }
       
        private void evalaution_add_button_Click(object sender, EventArgs e)
        {
            // 1. Validate required fields
            if (string.IsNullOrWhiteSpace(SPV2_marks.Text) || string.IsNullOrWhiteSpace(SPV2_feedback.Text))
            {
                MessageBox.Show("Please fill in both the marks and feedback fields.");
                return;
            }
            // 2. Validate numeric input for marks
            if (!int.TryParse(SPV2_marks.Text, out int mark))
            {
                MessageBox.Show("Marks must be a numeric value.");
                return;
            }
            if ( mark <0 || mark > 100)
            {
                MessageBox.Show("Marks must be between 0 and 100.");
                return;
            }
           
            // 3. Create a new Evaluation object or gather values
            Evaluation newEval = new Evaluation
            {
                studentID = Convert.ToInt32(SPV2_stuID.Text.Trim()),
                supervisorID = currentsupervisor.supervisorID,
                marks = mark,                                            //same as -> newEval.marks = mark; without {}
                feedback = SPV2_feedback.Text.Trim()
            };

            // 4. Save the new evaluation to the database
            repo.CreateEvaluation(newEval);

            // 5. Notify user and update UI
            MessageBox.Show("New evaluation added successfully.");
            SPV2_add.Enabled = false;   // disable Add after adding
            SPV2_save.Enabled = true;   // enable Save for future updates
            SPV2_delete.Visible = false;
            SPV_panel_evaluation.Hide();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void label5_Click_1(object sender, EventArgs e)
        {

        }

        private void SPV_panel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void test_search_TextChanged(object sender, EventArgs e)
        {  
            var dt = SPV_dgv.DataSource as DataTable;                    //DataSource = rows and columns information

            if (dt == null) return;   // safety

            string text = test_search.Text.Replace("'", "''");           // ' -> is to escape by adding another apostrophe if name = O'kwx

            dt.DefaultView.RowFilter = $"Name LIKE '%{text}%' OR " +
                $"Convert(StudentID, 'System.String') LIKE '%{text}%'" ;  // Convert -> StudentID by
            //$"Name LIKE '%{text}%'";

        }

        private void Add_student_Click(object sender, EventArgs e)
        {
            Add_Student add = new Add_Student(currentsupervisor);   // why do we need this -> because when we jump to 'add' form , it need my 'currentupervisor' ID
            add.ShowDialog();
            Student_Info();
        }


        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            int newUserID = 0;

            Student s = new Student();
            s.userID = newUserID;
            repo.CreateStudent(s);
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void SPV2_reset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        private void SPV2_delete_Click(object sender, EventArgs e)
        {
           if (!int.TryParse(SPV2_stuID.Text.Trim(), out int stuID))
            {
                MessageBox.Show("Invalid StudetnID");
            }

            repo.DeleteEvaluationWithStudentID(stuID);

            MessageBox.Show("Deleted successfuly.");
            Reset();
            SPV_panel_evaluation.Hide();
        }
    }
}
    

