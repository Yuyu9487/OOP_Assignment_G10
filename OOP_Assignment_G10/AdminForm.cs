using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using OOP_Assignment_G10.Models;
using OOP_Assignment_G10.Repositories;

namespace OOP_Assignment_G10
{
    public partial class AdminForm : Form
    {
        private User user;
        private int panelIndex = 0;
        private Panel[] panels;
        public AdminForm(User user)
        {
            InitializeComponent();
            panels = new Panel[]{ admin_panel_User };
            this.user = user;
        }

        // Toggle User Panel with Search Functionality
        private void admin_btnSearchUser_Click(object sender, EventArgs e)
        {
            string userID = admin_txtUserID.Text;
            
            DataTable datatable = new DataTable();

            datatable.Columns.Add("ID");
            datatable.Columns.Add("Name");
            datatable.Columns.Add("Email");
            datatable.Columns.Add("Password");
            datatable.Columns.Add("Contact");
            datatable.Columns.Add("Role");

            Repository repo = new Repository();
            List<User> users = repo.GetUsers();

            foreach (User user in users)
            {
                var row = datatable.NewRow();
                row["ID"] = user.userID;
                row["Name"] = user.name;
                row["Email"] = user.name;
                row["Password"] = user.password;
                row["Contact"] = user.contact;
                row["Role"] = user.role;

                datatable.Rows.Add(row);
            }
            admin_usersList.DataSource = datatable;
        }

        private void admin_btnOpenUserPanel_Click(object sender, EventArgs e)
        {
            admin_panel_User.Visible = !admin_panel_User.Visible;
        }

        private void admin_btnOpenProfile_Click(object sender, EventArgs e)
        {

        }

        private void admin_btn_exit_Click(object sender, EventArgs e)
        {
            this.Close();
            HomeForm homeForm = new HomeForm();
            homeForm.Show();
        }
    }
}
