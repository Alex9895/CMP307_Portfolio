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

namespace AssetTrackingSystem.Forms
{
    public partial class AddEmployeeForm : Form
    {
        public AddEmployeeForm()
        {
            InitializeComponent();
            displayDepartmentComboBox();
        }

        public void displayDepartmentComboBox()
        {
            List<Department> departments = DepartmentProcesses.DisplayDepartemnts();
            cmbDepartment.DataSource = departments;
            cmbDepartment.DisplayMember = "Name";
            cmbDepartment.ValueMember = "Id";
            cmbDepartment.SelectedIndex = 0;
        }

        private void btnSaveEmployee_Click(object sender, EventArgs e)
        {
            Employee employee = new Employee();
            employee.Employeeid = 0;
            employee.firstName = this.tbName.Text;
            employee.lastName = this.tbLastName.Text;
            employee.email = this.tbEmail.Text;

            Department department = new Department();
            department.Id = Convert.ToInt32(this.cmbDepartment.SelectedValue);
            employee.departmentInfo = department;
            EmployeeProcesses process = new EmployeeProcesses();
            process.createEmployee(employee);
            //displayDepartmentComboBox();
            this.DialogResult = DialogResult.OK;

        }
    }
}
