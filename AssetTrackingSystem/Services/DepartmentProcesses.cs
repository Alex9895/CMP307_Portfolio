/*
 * Project: Asset Tracking System
 * 
 * This is the DepartmentProcesses class, which connects to the MySQL database 
 * and reads department information.
 *
 * Author: Aleksandrs Doroscenko.
 * Student number: 2512576
 * 
 * Reference: https://www.youtube.com/watch?v=T8Mq8_Y7tgY&t=1227s
 * Created: 02/11/2026
 */

using AssetTrackingSystem.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetTrackingSystem.Services
{
    public class DepartmentProcesses
    {
        public static List<Department> DisplayDepartemnts()
        {
            List<Department> departments = new List<Department>();
            try
            {
                using (MySqlConnection connection = DatabaseConnection.Connection())
                {
                    using (MySqlCommand command = new MySqlCommand(Sql_commands.getDepartments, connection))

                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Department department = new Department();
                                department.Id = reader.GetInt32(0);
                                department.Name = reader.GetString(1);

                                departments.Add(department);

                            } //end while
                        } // end using reader
                    } // end mySQL command
                } // end using connection
            } // end try

            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            } // end catch

            return departments;

        } // end displayALLAssets method
    }
}
