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

namespace OOP_Assignment_G10.AdminInputForm
{
    public partial class ChangeSupervisorForm : Form
    {
        private Repository repo = new Repository();
        Dictionary<int, Supervisor> _supervisors = new Dictionary<int, Supervisor>();

        public int supervisorIDResult;
        public ChangeSupervisorForm()
        {
            InitializeComponent();
        }

        private void setUp_dgvJobs()
        {
            string name = txtNameFilter.Text;
            if (string.IsNullOrEmpty(name)) name = "";
            List<Supervisor> supervisors = repo.GetSupervisors(name);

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
                row["Status"] = job.name;
                row["Qualification"] = job.qualification;
                row["Start Salary"] = job.startSalary;
                row["End Salary"] = job.endSalary;
                row["Company"] = _companies[job.jobID].name;

                datatable.Rows.Add(row);
            }
            dgvJobs.DataSource = datatable;
        }

        private void btnComfirm_Click(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {

        }
    }
}
