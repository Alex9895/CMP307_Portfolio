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

        public static string getAllEmployee = "SELECT asset_employee.*, departments.department_name FROM asset_employee, departments WHERE asset_employee.department_id = departments.id;";

        public static string getSingleEmployee = "SELECT asset_employee.*, departments.* FROM asset_employee JOIN departments WHERE asset_employee.department_id = departments.id AND asset_employee.employee_id = @id;";

        public static string addEmployee = "INSERT INTO asset_employee (name, lastName, email, department_id) VALUES " +
                                           "(@firstName, @lastName, @email, @departmentId);";

        public static string updateEmployee = "UPDATE asset_employee SET name=@name, lastName=@lastName, email=@email, department_id=@departmentId WHERE employee_id=@id; ";

        public static string deleteEmployee = "DELETE FROM asset_employee WHERE employee_id=@id";

        public static string displayEmployeesName = "SELECT `employee_id`,`name`, `lastName` FROM asset_employee;";

        public static string getDepartments = "SELECT * FROM departments";

        public static string SoftwareGetALL = "SELECT asset_software.software_id, asset_software.softwareName, asset_software.softwareVersion, asset_software.Date, asset_software.asset_id, assets.systemName, assets.model FROM asset_software INNER JOIN assets ON asset_software.asset_id = assets.id ORDER BY assets.id DESC;";

        public static string getSingleSoftware = "SELECT asset_software.*, assets.systemName, assets.model FROM asset_software JOIN assets WHERE asset_software.asset_id = assets.id AND asset_software.software_id = @id;";

        public static string addSoftware = "INSERT INTO asset_software (softwareName, softwareVersion, Date, asset_id) VALUES (@softwareName, @softwareVersion, @Date, @asset_id ); ";

        public static string updateSoftware = "UPDATE asset_software SET softwareName=@softwareName, softwareVersion=@softwareVersion, Date=@date, asset_id=@AssetInfo WHERE software_id=@softwareID";

        public static string deleteSoftware = "DELETE FROM asset_software WHERE software_id=@software_id;";

        public static string getEmployeeRecord = "SELECT asset_employee.*, departments.department_name, assets.manufacturer, assets.type, assets.model, asset_software.softwareName FROM asset_employee LEFT JOIN departments ON asset_employee.department_id = departments.id LEFT JOIN assets ON asset_employee.employee_id = assets.employee_id LEFT JOIN asset_software ON assets.id = asset_software.asset_id WHERE asset_employee.employee_id = employee_id; ";

        public static string vulner_check = "SELECT software_id, softwareName, softwareVersion FROM asset_software;";

        public static string GetLogin = "SELECT asset_employee.*, asset_password.*, departments.* FROM asset_employee INNER JOIN asset_password ON asset_employee.employee_id = asset_password.employee_id INNER JOIN departments ON asset_employee.department_id = departments.id WHERE asset_employee.email = @email;";

        public static string GetAssetsForEmployee = "SELECT assets.*, asset_software.softwareName, asset_software.softwareVersion FROM assets LEFT JOIN asset_software ON assets.id = asset_software.asset_id WHERE assets.employee_id = @currentEmployee;";
    }


}
