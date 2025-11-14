using OOP_Assignment_G10.Models;
using OOP_Assignment_G10.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace OOP_Assignment_G10
{

    public partial class HRForm : Form
    {
        public Repository repo = new Repository();
        private User user;
        private HumanResource humanResource;

        public HRForm(User user)
        {
            InitializeComponent();
            this.user = user;
            humanResource = repo.GetHumanResource(this.user.userID);
            HoverEffect.Apply(this);
            MessageBox.Show($"Welcome, {user.name}!");
            HR_closeMenu.PerformClick();
        }

        public static class SessionData
        {
            public static int UserID { get; set; }
            public static string Role { get; set; }
            public static int CompanyID { get; set; }
        }

        private void Button_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.BackColor = Color.Gainsboro;
        }

        private void Button_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.BackColor = Color.White; // your normal color
        }

        // button to open/close side panel
        private void HR_openMenu_Click_1(object sender, EventArgs e)
        {
            HR_closeMenu.Show();
            HR_mainMenu.Show();
            HR_openMenu.Hide();

            if (!HR_openMenu.Visible)
            {
                HR_OfferInt_PanelMain.Location = new Point(140, 0);
                HR_Panel_UpdOffer.Location = new Point(140, 0);
                HR_RevApp_panel.Location = new Point(140, 0);
                HR_CheckHired_panel.Location = new Point(140, 0);
            }
        }

        //function to close side panel
        private void HR_closeMenu_Click(object sender, EventArgs e)
        {
            HR_closeMenu.Hide();
            HR_mainMenu.Hide();
            HR_openMenu.Show();

            if (!HR_closeMenu.Visible)
            {
                HR_OfferInt_PanelMain.Location = new Point(80, 0);
                HR_Panel_UpdOffer.Location = new Point(80, 0);
                HR_RevApp_panel.Location = new Point(80, 0);
                HR_CheckHired_panel.Location = new Point(80, 0);
            }
        }

        //button to display/close Offer Internship panel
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

            HR_RevApp_panel.Hide();
            HR_Panel_UpdOffer.Hide();
            HR_CheckHired_panel.Hide();
        }

        private void HRForm_MouseEnter(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        // A "+" button located beside The combobox that functions to display a textbox if the desired job isn't included in combobox
        private void HR_btnAddJob_Click_1(object sender, EventArgs e)
        {
            //UI button functions/behavior
            HR_OfferInt_AddRoleTextBox.Show();
            HR_OfferInt_btnCancelAddJob.Show();
            HR_OfferInt_JobRoleBox.SelectedIndex = -1;
            HR_OfferInt_AddRoleTextBox.Focus();
            HR_OfferInt_btnAddJob.Hide();
        }

        // A"-" button stacked on top of the "+" button that is initially hidden and is displayed when the "+" button is pressed to Add job,
        // while "-" button functions to cancel the "Add role" textbox incase users dont want to manually add job titles anymore.
        private void HR_btnCancelAddJob_Click_1(object sender, EventArgs e)
        {
            HR_OfferInt_AddRoleTextBox.Hide();
            HR_OfferInt_btnCancelAddJob.Hide();
            HR_OfferInt_JobRoleBox.Focus();
            HR_OfferInt_AddRoleTextBox.Clear();
            HR_OfferInt_btnAddJob.Show();
        }

        // automatically clears the content in AddRoleTextBox if JobRole(combobox) index doesnt equal to -1 (nothing)
        //else, the AddRoleTextBox will be enabled.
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

        //validation function for Offer Intern inputs
        private bool HR_OfferInt_Validation()
        {
            // start salary validation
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
            // making sure the max salary is always greater or equals to the start salary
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
        // Button to Create and Save the validated inputs in Offer Internship panel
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
                // decide which input to use for the job name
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

                Repository repo = new Repository();
                Job job = new Job
                {
                    name = jobName,
                    companyID = humanResource.companyID,
                    qualification = HR_OfferInt_Qualification.Text,
                    startSalary = Convert.ToInt32(HR_OfferInt_txtStartSalary.Text),
                    endSalary = Convert.ToInt32(HR_OfferInt_txtMaxSalary.Text),
                    jobTask = HR_OfferInt_rtbJobTask.Text,
                    status = "Open"
                };

                repo.CreateJob(job);


                MessageBox.Show("All inputs are valid! Proceeding to save..." + "\nJob created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating job: " + ex.Message);
            }
        }

        //Button to display Update Offer panel and call function LoadJobsIntoDataGridView()
        private void HR_UpdOffer_btnUpd_Click(object sender, EventArgs e)
        {
            if (HR_Panel_UpdOffer.Visible)
            {
                HR_Panel_UpdOffer.Hide();
            }
            else
            {
                HR_Panel_UpdOffer.Show();
                LoadJobsIntoDataGridView();
            }
            HR_OfferInt_PanelMain.Hide();
            HR_RevApp_panel.Hide();
            HR_CheckHired_panel.Hide();
        }

        // function to load SQL data from Microsoft SQL file into DataGridView table via GetJobsWithCompany() in JobsRepository.cs
        private void LoadJobsIntoDataGridView()
        {
            try
            {
                HR_UpdOff_DGVJobOffers.Rows.Clear();
                HR_UpdOff_DGVJobOffers.Columns.Clear();
                HR_UpdOff_DGVJobOffers.Columns.Add("JobID", "JobID");
                HR_UpdOff_DGVJobOffers.Columns.Add("Name", "Job Role");
                HR_UpdOff_DGVJobOffers.Columns.Add("Qualification", "Qualification");
                HR_UpdOff_DGVJobOffers.Columns.Add("StartSalary", "Starting Salary");
                HR_UpdOff_DGVJobOffers.Columns.Add("EndSalary", "Max Salary");
                HR_UpdOff_DGVJobOffers.Columns.Add("JobTask", "Job Task");
                HR_UpdOff_DGVJobOffers.Columns.Add("Status", "Status");

                var jobs = repo.GetJobsWithCompany(humanResource.companyID);

                foreach (var job in jobs)
                {
                    HR_UpdOff_DGVJobOffers.Rows.Add(
                        job.jobID,
                        job.name,
                        job.qualification,
                        job.startSalary,
                        job.endSalary,
                        job.jobTask,
                        job.status
                    );
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load job data: " + ex.Message);
            }
        }

        // when a row is selected in the DataGridView table, the data within the selected row
        // will be display in the Richtextbox for edit purpose
        private void HR_UpdOff_DGVJobOffers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (HR_UpdOff_DGVJobOffers.SelectedRows.Count > 0)
            {
                DataGridViewRow row = HR_UpdOff_DGVJobOffers.SelectedRows[0];

                HR_UpdOffer_rtbConfirmUpdate.Text =
                    "Job Role: " + row.Cells["Name"].Value.ToString() + "\n" +
                    "Qualification: " + row.Cells["Qualification"].Value.ToString() + "\n" +
                    "Starting Salary: " + row.Cells["StartSalary"].Value.ToString() + "\n" +
                    "Max Salary: " + row.Cells["EndSalary"].Value.ToString() + "\n" +
                    "Job Task: " + row.Cells["JobTask"].Value.ToString() + "\n" +
                    "Status: " + row.Cells["Status"].Value.ToString();
            }
        }

        // Save the updated Job into the Microsoft SQL via UpdateJob() and reloads the new SQL table into the DataGridView
        private void HR_UpdOffer_UpdateChanges_Click(object sender, EventArgs e)
        {
            if (HR_UpdOff_DGVJobOffers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a job from the list first.");
                return;
            }

            // Get the selected job ID from the DGV
            DataGridViewRow row = HR_UpdOff_DGVJobOffers.SelectedRows[0];
            int jobID = Convert.ToInt32(row.Cells["JobID"].Value);

            // Read edited text from RichTextBox
            string[] lines = HR_UpdOffer_rtbConfirmUpdate.Text.Split('\n');

            // Prepare a new Job object
            Job job = new Job();
            job.jobID = jobID;  // forms a connection to GetUpdate() and inserts the validated data after the below functions

            try
            {
                foreach (string line in lines)
                {
                    if (line.StartsWith("Job Role:"))
                        job.name = line.Replace("Job Role:", "").Trim();

                    else if (line.StartsWith("Qualification:"))
                        job.qualification = line.Replace("Qualification:", "").Trim();

                    else if (line.StartsWith("Starting Salary:"))
                        job.startSalary = int.Parse(line.Replace("Starting Salary:", "").Trim());

                    else if (line.StartsWith("Max Salary:"))
                        job.endSalary = int.Parse(line.Replace("Max Salary:", "").Trim());

                    else if (line.StartsWith("Job Task:"))
                        job.jobTask = line.Replace("Job Task:", "").Trim();

                    else if (line.StartsWith("Status:"))
                        job.status = line.Replace("Status:", "").Trim();
                }

                // --- VALIDATION SECTION ---
                // validate Job Role
                if (string.IsNullOrWhiteSpace(job.name) || job.name.Length < 2)
                    throw new Exception("Job Role cannot be empty or too short.");

                if (!Regex.IsMatch(job.name, @"^[a-zA-Z\s]+$"))
                    throw new Exception("Job Role must contain only letters and spaces.");

                // validate Qualification
                if (string.IsNullOrWhiteSpace(job.qualification))
                    throw new Exception("Qualification cannot be empty.");

                if (job.qualification.Length < 2 || job.qualification.Length > 100)
                    throw new Exception("Qualification must be between 2–100 characters.");

                // start and end salary validation
                if (!decimal.TryParse(job.startSalary.ToString(), out _))
                    throw new Exception("Starting Salary must be a numeric value.");


                if (!decimal.TryParse(job.endSalary.ToString(), out _))
                    throw new Exception("Maximum Salary must be a numeric value.");

                if (job.endSalary < job.startSalary)
                    throw new Exception("Maximum salary cannot be lower than starting salary.");

                // validate Job Task
                if (string.IsNullOrWhiteSpace(job.jobTask))
                    throw new Exception("Job Task cannot be empty.");

                if (job.jobTask.Length < 5)
                    throw new Exception("Job Task must be at least 5 characters long.");

                // validate Status
                string[] allowedStatus = { "Open", "Close" };
                if (!allowedStatus.Contains(job.status, StringComparer.OrdinalIgnoreCase))
                    throw new Exception("Status must be one of: Open or Closed only.");

                // if all the inputs have been validated and passed
                repo.UpdateJob(job);
                MessageBox.Show("Job updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadJobsIntoDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating job: " + ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HR_btnReview_Click(object sender, EventArgs e)
        {
            if (HR_RevApp_panel.Visible)
            {
                HR_RevApp_panel.Hide();
            }
            else
            {
                HR_RevApp_cbJobRole.Items.Clear();
                var roles = repo.GetJobRolesForCombo(humanResource.companyID);
                HR_RevApp_cbJobRole.Items.AddRange(roles.ToArray());
                HR_RevApp_panel.Show();
                LoadApplicationsIntoDGV(null);
            }
            HR_OfferInt_PanelMain.Hide();
            HR_Panel_UpdOffer.Hide();
            HR_CheckHired_panel.Hide();
        }

        private void LoadApplicationsIntoDGV(string roleFilter)
        {
            var dt = repo.GetApplicationsWithJobRole(humanResource.companyID);

            if (!string.IsNullOrEmpty(roleFilter))
            {
                DataView dv = dt.DefaultView;
                dv.RowFilter = $"JobRole = '{roleFilter.Replace("'", "''")}'";
                HR_RevApp_DGVApplication.DataSource = dv.ToTable();
            }
            else
            {
                HR_RevApp_DGVApplication.DataSource = dt;
            }
        }

        private void HRForm_Load(object sender, EventArgs e)
        {

        }

        private void HR_RevApp_btnFilter_Click(object sender, EventArgs e)
        {
            string selectedRole = HR_RevApp_cbJobRole.SelectedItem?.ToString();
            LoadApplicationsIntoDGV(selectedRole);
        }

        private void HR_RevApp_cbJobRole_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void HR_RevApp_btnClearFilter_Click(object sender, EventArgs e)
        {
            // Clear combo selection
            HR_RevApp_cbJobRole.SelectedIndex = -1;
            // Reload all applications (no filter)
            LoadApplicationsIntoDGV(null);
        }

        private void HR_RevApp_btnViewDeets_Click(object sender, EventArgs e)
        {
            if (HR_RevApp_DGVApplication.SelectedRows.Count > 0)
            {
                DataGridViewRow row = HR_RevApp_DGVApplication.SelectedRows[0];

                HR_RevApp_lblStuName.Text = "Student Name: " + row.Cells["StudentName"].Value.ToString();
                HR_RevApp_lblJob.Text = "Job Role: " + row.Cells["JobRole"].Value.ToString();
                HR_RevApp_lblStatus.Text = "Status: " + row.Cells["Status"].Value.ToString();
                HR_RevApp_rtbDetails.Text = row.Cells["Details"].Value.ToString();
            }
            else
            {
                MessageBox.Show("Please select a row first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void HR_RevApp_btnAccept_Click(object sender, EventArgs e)
        {
            // Make sure a row is selected
            if (HR_RevApp_DGVApplication.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an applicant first.", "No Selection",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // get selected applicationID
            DataGridViewRow selectedRow = HR_RevApp_DGVApplication.SelectedRows[0];
            int applicationID = Convert.ToInt32(selectedRow.Cells["ApplicationID"].Value);


            // ask HR to assign (input) a salary for student via inputbox
            string input = Microsoft.VisualBasic.Interaction.InputBox("Enter the salary for this applicant:","Confirm Acceptance","0");

            // checks if salary input from user equals to NULL or whitespace
            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Invalid input!. No salary entered.", "Cancelled",MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // validates if input equals to a Digit
            if (!int.TryParse(input, out int salary) || salary <= 0)
            {
                MessageBox.Show("Please enter a valid numeric salary greater than 0.","Invalid Salary", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // accept applicant confirmation
            DialogResult confirm = MessageBox.Show("Are you sure you want to accept this applicant?", "Confirm Acceptance",
                                                   MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                bool success = repo.HRAcceptApplication(salary, applicationID);

                if (success)
                {
                    MessageBox.Show("Applicant accepted successfully!", "Success",MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadApplicationsIntoDGV(null);
                }
                else
                {
                    MessageBox.Show("No rows were updated. Please check your data.","Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating database:\n" + ex.Message,"Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HR_RevApp_btnReject_Click(object sender, EventArgs e)
        {
            // make sure a row is selected
            if (HR_RevApp_DGVApplication.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an applicant first.", "No Selection",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // get selected applicationID
            DataGridViewRow selectedRow = HR_RevApp_DGVApplication.SelectedRows[0];
            int applicationID = Convert.ToInt32(selectedRow.Cells["ApplicationID"].Value);

            // applicant rejection confirmation
            DialogResult confirm = MessageBox.Show("Are you sure you want to reject this applicant?","Confirm Rejection",
                                                    MessageBoxButtons.YesNo,MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                bool success = repo.HRRejectApplication(applicationID);

                if (success)
                {
                    MessageBox.Show("Applicant rejected successfully!", "Success",MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadApplicationsIntoDGV(null); // refresh grid
                }
                else
                {
                    MessageBox.Show("No rows were updated. Please check your data.","Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating database:\n" + ex.Message,
                                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HR_panel_buttons_Paint(object sender, PaintEventArgs e)
        {

        }

        private void HR_CheckHired_btnHired_Click(object sender, EventArgs e)
        {
            if (HR_CheckHired_panel.Visible)
            {
                HR_CheckHired_panel.Hide();
            }
            else
            {
                HR_CheckHired_panel.Show();
            }
            HR_OfferInt_PanelMain.Hide();
            HR_Panel_UpdOffer.Hide();
            HR_RevApp_panel.Hide();


            Company company = repo.GetCompany(humanResource.companyID);
            if (company != null)
            {
                HR_CheckHired_lblCompanyName.Text = $"This table shows list of hired students for {company.name}";
            }
            else
            {
                HR_CheckHired_lblCompanyName.Text = "Unable to retrieve company information.";
            }


            DataTable dt = repo.GetHiredStudentsByCompany(humanResource.companyID);
            HR_CheckHired_DGVHiredStudents.DataSource = dt;
        }

        private void HR_CheckHired_btnViewAllDetails_Click(object sender, EventArgs e)
        {
            if (HR_CheckHired_DGVHiredStudents.SelectedRows.Count > 0)
            {
                DataGridViewRow row = HR_CheckHired_DGVHiredStudents.SelectedRows[0];

                MessageBox.Show("Student Name: " + row.Cells["StudentName"].Value.ToString() + "\n" +
                                "Job Role: " + row.Cells["JobRole"].Value.ToString() + "\n" +
                                "Salary: RM" + row.Cells["Salary"].Value.ToString() + "\n" +
                                "Email: " + row.Cells["Email"].Value.ToString() + "\n" +
                                "Contact: " + row.Cells["Contact"].Value.ToString()
                                );
            }
            else
            {
                MessageBox.Show("Please select a row first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void HR_btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to logout?","Logout Confirmation",MessageBoxButtons.YesNo,MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // go back to HomeForm()
                HomeForm loginForm = new HomeForm();
                loginForm.Show();

                // close the current form
                this.Close();
                
            }

        }
    }
}