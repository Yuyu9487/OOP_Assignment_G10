using OOP_Assignment_G10.Models;
using OOP_Assignment_G10.Repositories;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOP_Assignment_G10.AdminInputForm
{
    public partial class ChangeJobForm : Form
    {
        private Repository repo = new Repository();
        Dictionary<int, Company> _companies = new Dictionary<int, Company>();
        // the selected job ID to be returned
        public int jobIDResult;

        public ChangeJobForm()
        {
            InitializeComponent();
            HoverEffect.Apply(this);
            setUp_cmbCompany();
            setUp_dgvJobs();
        }

        // load companies into cmbCompany
        private void setUp_cmbCompany()
        {
            cmbCompany.Items.Add("All");
            List<Company> companies = repo.GetCompanies();
            foreach(Company company in companies)
            {
                _companies.Add(company.companyID, company);
                cmbCompany.Items.Add(company.name);
            }
        }

        // display jobs in datagridview
        private void setUp_dgvJobs()
        {
            List<Job> jobs;
            string name = txtJobNameFilter.Text.Trim();
            if (string.IsNullOrEmpty(name)) name = "";
            if(cmbCompany.SelectedIndex > 0)
            {
                // use FirstOrDefault to compare Pair.Value.name(company name) and Selected company name, find the company id in dictionary
                jobs = repo.GetJobs(name, _companies.FirstOrDefault(pair => pair.Value.name == cmbCompany.SelectedItem.ToString()).Key);
            }
            else
            {
                jobs = repo.GetJobs(name);
            }

            DataTable datatable = new DataTable();
            datatable.Columns.Add("ID");
            datatable.Columns.Add("Name");
            datatable.Columns.Add("Company");
            datatable.Columns.Add("Status");
            datatable.Columns.Add("Qualification");
            datatable.Columns.Add("Start Salary");
            datatable.Columns.Add("End Salary");

            foreach (Job job in jobs)
            {
                var row = datatable.NewRow();
                row["ID"] = job.jobID;
                row["Name"] = job.name;
                row["Status"] = job.status;
                row["Qualification"] = job.qualification;
                row["Start Salary"] = job.startSalary;
                row["End Salary"] = job.endSalary;
                row["Company"] = _companies[job.companyID].name;

                datatable.Rows.Add(row);
            }
            dgvJobs.DataSource = datatable;
        }

        private void cmbCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cmbCompany.SelectedIndex != -1) setUp_dgvJobs();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            setUp_dgvJobs();
        }

        // set DialogResult as cancel and close form
        private void btnCancel_Click(object sender, EventArgs e)
        {
            jobIDResult = 0;
            this.DialogResult = DialogResult.Cancel;
            Close();
        }

        // set jobIDResult as selected job ID and set DialogResult as Ok, close form
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (dgvJobs.SelectedRows.Count < 1) return;
            jobIDResult = Convert.ToInt32(dgvJobs.SelectedRows[0].Cells[0].Value);
            this.DialogResult = DialogResult.OK;
            Close();
        }
    }
}
