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

namespace OOP_Assignment_G10.AdminAdditionForm
{
    public partial class CompanyProfileForm : Form
    {
        private Company _company;
        private Repository repo = new Repository();

        public CompanyProfileForm(Company company)
        {
            InitializeComponent();
            HoverEffect.Apply(this);
            _company = company;
            cmbHROrJobs.SelectedIndex = 0;
            loadCompanyProfile();
        }

        private void loadCompanyProfile()
        {
            _company = repo.GetCompany(_company.companyID);
            txtCompanyID.Text = _company.companyID.ToString();
            txtCompanyName.Text = _company.name;
            txtCompanyLocation.Text = _company.location;
            load_dgvHROrJobs();
        }

        private void load_dgvHROrJobs()
        {
            DataTable datatable = new DataTable();

            if (cmbHROrJobs.SelectedIndex == 1)
            {
                List<Job> jobs = repo.GetJobsWithCompany(_company.companyID);
                datatable.Columns.Add("ID");
                datatable.Columns.Add("Name");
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

                    datatable.Rows.Add(row);
                }
                dgvHROrJobs.DataSource = datatable;
            }
            else
            {
                List<User> HRs = repo.GetUsersFormHRWithCompanyID(_company.companyID);

                datatable.Columns.Add("ID");
                datatable.Columns.Add("Name");
                datatable.Columns.Add("Email");
                datatable.Columns.Add("Contact");

                foreach (User HR in HRs)
                {
                    var row = datatable.NewRow();
                    row["ID"] = HR.userID;
                    row["Name"] = HR.name;
                    row["Email"] = HR.email;
                    row["Contact"] = HR.contact;

                    datatable.Rows.Add(row);
                }
                dgvHROrJobs.DataSource = datatable;
            }
        }

        private void btnCompanyProfileReset_Click(object sender, EventArgs e)
        {
            loadCompanyProfile();
        }

        private void btnCompanyProfileSave_Click(object sender, EventArgs e)
        {
            string name = txtCompanyName.Text.Trim();
            string location = txtCompanyLocation.Text.Trim();
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(location))
            {
                MessageBox.Show("Please fill in all company details.");
                return;
            }

            Company updateCompany = new Company()
            {
                companyID = _company.companyID,
                name = name,
                location = location
            };
            if (repo.UpdateCompany(updateCompany)) MessageBox.Show("Update Company Successfully.");
            else MessageBox.Show("Update Company Failed.");
        }
        private void cmbHROrJobs_SelectedIndexChanged(object sender, EventArgs e)
        {
            load_dgvHROrJobs();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvHROrJobs.SelectedRows == null || dgvHROrJobs.SelectedRows.Count < 1) return;
            if(cmbHROrJobs.SelectedIndex == 0)
            {
                int HRUserID = Convert.ToInt32(dgvHROrJobs.SelectedRows[0].Cells[0].Value);
                HumanResource HR = repo.GetHumanResource(HRUserID);
                if (HR == null) return;
                HRProfileForm hRProfileForm = new HRProfileForm(HR);
                hRProfileForm.Show();
            }
            else
            {
                int jobID = Convert.ToInt32(dgvHROrJobs.SelectedRows[0].Cells[0].Value);
                Job job = repo.GetJob(jobID);
                if (job == null) return;
                JobProfileForm jobProfileForm = new JobProfileForm(job);
                jobProfileForm.Show();
            }
        }
    }
}
