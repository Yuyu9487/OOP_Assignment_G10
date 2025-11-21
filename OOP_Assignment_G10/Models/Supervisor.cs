using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_G10.Models
{
    public class Supervisor
    {
        public int supervisorID;
        public int userID;

        public Evaluation Evaluation
        {
            get => default;
            set
            {
            }
        }

        public Student StudentAssignedToSupervisor
        {
            get => default;
            set
            {
            }
        }

        public Evaluation EvaluatedBySupervisor
        {
            get => default;
            set
            {
            }
        }
    }
}
