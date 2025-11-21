using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_G10.Models
{
    public class User
    {
        public int userID;
        public string name;
        public string email;
        public string password;
        public string contact;
        public string role;

        public Supervisor Supervisor
        {
            get => default;
            set
            {
            }
        }

        public HumanResource HumanResource
        {
            get => default;
            set
            {
            }
        }

        public Supervisor SupervisorAccount
        {
            get => default;
            set
            {
            }
        }

        public HumanResource HRAccount
        {
            get => default;
            set
            {
            }
        }

        public Student StudentAccount
        {
            get => default;
            set
            {
            }
        }
    }
}
