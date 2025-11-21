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

        public int supervisorIDResult;
        public ChangeSupervisorForm()
        {
            InitializeComponent();
            HoverEffect.Apply(this);
            setUp_dgvJobs();
        }

        private void setUp_dgvJobs()
        {
            string name = txtNameFilter.Text.Trim();
            if (string.IsNullOrEmpty(name)) name = "";
            List<User> supervisors = repo.GetUsers(name, "Supervisor");

            DataTable datatable = new DataTable();
            datatable.Columns.Add("ID");
            datatable.Columns.Add("Name");
            datatable.Columns.Add("Email");
            datatable.Columns.Add("Contact");

            foreach (User supervisor in supervisors)
            {
                var row = datatable.NewRow();
                row["ID"] = supervisor.userID;
                row["Name"] = supervisor.name;
                row["Email"] = supervisor.email;
                row["Contact"] = supervisor.contact;

                datatable.Rows.Add(row);
            }
            dgvSupervisors.DataSource = datatable;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (dgvSupervisors.SelectedRows.Count < 1) return;
            int userID = Convert.ToInt32(dgvSupervisors.SelectedRows[0].Cells[0].Value);
            Supervisor supervisor = repo.GetSupervisorWithUserID(userID);
            if (supervisor == null)
            {
                MessageBox.Show("Failed to get supervisor data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            supervisorIDResult = supervisor.supervisorID;
            this.DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            supervisorIDResult = 0;
            this.DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            setUp_dgvJobs();
        }
    }
}
