using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOP_Assignment_G10
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new HRForm());
            //Application.Run(new SupervisorForm());
            //Application.Run(new SupervisorForm());
            //Application.Run(new HRForm());
            //Application.Run(new StudentForm());
            Application.Run(new HomeForm());
        }
    }
}
