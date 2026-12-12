/*
 * Project: Asset Tracking System
 * 
 * This is the Software class, which stores information about a software such as id, name, and version. 
 * 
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
    public class Software
    {
        public int softwareID { get; set; }
        public string softwareName { get; set; }
        public string softwareVersion { get; set; }
        public string date { get; set; }

        public Asset AssetInfo { get; set; }
        public Software() 
        { 
        }
    }
}
