/*
 * Project: Asset Tracking System
 * 
 * This is the Department class which stores information about a department 
 * such as its id and department name.
 * 
 * Author: Aleksandrs Doroscenko.
 * Student number: 2512576
 * Created: 06/11/2026
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetTrackingSystem.Models
{
    public class Department
    {
        public int Id { get; set; }

        public string Name { get; set; }


        public Department()
        {

        }
    }
}
