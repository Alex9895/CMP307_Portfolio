/*
 * Project: Asset Tracking System
 * 
 * This is the Asset class, which stores information about an asset such as id, name, model, manufacturer,
 * IP address, purchases date, and text notes. It also stores information about the employee 
 * who assigned  to the asset.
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
    public class Asset
    {
        public int id { get; set; }
        public string systemName { get; set; }
        public string model { get; set; }
        public string manufacturer { get; set; }
        public string type { get; set; }
        public string ipAddress { get; set; }
        public string purchaseDate { get; set; }
        public string textNotes { get; set; }
        public Employee employeeInfo { get; set; }

        /// <summary>
        /// Constructor used to create a new Asset object
        /// </summary>
        public Asset()
        {

        }
    }
}
