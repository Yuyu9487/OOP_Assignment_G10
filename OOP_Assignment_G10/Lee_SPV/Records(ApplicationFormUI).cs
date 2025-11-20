using OOP_Assignment_G10.Models;
using OOP_Assignment_G10.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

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
            status();
            _currentUser = user;

        }

        
        private void btn_Click(object sender, EventArgs e)
        {
         
        }
      
    
        private void status()
        {
            List<Logbook> logbooks = new List<Logbook>(); 

            datatable = new DataTable();     // to give all columns name 
            datatable.Columns.Add("LogID");
            datatable.Columns.Add("StudentID");
            datatable.Columns.Add("Week");
            datatable.Columns.Add("Day");
            datatable.Columns.Add("Activity");


            List<Logbook> info = repo.GetLogs();

            foreach (Logbook af in info)
            {
                DataRow row = datatable.NewRow();   // this is to clarify that we are creating a new row for each iteration

                row["LogID"] = af.logID;
                row["StudentID"] = af.studentID;
                row["Week"] = af.studentID;
                row["Day"] = af.day;
                row["Activity"] = af.activity;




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


            string text = text_search.Text.Replace("'", "''");

            // show rows where Status starts with what user typed
            //dv.RowFilter = $"LogID LIKE '{text_search.Text.Replace("'", "''")}%'";
            dv.RowFilter = $"LogID LIKE '%{text}%' OR " +
                           $"StudentID LIKE '%{text}%' OR " +
                           $"Week LIKE '%{text}%' OR " +
                           $"Day LIKE '%{text}%' OR " +
                           $"Activity LIKE '%{text}%'";



            Test_dgv.DataSource = dv;


        }

        private void SPV_eva_btn_Click(object sender, EventArgs e)
        {
            SupervisorForm main = new SupervisorForm(_currentUser);
            main.Show();
           

        }

        private void Test_dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
