using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOP_Assignment_G10.Repositories
{
    public partial class Repository 
    {
        private readonly string connectionString = "Data Source=AYATSUKI\\MSSQLSERVER01;Initial Catalog=OOPGroup10;Integrated Security=True;"; //paste data source here
        
        private void connectionFail()
        {
            MessageBox.Show("Connection Fail, please check your 'connectionString' varial Ok or not (its in Repositories folder, Repository.cs)");
        }
    }
}
