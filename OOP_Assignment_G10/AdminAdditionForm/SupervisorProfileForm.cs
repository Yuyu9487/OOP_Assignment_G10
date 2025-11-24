using Microsoft.VisualBasic;
using OOP_Assignment_G10.AdminAdditionForm;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace OOP_Assignment_G10.AdminInputForm
{
    public partial class SupervisorProfileForm : Form
    {
        User _user;
        Supervisor _supervisor;
        private Repository repo = new Repository();

        public SupervisorProfileForm(Supervisor supervisor)
        {
            InitializeComponent();
            HoverEffect.Apply(this);
            _supervisor = supervisor;
            _user = repo.GetUser(supervisor.userID);
            cmbStuOrEva.SelectedIndex = 0;
            loadSupervisorProfile();
        }

        private void clearSupervisorProfile()
        {
            txtStudentUserID.ResetText();
            txtSupervisorContact.ResetText();
            txtSupervisorEmail.ResetText();
            txtSupervisorName.ResetText();
        }

        private void loadSupervisorProfile()
        {
            _user = repo.GetUser(_user.userID);
            txtStudentUserID.Text = _user.userID.ToString();
            txtSupervisorContact.Text = _user.contact;
            txtSupervisorEmail.Text = _user.email;
            txtSupervisorName.Text = _user.name;
            load_dgvStuOrEva();
        }

        private void load_dgvStuOrEva()
        {
            DataTable datatable = new DataTable();

            if (cmbStuOrEva.SelectedIndex == 0)
            {
                List<Student> students = repo.GetStudentsWithSupervisorID(_supervisor.supervisorID);

                datatable.Columns.Add("ID");
                datatable.Columns.Add("Name");
                datatable.Columns.Add("Email");
                datatable.Columns.Add("Contact");
                foreach (Student student in students)
                {
                    User user = repo.GetUser(student.userID);

                    DataRow row = datatable.NewRow();
                    row["ID"] = user.userID;
                    row["Name"] = user.name;
                    row["Email"] = user.email;
                    row["Contact"] = user.contact;

                    datatable.Rows.Add(row);
                }
                dgvStuOrEva.DataSource = datatable;
            }
            else
            {
                List<Evaluation> evaluations = repo.GetEvaluationsWithSupervisorID(_supervisor.supervisorID);

                datatable.Columns.Add("ID");
                datatable.Columns.Add("Marks");
                datatable.Columns.Add("Feedback");
                datatable.Columns.Add("Student Name");
                datatable.Columns.Add("Student ID");
                foreach (Evaluation evaluation in evaluations)
                {
                    Student student = repo.GetStudentWithStudentID(evaluation.studentID);
                    User user = repo.GetUser(student.userID);

                    DataRow row = datatable.NewRow();
                    row["ID"] = evaluation.evaluationID;
                    row["Marks"] = evaluation.marks;
                    row["Feedback"] = evaluation.feedback;
                    row["Student Name"] = user.name;
                    row["Student ID"] = evaluation.studentID;

                    datatable.Rows.Add(row);
                }
                dgvStuOrEva.DataSource = datatable;
            }
        }

        private void btnSupervisorProfileSave_Click(object sender, EventArgs e)
        {
            string name = txtSupervisorName.Text.Trim();
            string email = txtSupervisorEmail.Text.Trim();
            string contact = txtSupervisorContact.Text.Trim();
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please fill in all supervisor details.");
                return;
            }
            else if (!repo.checkEmail(email, _supervisor.userID)) return;

            User updateUser = new User()
            {
                userID = _user.userID,
                name = name,
                email = email,
                contact = contact
            };

            string updateInfo = "";
            if (repo.UpdateUser(updateUser)) updateInfo += "User Update Sussesfully.";
            else updateInfo += "User Update Fail.";
            MessageBox.Show(updateInfo, "Update Infomation", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void cmbStuOrEva_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbStuOrEva.SelectedIndex == 0)
            {
                btnAddStudent.Show();
                btnRemove.Text = "Remove Student";
            }
            else if (cmbStuOrEva.SelectedIndex == 1)
            {
                btnAddStudent.Hide();
                btnRemove.Text = "Remove Evaluation";
            }
            load_dgvStuOrEva();
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            if (cmbStuOrEva.SelectedIndex == 0)
            {
                AddStudentForm addStudentForm = new AddStudentForm(_supervisor.supervisorID);
                addStudentForm.ShowDialog();
                load_dgvStuOrEva();
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvStuOrEva.SelectedRows.Count < 1) return;
            if (cmbStuOrEva.SelectedIndex == 0)
            {
                int studentUserID = Convert.ToInt32(dgvStuOrEva.SelectedRows[0].Cells[0].Value);
                Student student = repo.GetStudent(studentUserID);
                student.supervisorID = 0;
                repo.UpdateStudent(student);
            }
            else if (cmbStuOrEva.SelectedIndex == 1)
            {
                int evaluationID = Convert.ToInt32(dgvStuOrEva.SelectedRows[0].Cells[0].Value);
                repo.DeleteEvaluation(evaluationID);
            }
            load_dgvStuOrEva();
        }

        private void btnSupervisorClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSupervisorProfileReset_Click(object sender, EventArgs e)
        {
            loadSupervisorProfile();
        }

        private void btnSupervisor_ChangePassword_Click(object sender, EventArgs e)
        {
            string password = Interaction.InputBox("Enter new password.", "Change Supervisor '" + txtSupervisorName.Text.Trim() + "' Password", null);
            if (string.IsNullOrEmpty(password)) return;
            repo.UpdateUserPassword(_user.userID, password);
        }
    }
}
