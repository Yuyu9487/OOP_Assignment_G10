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
    public partial class CreateCompanyForm : Form
    {
        private Repository repo = new Repository();
        public CreateCompanyForm()
        {
            InitializeComponent();
            HoverEffect.Apply(this);
        }

        private void btnCreateCompany_Click(object sender, EventArgs e)
        {
            string name = txtCompanyName.Text.Trim();
            string location = txtCompanyLocation.Text.Trim();
            if(string.IsNullOrEmpty(name) || string.IsNullOrEmpty(location))
            {
                MessageBox.Show("Please fill all company details.");
                return;
            }
            Company company = new Company()
            {
                name = name,
                location = location
            };
            repo.CreateCompany(company);
            Close();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtCompanyName.Clear();
            txtCompanyLocation.Clear();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
