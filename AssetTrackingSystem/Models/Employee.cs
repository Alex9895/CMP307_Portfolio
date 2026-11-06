using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetTrackingSystem.Models
{
    public class Employee
    {
        public int Employeeid { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string email { get; set; }
        public Department departmentInfo { get; set; }
        public string fullName
        {
            get { return firstName + " " + lastName; }
        }

        public Employee()
        {

        }
    }
}
