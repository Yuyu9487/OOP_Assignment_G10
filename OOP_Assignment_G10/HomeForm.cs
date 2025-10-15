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
    public partial class HomeForm : Form
    {
        public HomeForm()
        {
            InitializeComponent();
        }

        // open rigister panel
        private void btnToRegister_Click(object sender, EventArgs e)
        {
            home_panelRegister.Visible = true;
            home_panelLogin.Visible = false;
        }

        // open login panel
        private void btnToLogin_Click(object sender, EventArgs e)
        {
            home_panelLogin.Visible = true;
            home_panelRegister.Visible = false;
        }

        private void home_btnRegister_Click(object sender, EventArgs e)
        {
            string name = home_txtName_l.Text;
            string password = home_txtPassword_l.Text;
        }

        private void home_btnLogin_Click(object sender, EventArgs e)
        {

        }

        private User getUser(string name, string password)
        {
            var repo = new UserRepository();
            List<User> users = repo.GetUsers();
            foreach(User user in users)
            {
                if(user.name == name)
                {
                    if (user.password == password)
                        return user;
                    return null;
                }
            }
            return null;
        }
    }
}
