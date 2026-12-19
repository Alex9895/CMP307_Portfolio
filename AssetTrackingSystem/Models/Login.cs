/*
 * Project: Asset Tracking System
 * 
 * This is the Login class, which stores information about a currently logged in employee
 *
 * Author: Aleksandrs Doroscenko.
 * Student number: 2512576
 * Created: 10/12/2026
 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetTrackingSystem.Models
{
    public static class Login
    {
        public static Employee CurrentEmployee { get; set; }

    }
}
