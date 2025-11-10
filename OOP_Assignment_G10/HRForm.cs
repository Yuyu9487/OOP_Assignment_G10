using OOP_Assignment_G10.Models;
using OOP_Assignment_G10.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOP_Assignment_G10
{
    
    public partial class HRForm : Form
    {
        private readonly string connectionString = "Data Source=LAPTOP-CMMI8H6F\\MSSQLSERVER01;Initial Catalog=OOPGroup10;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        public Repository repo = new Repository();
        public HRForm(User user)
        {
            InitializeComponent();
        }
       
        private void HR_btnUpdOff_Click(object sender, EventArgs e)
        {
            //When the panel is active when the button is pressed, it hides.
            //If the panel is inactive, then shows panel.
            if (HR_Panel_UpdOffer.Visible)
            {
                HR_Panel_UpdOffer.Hide();
            }
            else
            {
                HR_Panel_UpdOffer.Show();
            }

            
            HR_OfferInt_PanelMain.Hide();

            // automatically show all job offers when Update Offer button is pressed
            DataTable datatable = new DataTable();

            //creates different columns in the DataGridView table
            datatable.Columns.Add("JobID");
            datatable.Columns.Add("Role");
            datatable.Columns.Add("CompanyID");
            datatable.Columns.Add("Qualification");
            datatable.Columns.Add("Starting Salary");
            datatable.Columns.Add("Max Salary");
            datatable.Columns.Add("Job Task");
            datatable.Columns.Add("Status");

            //using the file "Repository" to enable connection to the SQL Server
            Repository repo = new Repository();

            //using file JobRepository.cs to extract the information from SQL server
            List<Job> jobs = repo.GetJobs();

            
            foreach (Job job in jobs)
            {
                var row = datatable.NewRow();
                row["JobID"] = job.jobID;
                row["Role"] = job.name;
                row["CompanyID"] = job.companyID;
                row["Qualification"] = job.qualification;
                row["Starting Salary"] = job.startSalary;
                row["Max Salary"] = job.endSalary;
                row["Job Task"] = job.jobTask;
                row["Status"] = job.status;

                datatable.Rows.Add(row);

            }
            HR_UpdOffer_dgvJobID.DataSource = datatable;
        }

        private void HR_btnReview_Click(object sender, EventArgs e)
        {

        }

        private void HR_btnAddJob_Click_1(object sender, EventArgs e)
        {
            //UI button functions/behavior
            HR_OfferInt_AddRoleTextBox.Show();
            HR_OfferInt_btnCancelAddJob.Show();
            HR_OfferInt_JobRoleBox.SelectedIndex = -1;
            HR_OfferInt_AddRoleTextBox.Focus();
            HR_OfferInt_btnAddJob.Hide();
        }

        private void HR_btnCancelAddJob_Click_1(object sender, EventArgs e)
        {
            HR_OfferInt_AddRoleTextBox.Hide();
            HR_OfferInt_btnCancelAddJob.Hide();
            HR_OfferInt_JobRoleBox.Focus();
            HR_OfferInt_AddRoleTextBox.Clear();
            HR_OfferInt_btnAddJob.Show();
        }

    

        private void HR_CalendarStart_DateChanged(object sender, DateRangeEventArgs e)
        {
            
        }

        private bool HR_OfferInt_Validation()
        {
            if (!decimal.TryParse(HR_OfferInt_txtStartSalary.Text, out decimal startSalary) || startSalary <= 0)
            {
                MessageBox.Show("Please enter a valid positive number for Starting Salary.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                HR_OfferInt_txtStartSalary.Focus();
                return false;
            }

            // Max Salary validation
            if (!decimal.TryParse(HR_OfferInt_txtMaxSalary.Text, out decimal maxSalary) || maxSalary <= 0)
            {
                MessageBox.Show("Please enter a valid positive number for Max Salary.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                HR_OfferInt_txtMaxSalary.Focus();
                return false;
            }

            if (maxSalary < startSalary)
            {
                MessageBox.Show("Max Salary must be greater than or equal to Starting Salary.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                HR_OfferInt_txtMaxSalary.Focus();
                return false;
            }

            // Qualification validation
            if (string.IsNullOrWhiteSpace(HR_OfferInt_Qualification.Text) || double.TryParse(HR_OfferInt_Qualification.Text, out double x))
            {
                MessageBox.Show("Please enter the required qualification.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                HR_OfferInt_Qualification.Focus();
                return false;
            }

            //Job Task Validation
            if (string.IsNullOrWhiteSpace(HR_OfferInt_rtbJobTask.Text) || double.TryParse(HR_OfferInt_Qualification.Text, out double a))
            {
                MessageBox.Show("Job task cannot be an integer or blank!");
                HR_OfferInt_rtbJobTask.Focus();
                return false;
            }
            return true;
        }

        private string GenerateNextJobID()
        {
            //declare variable
            string nextID = "J001";

            //connection string
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                //getting the latest JobID from the Job table in SQL
                string query = "SELECT TOP 1 JobID FROM Jobs ORDER BY JobID DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    var result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        //converting the extracted the latest JobID to string
                        string lastID = result.ToString(); // e.g. "J008"
                        int numberPart = int.Parse(lastID.Substring(1)); // remove 'J' from the integer "001" from index[1]
                        numberPart++; //numberPart + 1
                        nextID = "J" + numberPart.ToString("D3"); // joining "J" with the new numberPart and store it in nextID
                    }
                }
            }

            return nextID; //return nextID
        }


        private void HR_btnSaveInt_Click(object sender, EventArgs e)
        {
            

            if (!string.IsNullOrWhiteSpace(HR_OfferInt_JobRoleBox.Text))
            {

               if (!HR_OfferInt_Validation())
                {
                    return;
                }

            }
            else if (!string.IsNullOrWhiteSpace(HR_OfferInt_AddRoleTextBox.Text))
            {

                if (!HR_OfferInt_Validation())
                {
                    return;
                }


            }

            try
            {
                // Step 1️⃣: Decide which input to use for the job name
                string jobName = "";

                // If the textbox is visible and not empty, prioritize it
                if (HR_OfferInt_AddRoleTextBox.Visible && !string.IsNullOrWhiteSpace(HR_OfferInt_AddRoleTextBox.Text))
                {
                    jobName = HR_OfferInt_AddRoleTextBox.Text;
                }
                // Else, use ComboBox selection (if any)
                else if (HR_OfferInt_JobRoleBox.SelectedItem != null)
                {
                    jobName = HR_OfferInt_JobRoleBox.SelectedItem.ToString();
                }
                else
                {
                    MessageBox.Show("Please select or enter a job role.", "Missing Job Role", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Step 2️⃣: Create a new Job object
                Job newJob = new Job
                {
                    //jobID = GenerateNextJobID(), // if you have this implemented
                    name = jobName,
                    //companyID = "C001", // you can make this dynamic later
                    qualification = HR_OfferInt_Qualification.Text,
                    startSalary = int.Parse(HR_OfferInt_txtStartSalary.Text),
                    endSalary = int.Parse(HR_OfferInt_txtMaxSalary.Text),
                    jobTask = HR_OfferInt_rtbJobTask.Text,
                    status = "Open"
                };

                // Step 3️⃣: Save to database
                repo.CreateJob(newJob);

                MessageBox.Show("Job created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating job: " + ex.Message);
            }

            //If all validations pass:
            MessageBox.Show("All inputs are valid! Proceeding to save...", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void HR_OfferInt_AddRoleTextBox_TextChanged(object sender, EventArgs e)
        {
                
        }

        private void HR_JobRoleBox_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (HR_OfferInt_JobRoleBox.SelectedIndex != -1)
            {
                HR_OfferInt_AddRoleTextBox.Visible = false;
                HR_OfferInt_AddRoleTextBox.Clear();
                HR_OfferInt_AddRoleTextBox.Enabled = false;
            }
            else
            {
                HR_OfferInt_AddRoleTextBox.Enabled = true;
            }
        }

        private void HR_openMenu_Click_1(object sender, EventArgs e)
        {
            HR_closeMenu.Show();
            HR_mainMenu.Show();
            HR_openMenu.Hide();
        }

        private void HR_closeMenu_Click(object sender, EventArgs e)
        {
            HR_closeMenu.Hide();
            HR_mainMenu.Hide();
            HR_openMenu.Show();
        }

        private void HR_btnOfferInt_Click(object sender, EventArgs e)
        {
            if (HR_OfferInt_PanelMain.Visible)
            {
                HR_OfferInt_PanelMain.Hide();
            }
            else
            {
                HR_OfferInt_PanelMain.Show();
            }


            HR_Panel_UpdOffer.Hide();
        }

        private void HR_UpdOffer_lblTest_Click(object sender, EventArgs e)
        {
            string HR_DGVCoord = Convert.ToString(HR_UpdOffer_dgvJobID.CurrentCellAddress);

            MessageBox.Show("Selected column index: " + HR_DGVCoord);
        }
        private int selectedIndex = -1;
        private void HR_UpdOffer_dgvJobID_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            HR_UpdOffer_dgvJobID.Columns["JobID"].ReadOnly = true;
            HR_UpdOffer_dgvJobID.Columns["CompanyID"].ReadOnly = true;

            if (e.RowIndex >= 0)
            {
                selectedIndex = e.RowIndex;
            }
            if (selectedIndex >= 0)
            {
                DataGridViewRow row = HR_UpdOffer_dgvJobID.Rows[selectedIndex];

                HR_UpdOffer_rtbConfirmUpdate.Text = "Job ID: " + row.Cells["JobID"].Value.ToString() + "\n" +
                                                    "Job Role: " + row.Cells["Role"].Value.ToString() + "\n" +
                                                    "CompanyID: " + row.Cells["CompanyID"].Value.ToString() + "\n" +
                                                    "Qualification:  " + row.Cells["Qualification"].Value.ToString() + "\n" +
                                                    "Starting Salary: " + row.Cells["Starting Salary"].Value.ToString() + "\n" +
                                                    "Max Salary: " + row.Cells["Max Salary"].Value.ToString() + "\n" +
                                                    "Job Task: " + row.Cells["Job Task"].Value.ToString() + "\n" +
                                                    "Status: " + row.Cells["Status"].Value.ToString();

            }


        }

        private void HR_UpdOffer_UpdateChanges_Click(object sender, EventArgs e)
        {
            
        }
    }
}