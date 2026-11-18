/*
 * Project: Asset Tracking System
 * 
 * This is the Sql_command class that stores SQL queries 
 * used by all process classes to communicate with the database
 *
 * Author: Aleksandrs Doroscenko.
 * Student number: 2512576
 * Created: 02/11/2026
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace AssetTrackingSystem.Services
{
    public class Sql_commands
    {
        public static string AssetGetALL = "SELECT assets.*, asset_employee.name, asset_employee.lastName FROM assets JOIN asset_employee WHERE assets.employee_id = asset_employee.employee_id ORDER BY assets.id DESC;";

        public static string getSingleAsset = "SELECT assets.*, asset_employee.name, asset_employee.lastName FROM assets JOIN asset_employee WHERE assets.employee_id = asset_employee.employee_id AND assets.id=@id";

        public static string addAsset = "INSERT INTO assets (systemName, model, manufacturer, type, ipAddress, purchaseDate, textNotes, employee_id) VALUES " +
                                        "(@systemName, @model, @manufacturer, @type, @ipAddress, @purchaseDate, @textNotes, @employee_id);";

        public static string updateAsset = "UPDATE assets SET systemName=@systemName, model=@model, manufacturer=@manufacturer, type=@type, ipAddress=@ipAddress, purchaseDate=@purchaseDate, textNotes=@textNotes, employee_id=@employee_id WHERE id=@id";

        public static string deleteAsset = "DELETE FROM assets WHERE id=@id";

        public static string getAllEmployee = "SELECT * FROM `asset_employee`;";

        public static string getSingleEmployee = "";

        public static string addEmployee = "INSERT INTO asset_employee (name, lastName, email, department_id) VALUES " +
                                           "(@firstName, @lastName, @email, @departmentId);";

        public static string updateEmployee = "";

        public static string deleteEmployee = "";

        public static string displayEmployeesName = "SELECT `employee_id`,`name`, `lastName` FROM asset_employee;";

        public static string getDepartments = "SELECT * FROM departments";

        public static string getLogin = "SELECT * FROM user WHERE username=@username and password_hash=@password_hash";
    }
}
