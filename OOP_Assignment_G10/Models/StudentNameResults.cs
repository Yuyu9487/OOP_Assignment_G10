using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_G10.Models
{
    public class StudentNameResult
    {
        public int StudentID { get; set; }
        public string Name { get; set; }

        public override string ToString()
        {
            return $"{StudentID} - {Name}";
        }
    }

}
