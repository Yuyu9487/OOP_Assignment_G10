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
        public AdminForm()
        {
            InitializeComponent();
        }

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
    }
}
