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
    public partial class ChangeCompanyForm : Form
    {
        private Repository repo = new Repository();

        public int companyIDResult;

        public ChangeCompanyForm()
        {
            InitializeComponent();
            HoverEffect.Apply(this);
            load_cmbLocation();
            cmbLocation.SelectedIndex = 0;
            load_dgvCompanies();
        }

        private void load_cmbLocation()
        {
            cmbLocation.Items.Add("All");
            List<Company> companies = repo.GetCompanies();
            foreach (Company company in companies)
            {
                if(!cmbLocation.Items.Contains(company.location))
                cmbLocation.Items.Add(company.location);
            }
        }

        private void load_dgvCompanies()
        {
            List<Company> companies;
            string companyNameFilter = txtNameFilter.Text.Trim();
            if (string.IsNullOrEmpty(companyNameFilter)) companyNameFilter = "";

            DataTable datatable = new DataTable();

            datatable.Columns.Add("ID");
            datatable.Columns.Add("Name");
            datatable.Columns.Add("Location");

            if(cmbLocation.SelectedIndex == 0) companies = repo.GetCompanies(companyNameFilter);
            else companies = repo.GetCompanies(companyNameFilter, cmbLocation.Text);

            foreach (Company company in companies)
            {
                var row = datatable.NewRow();
                row["ID"] = company.companyID;
                row["Name"] = company.name;
                row["Location"] = company.location;

                datatable.Rows.Add(row);
            }
            dgvCompanies.DataSource = datatable;
        }

        private void cmbLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            load_dgvCompanies();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            load_dgvCompanies();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnComfirm_Click(object sender, EventArgs e)
        {
            if (dgvCompanies.SelectedRows.Count < 1) return;
            companyIDResult = Convert.ToInt32(dgvCompanies.SelectedRows[0].Cells[0].Value);
            this.DialogResult = DialogResult.OK;
            Close();
        }
    }
}
