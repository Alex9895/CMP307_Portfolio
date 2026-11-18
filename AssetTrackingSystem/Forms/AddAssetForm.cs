/*
 * Project: Asset Tracking System
 * 
 * This is the AddAssetForm class, which provides a from for adding new asset to the system.
 *
 * Author: Aleksandrs Doroscenko.
 * Student number: 2512576
 * Created: 02/11/2026
 */
using AssetTrackingSystem.Models;
using AssetTrackingSystem.Services;
using MySqlX.XDevAPI.Common;
using Org.BouncyCastle.Tls.Crypto;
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

            tbSystemName.Enabled = true;
            tbManufacturer.Enabled = true;
            tbModel.Enabled = true;
            tbIp.Enabled = true;
            tbType.Enabled = true;
        }

        /// <summary>
        /// Loads employee ID's and names into the Employee Combo box
        /// Reference: https://stackoverflow.com/questions/600869/how-to-bind-a-list-to-a-combobox
        /// </summary>
        public void displayComboBox()
        {
            
            List<Employee> employees = EmployeeProcesses.DisplaEmployeesName();
            cmbEmployee.DataSource = employees;
            cmbEmployee.DisplayMember = "fullName";
            cmbEmployee.ValueMember = "Employeeid";
            cmbEmployee.SelectedIndex = 0;
        }
       
        private int assetId = 0;

        public void updateAsset(Asset asset)
        {
            this.Text = "Edit Asset Details";
            this.tbSystemName.Text = asset.systemName;
            this.tbManufacturer.Text = asset.manufacturer;
            this.tbIp.Text=asset.ipAddress;
            this.tbModel.Text = asset.model;
            this.tbType.Text = asset.type;
            this.tbText.Text = asset.textNotes;
            this.tbPurchase.Text = asset.purchaseDate;
            this.cmbEmployee.SelectedValue = asset.employeeInfo.Employeeid;

            this.assetId = asset.id;


        }
        private void btnSaveAsset_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbSystemName.Text))
            {
                MessageBox.Show("The System Name field cannot be blank");
                return;
            }

            if (string.IsNullOrWhiteSpace(tbManufacturer.Text))
            {
                MessageBox.Show("The Manufacturer field cannot be blank");
                return;
            }

            if (string.IsNullOrWhiteSpace(tbIp.Text))
            {
                MessageBox.Show("The IP address field cannot be blank");
                return;
            }

            if (string.IsNullOrWhiteSpace(tbModel.Text))
            {
                MessageBox.Show("The Model field cannot be blank");
                return;
            }

            if (string.IsNullOrWhiteSpace(tbType.Text))
            {
                MessageBox.Show("The Type field cannot be blank");
                return;
            }

           
            Asset asset = new Asset();
            asset.id = this.assetId;
            asset.systemName = this.tbSystemName.Text;
            asset.model = this.tbModel.Text;
            asset.manufacturer = this.tbManufacturer.Text;
            asset.type = this.tbType.Text;
            asset.ipAddress = this.tbIp.Text;

            if (string.IsNullOrWhiteSpace(tbPurchase.Text))
            {
                asset.purchaseDate = null;
            }
            else
            {
                asset.purchaseDate = this.tbPurchase.Text;
            }

            if (string.IsNullOrWhiteSpace(tbText.Text))
            {
                asset.textNotes = null;
            }
            else
            {
                asset.textNotes = this.tbText.Text;
            }

            Employee employee = new Employee();
            employee.Employeeid = Convert.ToInt32(this.cmbEmployee.SelectedValue);
            asset.employeeInfo = employee;

            AssetProcesses process = new AssetProcesses();

            if (assetId ==0)
            {
                process.AddAsset(asset);
            }
            else
            {
                process.updateAsset(asset);
            }

           
            MessageBox.Show("Asset created successfully!!!");
            this.DialogResult = DialogResult.OK;
        }

        private void btnCreateEmployee_Click(object sender, EventArgs e)
        {
            AddEmployeeForm form = new AddEmployeeForm();
            form.ShowDialog();
            displayComboBox();
        }

        private void btnAutoDetect_Click(object sender, EventArgs e)
        {
            SystemInfoReader infoReader = new SystemInfoReader();
            tbSystemName.Text = infoReader.GetSystemInfo("Name");
            tbModel.Text = infoReader.GetSystemInfo("Model");
            tbManufacturer.Text = infoReader.GetSystemInfo("Manufacturer");
            tbType.Text = infoReader.GetSystemInfo("SystemType");
            tbIp.Text = infoReader.GetIpAddress();

            tbSystemName.Enabled = false;
            tbManufacturer.Enabled = false;
            tbModel.Enabled = false;
            tbIp.Enabled = false;
            tbType.Enabled = false;
        }
    }
}
