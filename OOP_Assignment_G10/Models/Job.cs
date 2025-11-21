using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_G10.Models
{
    public class Job
    {
        public int jobID;
        public string name;
        public int companyID;
        public string qualification;
        public int startSalary;
        public int endSalary;
        public string jobTask;
        public string status;

        public ApplicationForm ApplicationForm
        {
            get => default;
            set
            {
            }
        }

        public Student StudentJob
        {
            get => default;
            set
            {
            }
        }

        public ApplicationForm JobApplications
        {
            get => default;
            set
            {
            }
        }
    }
}
