/*
 * Project: Asset Tracking System
 * 
 * This is the AddAssetForm class,form for adding new asset to the system.  
 * Provides an interface for users to interact with the system
 * form for adding new asset to the system.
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
            this.StartPosition = FormStartPosition.CenterScreen;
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

        /// <summary>
        /// Loads the selected assets information to the form fields
        /// </summary>
        /// <param name="asset">The hardware asset object information to be displayed and updated</param>
        public void updateAsset(Asset asset)
        {
            this.Text = "Edit Asset Details";

            this.tbSystemName.Text = asset.systemName;
            this.tbManufacturer.Text = asset.manufacturer;
            this.tbIp.Text = asset.ipAddress;
            this.tbModel.Text = asset.model;
            this.tbType.Text = asset.type;
            this.tbText.Text = asset.textNotes;
            this.tbPurchase.Text = asset.purchaseDate;
            this.cmbEmployee.SelectedValue = asset.employeeInfo.Employeeid;

            this.assetId = asset.id;
        }

        /// <summary>
        /// Creates an asset object and assigns values from the form fields.
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The event argument</param>
        private void btnSaveAsset_Click(object sender, EventArgs e)
        {
            if (ValidationInput.AllValidation(tbSystemName.Text))
            {
                MessageBox.Show("The System Name field is empty or in an Invalid format !!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ValidationInput.AllValidation(tbManufacturer.Text))
            {
                MessageBox.Show("The Manufacturer field is empty or in an Invalid format !!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ValidationInput.AllValidation(tbManufacturer.Text))
            {
                MessageBox.Show("The Manufacturer field is empty or in an Invalid format !!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ValidationInput.IPValidation(tbIp.Text))
            {
                MessageBox.Show("The Ip field is empty or in an Invalid format !!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ValidationInput.AllValidation(tbModel.Text))
            {
                MessageBox.Show("The Model field is empty or in an Invalid format !!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ValidationInput.AllValidation(tbType.Text))
            {
                MessageBox.Show("The Type field is empty or in an Invalid format !!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ValidationInput.DateValidation(tbPurchase.Text))
            {
                MessageBox.Show("The Date is in an Invalid format (YYYY-MM-DD is required) !!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

            if (assetId == 0)
            {
                process.AddAsset(asset);
                MessageBox.Show("Asset created successfully!!!");
            }
            else
            {
                process.updateAsset(asset);
                MessageBox.Show("Asset updated successfully!!!");
            }

            this.DialogResult = DialogResult.OK;
        }

        /// <summary>
        /// Opens the Add employee form to allow user to create a new employee
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The event argument</param>
        private void btnCreateEmployee_Click(object sender, EventArgs e)
        {
            AddEmployeeForm form = new AddEmployeeForm();
            form.ShowDialog();
            displayComboBox();
        }

        /// <summary>
        /// Automatically detects the hardware asset system information
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The event argument</param>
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

        /// <summary>
        /// Closes current form
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The event argument</param>
        private void btnCansel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
