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
    public partial class AddStudentForm : Form
    {
        // the supervisor who the student will be assigned
        private int _supervisorID = 0;
        private Repository repo = new Repository();

        public AddStudentForm(int supervisorID)
        {
            InitializeComponent();
            HoverEffect.Apply(this);
            _supervisorID = supervisorID;
            cmbSupervisorFilter.SelectedIndex = 0;
            setUp_dgvStudents();
        }

        // display students in datagridview
        private void setUp_dgvStudents()
        {
            List<User> students;
            string name = txtNameFilter.Text.Trim();
            if (string.IsNullOrEmpty(name)) name = "";
            if(cmbSupervisorFilter.SelectedIndex == 1) students = repo.GetUsersFormStudentsWithHasSupervisor(true, name);
            else students = repo.GetUsersFormStudentsWithHasSupervisor(false, name);

            DataTable datatable = new DataTable();
            datatable.Columns.Add("ID");
            datatable.Columns.Add("Name");
            datatable.Columns.Add("Email");
            datatable.Columns.Add("Contact");

            foreach (User student in students)
            {
                var row = datatable.NewRow();
                row["ID"] = student.userID;
                row["Name"] = student.name;
                row["Email"] = student.email;
                row["Contact"] = student.contact;

                datatable.Rows.Add(row);
            }
            dgvStudents.DataSource = datatable;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        // confirm adding selected student to the supervisor
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count < 1) return;
            int userID = Convert.ToInt32(dgvStudents.SelectedRows[0].Cells[0].Value);
            Student student = repo.GetStudent(userID);
            student.supervisorID = _supervisorID;
            repo.UpdateStudent(student);
            Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            setUp_dgvStudents();
        }

        private void cmbSupervisorFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            setUp_dgvStudents();
        }
    }
}
