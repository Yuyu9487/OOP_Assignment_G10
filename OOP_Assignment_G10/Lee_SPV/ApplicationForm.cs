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

namespace OOP_Assignment_G10.Lee_SPV
{
    public partial class ApplicationFormUI : Form
    {
        private Repository repo = new Repository();
        DataTable datatable; // real field , must be outside I guess so everyone can use it
        private User _currentUser;
        public ApplicationFormUI(User user)
        {
            InitializeComponent();
            _currentUser = user;

        }

        
        private void btn_Click(object sender, EventArgs e)
        {
            List<ApplicationForm> applications = new List<ApplicationForm>();

            datatable = new DataTable();     // to give all columns name 

            datatable.Columns.Add("Status");
            datatable.Columns.Add("Salary");



            //List<ApplicationForm> 
            List<ApplicationForm> info = repo.GetApplications();
         

            foreach (ApplicationForm af in info)
            {
                DataRow row = datatable.NewRow();   // this is to clarify that we are creating a new row for each iteration

                row["Status"] = af.status;
                row["Salary"] = af.salary;
              


                datatable.Rows.Add(row);           // executing new row for each iteration
                                                   // finally ex: datatable.Rows[0]

                Test_dgv.DataSource = datatable;
            }
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            gpt();  
            
          //  DataView dv = datatable.DefaultView;
          //  dv.RowFilter = "FirstName LIKE '" + test_search.Text + "%'";
          //  Test_dgv.DataSource = dv;

        }



        private void gpt()
        {
            if (datatable == null) return;   // no data yet

            DataView dv = datatable.DefaultView;

            // show rows where Status starts with what user typed
            dv.RowFilter = $"Status LIKE '{test_search.Text.Replace("'", "''")}%'";
            //dv.RowFilter = $"Status LIKE '%{test_search.Text.Replace("'", "''")}%'";


            Test_dgv.DataSource = dv;


        }

        private void SPV_eva_btn_Click(object sender, EventArgs e)
        {
            SupervisorForm main = new SupervisorForm(_currentUser);
            main.Show();
           

        }
    }
}
