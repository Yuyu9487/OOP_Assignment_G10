
using Microsoft.VisualBasic;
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

namespace OOP_Assignment_G10.Lee_SPV
{
    public partial class SPV_Profile : Form
    {
        Repository repo = new Repository();
        private User _currentUser;
        public SPV_Profile(User currentuser)
        {
            InitializeComponent();
            _currentUser = currentuser;
            LoadProfile();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoadProfile()
        {
            User userid = repo.GetUser(_currentUser.userID);

            if (userid == null)
            {
                MessageBox.Show("This supervisor has no user Info");
                return;
            }

          
            Supervisor SPV_id2 = repo.GetSupervisorWithUserID(userid.userID);



            SPV_gmail.Text = userid.email;
            SPV_name.Text = userid.name;
            SPV_role.Text = userid.role;
            SPV_id.Text = SPV_id2.supervisorID.ToString();
        }


      
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void ChangePassword_Click(object sender, EventArgs e)
        {
            string password = Interaction.InputBox("Enter new password.", "Change Your Password", null).Trim();
            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Password cannot be empty.");
                return;
            }
            else
            {
                repo.UpdateUserPassword(_currentUser.userID, password);
                MessageBox.Show("Password Updated Successfully.");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
