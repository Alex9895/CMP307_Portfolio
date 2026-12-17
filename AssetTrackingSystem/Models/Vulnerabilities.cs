using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetTrackingSystem.Models
{
    public class Vulnerabilities
    {
        public string cveID { get; set; }

        public string risk_type { get; set; }

        public string risk_score { get; set; }

        public string v_description { get; set;}

        public string v_pub_date { get; set; }

        public int softwareID { get; set; }

        public string softwareName { get; set; }
        public Vulnerabilities() 
        { 
        }

    }
}
