using OOP_Assignment_G10.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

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
            //if(userID == string.Empty)
            
            DataTable datatable = new DataTable();

            datatable.Columns.Add("ID");
            datatable.Columns.Add("Name");
            datatable.Columns.Add("Password");
            datatable.Columns.Add("Role");

            UserRepository repo = new UserRepository();
            List<User> users = repo.GetUsers();
            txtTest.Text = users.Count.ToString();

            foreach (User user in users)
            {
                var row = datatable.NewRow();
                row["ID"] = user.userID;
                row["Name"] = user.name;
                row["Password"] = user.password;
                row["Role"] = user.role;

                datatable.Rows.Add(row);
            }
            admin_usersList.DataSource = datatable;
        }
    }
}
