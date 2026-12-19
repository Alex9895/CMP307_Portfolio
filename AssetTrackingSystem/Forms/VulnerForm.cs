using AssetTrackingSystem.Forms;
using AssetTrackingSystem.Models;
using AssetTrackingSystem.Services;
using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AssetTrackingSystem
{
    public partial class VulnerForm : Form
    {
        public VulnerForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            ReadUserInfo();
            ReadVulnerability();
        }

        /// <summary>
        /// Loads software all software records
        /// </summary>
        private async void ReadVulnerability()
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("Software Name");
            dataTable.Columns.Add("Version");
            dataTable.Columns.Add("CVE ID");
            dataTable.Columns.Add("Severity");
            dataTable.Columns.Add("CVC Score");
            dataTable.Columns.Add("Description");
            dataTable.Columns.Add("Date");

            List<Software> all_software = new List<Software>();
            all_software = SoftwareProcesses.VulnerabilitiesCheck();

            List<Vulnerabilities> vulnerabilities = new List<Vulnerabilities>();
            foreach (Software single_software in all_software)
            {
                
                
                string json_critical = await APIReport.GetReportAsync(single_software, "CRITICAL");
                List<Vulnerabilities> vulnerabilitiesCritical = VulnerabilitiesProcesses.ReadVulnerabilities(json_critical, single_software);


                string json_high = await APIReport.GetReportAsync(single_software, "HIGH");
                List<Vulnerabilities> vulnerabilitiesHigh = VulnerabilitiesProcesses.ReadVulnerabilities(json_high, single_software);

                vulnerabilities.AddRange(vulnerabilitiesCritical);
                vulnerabilities.AddRange(vulnerabilitiesHigh);
            }

           

            foreach (Vulnerabilities vulnerability in vulnerabilities)
            {
                DataRow row = dataTable.NewRow();

               
                row["Software Name"] = vulnerability.softwareID;
                row["Version"] = vulnerability.softwareName;
                row["CVE ID"] = vulnerability.cveID;
                row["Severity"] = vulnerability.risk_type;
                row["CVC Score"] = vulnerability.risk_score;
                row["Description"] = vulnerability.v_description;
                row["Date"] = vulnerability.v_pub_date;
                
                dataTable.Rows.Add(row);
            } //end foreach

            this.gridVulnerList.DataSource = dataTable;
        }

        /// <summary>
        /// Displays user info on labels
        /// </summary>
        public void ReadUserInfo()
        {
            lbUserName.Text = Login.CurrentEmployee.firstName;
            lbUserSurname.Text = Login.CurrentEmployee.lastName;
            lbUserEmail.Text = Login.CurrentEmployee.email;
            lbUserDepartment.Text = Login.CurrentEmployee.departmentInfo.Name;
        }
    }
}
