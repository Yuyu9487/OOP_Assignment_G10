using OOP_Assignment_G10.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography;

namespace OOP_Assignment_G10.Repositories
{
    public partial class Repository
    {
        //database connection string
        private const string connectionString = "Data Source=LAPTOP-HLN1BGG5\\MSSQL2022;Initial Catalog=OOPGroup10;Integrated Security=True;";

        //show connection fail message
        private void connectionFail()
        {
            MessageBox.Show("Connection Fail, please check your 'connectionString' varial Ok or not (its in Repositories folder, Repository.cs)");
        }

        //check if email is valid and not exist in database
        public bool checkEmail(string email, int userID = 0)
        {
            //basic email validation
            if (!email.Trim().Contains("@") || !email.Trim().Contains("."))
            {
                MessageBox.Show("Please enter a valid email.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            //check exist email in database except email of the user
            else if (CheckRepeatingEmail(email.Trim(), userID) != null)
            {
                MessageBox.Show("Email already exists. Please use a different email.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        //hash password using SHA256
        private string passwordHashing(string password)
        {
            SHA256 hash = SHA256.Create();
            byte[] passwordBytes = Encoding.Default.GetBytes(password);
            byte[] hashedPassword = hash.ComputeHash(passwordBytes);
            return Convert.ToBase64String(hashedPassword);
        }
    }
}
