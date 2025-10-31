using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOP_Assignment_G10.Repositories
{
    public partial class Repository
    {
        private readonly string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\User\\Source\\Repos\\OOP_Assignment_G10\\OOP_Assignment_G10\\OOPGroup10.mdf;Integrated Security=True";

        private void connectionFail()
        {
            MessageBox.Show("Connection Fail, please check you 'connectionString' varial Ok or not (its in Repositories folder, Repository.cs)");
        }
    }
}
