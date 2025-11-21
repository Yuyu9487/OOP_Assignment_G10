using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_G10.Models
{
    public class Company
    {
        public int companyID;
        public string name;
        public string location;

        public Job Job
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

        public HumanResource HRWorksAtCompany
        {
            get => default;
            set
            {
            }
        }

        public Job CompanyOffersJob
        {
            get => default;
            set
            {
            }
        }
    }
}
