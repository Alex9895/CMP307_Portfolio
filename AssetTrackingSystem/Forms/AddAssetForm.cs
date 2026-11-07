using AssetTrackingSystem.Models;
using AssetTrackingSystem.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace AssetTrackingSystem.Forms
{
    public partial class AddAssetForm : Form
    {
        public AddAssetForm()
        {
            InitializeComponent();
            displayComboBox();
        }
        public void displayComboBox()
        {
            List<Employee> employees = EmployeeProcesses.DisplaEmployeesName();
            cmbEmployee.DataSource = employees;
            cmbEmployee.DisplayMember = "fullName";
            cmbEmployee.ValueMember = "Employeeid";
            cmbEmployee.SelectedIndex = 0;
        }

        private void btnSaveAsset_Click(object sender, EventArgs e)
        {
            Asset asset = new Asset();
            asset.id = 0;
            asset.systemName = this.tbSystemName.Text;
            asset.model = this.tbModel.Text;
            asset.manufacturer = this.tbManufacturer.Text;
            asset.type = this.tbType.Text;
            asset.ipAddress = this.tbIp.Text;
            asset.purchaseDate = this.tbPurchase.Text;
            //asset.purchaseDate = this.dateTimePicker.Value.ToString("yyyy-MM-dd");
            asset.textNotes = this.tbText.Text;

            Employee employee = new Employee();
            employee.Employeeid = Convert.ToInt32(this.cmbEmployee.SelectedValue);
            asset.employeeInfo = employee;

            AssetProcesses process = new AssetProcesses();
            process.AddAsset(asset);
            this.DialogResult |= DialogResult.OK;
        }

        private void AddAssetForm_Load(object sender, EventArgs e)
        {

        }

        private void btnCreateEmployee_Click(object sender, EventArgs e)
        {
            AddEmployeeForm form = new AddEmployeeForm();
            form.ShowDialog();
        }

        private void btnAutoDetect_Click(object sender, EventArgs e)
        {
            SystemInfoReader infoReader = new SystemInfoReader();
            tbSystemName.Text = infoReader.GetSystemInfo("Name");
            tbModel.Text = infoReader.GetSystemInfo("Model");
            tbManufacturer.Text = infoReader.GetSystemInfo("Manufacturer");
            tbType.Text = infoReader.GetSystemInfo("SystemType");
            tbIp.Text = infoReader.GetIpAddress();
        }
    }
}
