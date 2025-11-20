using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_G10.Models
{
    public class Student
    {
        public int studentID;
        public int userID;
        public int jobID;
        public int supervisorID;

        public Evaluation Evaluation
        {
            get => default;
            set
            {
            }
        }

        public Logbook Logbook
        {
            get => default;
            set
            {
            }
        }

        public ApplicationForm ApplicationForm
        {
            get => default;
            set
            {
            }
        }

        public Evaluation StudentHasEvaluation
        {
            get => default;
            set
            {
            }
        }

        public Logbook StudentWritesLogbook
        {
            get => default;
            set
            {
            }
        }

        public ApplicationForm StudentSubmitsApplication
        {
            get => default;
            set
            {
            }
        }
    }
}
