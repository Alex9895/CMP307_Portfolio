/*
 * Project: Asset Tracking System
 * 
 * This is the AddEmployeeForm class, which provides a from for adding new software to the system.
 *
 * Author: Aleksandrs Doroscenko.
 * Student number: 2512576
 * Created: 02/11/2026
 */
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
    public partial class AddSoftwareForm : Form
    {
        public AddSoftwareForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            displayComboBox();

            tbSoftwareName.Enabled = true;
            tbVersion.Enabled = true;
            tbPurchase.Enabled = true;
        }

        /// <summary>
        /// Loads employee ID's and names into the Employee Combo box
        /// Reference: https://stackoverflow.com/questions/600869/how-to-bind-a-list-to-a-combobox
        /// </summary>
        public void displayComboBox()
        {

            List<Asset> assets = AssetProcesses.DisplayAssetsItems();
            cmbSoftware.DataSource = assets;
            cmbSoftware.DisplayMember = "systemName";
            cmbSoftware.ValueMember = "id";
            cmbSoftware.SelectedIndex = 0;
        }

        private int softwareId = 0;

        /// <summary>
        /// Loads the selected software information to the form fields
        /// 
        /// Reference: https://stackoverflow.com/questions/6817266/how-to-get-the-current-date-without-the-time
        /// </summary>
        /// <param name="software">The software asset object information to be displayed and update</param>
        public void updateSoftware(Software software)
        {
            this.Text = "Edit Software Details";
            this.tbSoftwareName.Text = software.softwareName;
            this.tbVersion.Text = software.softwareVersion;
            this.tbPurchase.Text = DateTime.Now.ToString("yyyy-MM-dd");
            tbPurchase.Enabled = false;
            this.cmbSoftware.SelectedValue = software.AssetInfo.id;


            softwareId = software.softwareID;
        }

        /// <summary>
        /// Saves the entered software details
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The Event</param>
        private void btnSaveAsset_Click(object sender, EventArgs e)
        {

            if (ValidationInput.AllValidation(tbSoftwareName.Text))
            {
                MessageBox.Show("The Software Name is empty or in an Invalid format !!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ValidationInput.AllValidation(tbVersion.Text))
            {
                MessageBox.Show("The Software version is empty or in an Invalid format !!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ValidationInput.DateValidation(tbPurchase.Text))
            {
                MessageBox.Show("The Date is in an Invalid format (YYYY-MM-DD is required) !!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Software software = new Software();
            software.softwareID = softwareId;
            software.softwareName = this.tbSoftwareName.Text;
            software.softwareVersion = this.tbVersion.Text;
            software.date = this.tbPurchase.Text;

            if (string.IsNullOrWhiteSpace(tbPurchase.Text))
            {
                software.date = null;
            }
            else
            {
                software.date = this.tbPurchase.Text;
            }

            Asset asset = new Asset();
            asset.id = Convert.ToInt32(this.cmbSoftware.SelectedValue);
            software.AssetInfo = asset;



            SoftwareProcesses process = new SoftwareProcesses();

            if (softwareId == 0)
            {
                process.AddSoftware(software);
                MessageBox.Show("Software created successfully!!!");
            }
            else
            {
                process.updateSoftware(software);
                MessageBox.Show("updated successfully!!!");
            }



            this.DialogResult = DialogResult.OK;
        }

        /// <summary>
        /// Opens the add Asset form
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The event</param>
        private void btnCreateHardware_Click(object sender, EventArgs e)
        {
            AddAssetForm form = new AddAssetForm();
            form.ShowDialog();
            displayComboBox();
        }

        /// <summary>
        /// Retrieves the OS info using SystemInforeader class.
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The event</param>
        private void btnAutoDetect_Click(object sender, EventArgs e)
        {
            string fullOSname = SystemInfoReader.GetSoftwareName("Caption");
            string[] os_parts = fullOSname.Split(" ");
            tbSoftwareName.Text = os_parts[1]+" " + os_parts[2];
            tbVersion.Text = SystemInfoReader.GetSoftwareVersion("DisplayVersion");

            tbSoftwareName.Enabled = false;
            tbVersion.Enabled = false;
        }

        /// <summary>
        /// Closes this form
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The event</param>
        private void btnCansel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
