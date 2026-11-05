using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetTrackingSystem.Forms.Models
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

        public Asset()
        {

        }
    }
}
