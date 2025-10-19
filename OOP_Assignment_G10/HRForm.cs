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

namespace OOP_Assignment_G10
{
    public partial class HRForm : Form
    {
        public HRForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            HR_closeMenu.Hide();
            HR_mainMenu.Hide();
            HR_openMenu.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void HR_openMainBar_Click(object sender, EventArgs e)
        {
            HR_closeMenu.Show();
            HR_mainMenu.Show();
            HR_openMenu.Hide();

        }

        private void HR_btnCancelAddJob_Click(object sender, EventArgs e)
        {
            HR_OfferInt_btnCancelAddJob.Hide();
            HR_OfferInt_AddRoleTextBox.Hide();
            HR_OfferInt_btnWriteAddJob.Hide();
        }

        private void HR_btnAddJob_Click(object sender, EventArgs e)
        {
            HR_OfferInt_btnCancelAddJob.Show();
            HR_OfferInt_AddRoleTextBox.Show();
            HR_OfferInt_btnWriteAddJob.Show();
        }

        private void HR_btnRevApply_Click(object sender, EventArgs e)
        {
            if (HR_panel_internOffer.Visible)
            {
                HR_panel_internOffer.Hide();
            }
            else
            {
                HR_panel_internOffer.Show();
            }
            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void HR_panel_internOffer_Paint(object sender, PaintEventArgs e)
        {
            panel1.AutoScroll = true;
            panel1.AutoScrollMinSize = new Size(0, 800);
        }

        private void HR_btnUpdOff_Click(object sender, EventArgs e)
        {

        }

        private void HR_btnReview_Click(object sender, EventArgs e)
        {

        }

        private void HR_btnAddJob_Click_1(object sender, EventArgs e)
        {
            HR_OfferInt_AddRoleTextBox.Show();
            HR_OfferInt_btnWriteAddJob.Show();
            HR_OfferInt_btnCancelAddJob.Show();
        }

        private void HR_btnCancelAddJob_Click_1(object sender, EventArgs e)
        {
            HR_OfferInt_AddRoleTextBox.Hide();
            HR_OfferInt_btnWriteAddJob.Hide();
            HR_OfferInt_btnCancelAddJob.Hide();
        }

        private void HRForm_Load(object sender, EventArgs e)
        {

        }

        private void HR_CalendarStart_DateChanged(object sender, DateRangeEventArgs e)
        {
            DateTime startDate = HR_CalendarStart.SelectionStart;
            DateTime endDate = startDate.AddDays(90);
            HR_lblEndDate.Text = "End Date: " + endDate.ToShortDateString();
            
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void HR_btnSaveInt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(HR_JobRoleBox.Text))
            {
                MessageBox.Show("Please enter a job role.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                HR_JobRoleBox.Focus();
                return;
            }
            

            // Starting Salary validation
            if (!decimal.TryParse(HR_OfferInt_txtStartSalary.Text, out decimal startSalary) || startSalary <= 0)
            {
                MessageBox.Show("Please enter a valid positive number for Starting Salary.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                HR_OfferInt_txtStartSalary.Focus();
                return;
            }

            // Max Salary validation
            if (!decimal.TryParse(HR_OfferInt_txtMaxSalary.Text, out decimal maxSalary) || maxSalary <= 0)
            {
                MessageBox.Show("Please enter a valid positive number for Max Salary.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                HR_OfferInt_txtMaxSalary.Focus();
                return;
            }

            if (maxSalary < startSalary)
            {
                MessageBox.Show("Max Salary must be greater than or equal to Starting Salary.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                object txtMaxSalary = null;
                HR_OfferInt_txtMaxSalary.Focus();
                return;
            }

            // Qualification validation
            if (string.IsNullOrWhiteSpace(HR_OffInt_Qualification.Text))
            {
                MessageBox.Show("Please enter the required qualification.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                HR_OffInt_Qualification.Focus();
                return;
            }

            // Start Date validation
            DateTime selectedDate = HR_CalendarStart.SelectionStart;
            if (selectedDate < DateTime.Today)
            {
                MessageBox.Show("Start Date cannot be in the past.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ If all validations pass:
            MessageBox.Show("All inputs are valid! Proceeding to save...", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void HR_OfferInt_AddRoleTextBox_TextChanged(object sender, EventArgs e)
        {
                
        }

        private void HR_JobRoleBox_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (HR_JobRoleBox.SelectedIndex != -1)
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
    }
}