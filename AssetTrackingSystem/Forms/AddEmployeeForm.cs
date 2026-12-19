/*
 * Project: Asset Tracking System
 * 
 * This is the AddEmployeeForm class, which provides a from for adding new employee to the system.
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AssetTrackingSystem.Forms
{
    public partial class AddEmployeeForm : Form
    {
        public AddEmployeeForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            displayDepartmentComboBox();
        }

        /// <summary>
        /// Loads the department's name and ID into the department Combo box.
        /// Reference: https://stackoverflow.com/questions/600869/how-to-bind-a-list-to-a-combobox
        /// </summary>
        public void displayDepartmentComboBox()
        {

            List<Department> departments = DepartmentProcesses.DisplayDepartemnts();
            cmbDepartment.DataSource = departments;
            cmbDepartment.DisplayMember = "Name";
            cmbDepartment.ValueMember = "Id";
            cmbDepartment.SelectedIndex = 0;
        }

        private int employeeid = 0;

        /// <summary>
        /// Loads the selected Employee information to the form fields
        /// </summary>
        /// <param name="asset">The employee object information to be displayed and updated</param>
        public void updateEmployee(Employee employee)
        {
            this.Text = "Edit Employee Details";
            this.tbName.Text = employee.firstName;
            this.tbLastName.Text = employee.lastName;
            this.tbEmail.Text = employee.email;
            this.cmbDepartment.SelectedValue = employee.departmentInfo.Id;

            employeeid = employee.Employeeid;
        }
        /// <summary>
        /// Saves entered employee's details
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The event</param>
        private void btnSaveEmployee_Click(object sender, EventArgs e)
        {

            if (ValidationInput.NameValidation(tbName.Text))
            {
                MessageBox.Show("Name is empty or in an Invalid format !!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ValidationInput.NameValidation(tbLastName.Text))
            {
                MessageBox.Show("Last name is empty or in an Invalid format !!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ValidationInput.emailValidation(tbEmail.Text))
            {
                MessageBox.Show("Email is empty or in an invalid format !!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Employee employee = new Employee();
            employee.Employeeid = employeeid;
            employee.firstName = this.tbName.Text;
            employee.lastName = this.tbLastName.Text;
            employee.email = this.tbEmail.Text;

            Department department = new Department();
            department.Id = Convert.ToInt32(this.cmbDepartment.SelectedValue);
            employee.departmentInfo = department;

            EmployeeProcesses process = new EmployeeProcesses();
            if (employeeid == 0)
            {
                process.createEmployee(employee);
                MessageBox.Show("Employee created");
            }
            else
            {
                process.updateEmployee(employee);
                MessageBox.Show("Updated successfully!!!");
            }
            this.DialogResult = DialogResult.OK;

        }

        /// <summary>
        /// Closes this form
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The Event</param>
        private void btnCansel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
