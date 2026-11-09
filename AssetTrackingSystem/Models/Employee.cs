/*
 * Project: Asset Tracking System
 * 
 * This is the Employee class which stores information about an employee such as their first name, 
 * last name, and email address. 
 * It also stores information about the department where the employee works.
 *
 * Author: Aleksandrs Doroscenko.
 * Student number: 2512576
 * Created: 01/11/2026
 */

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

        /// <summary>
        /// Constructor used to create a new Employee object
        /// </summary>
        public Employee()
        {

        }
    }
}
