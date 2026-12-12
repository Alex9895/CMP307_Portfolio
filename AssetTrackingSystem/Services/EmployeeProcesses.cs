/*
 * Project: Asset Tracking System
 * 
 * This is the EmployeeProcesses class, which connects to the MySQL database 
 * and manages employee information.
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
    public class EmployeeProcesses
    {
        // Stores the connection details required to connect to MySQL
        private static string constring = "Server=lochnagar.abertay.ac.uk;Database=sql2512576;User=sql2512576;Password=genius-remains-shark-ryan;";

        /// <summary>
        /// Retrieves all employee records from the database
        /// </summary>
        /// <returns>A list of all employees</returns>
        public static List<Employee> DisplayAllEmployees()
        {
            List<Employee> employees = new List<Employee>();
            try
            {
                using (MySqlConnection connection = new MySqlConnection(constring))
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(Sql_commands.getAllEmployee, connection))

                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Employee employee = new Employee();
                                employee.Employeeid = reader.GetInt32(0);
                                employee.firstName = reader.GetString(1);
                                employee.lastName = reader.GetString(2);
                                employee.email = reader.GetString(3);

                                Department employeeDepartment = new Department();
                                employeeDepartment.Name = reader.GetString(5);
                                employee.departmentInfo = employeeDepartment;

                                employees.Add(employee);

                            } //end while
                        } // end using reader
                    } // end mySQL command
                } // end using connection
            } // end try

            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            } // end catch

            return employees;

        } // end displayALLAssets method

        public static List<Employee> DisplaEmployeesName()
        {
            List<Employee> employees = new List<Employee>();
            try
            {
                using (MySqlConnection connection = new MySqlConnection(constring))
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(Sql_commands.getAllEmployee, connection))

                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Employee employee = new Employee();
                                employee.Employeeid = reader.GetInt32(0);
                                employee.firstName = reader.GetString(1);
                                employee.lastName = reader.GetString(2);
                                employee.email = reader.GetString(3);

                                employees.Add(employee);

                            } //end while
                        } // end using reader
                    } // end mySQL command
                } // end using connection
            } // end try

            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            } // end catch

            return employees;

        } // end displayALLAssets method

        /// <summary>
        /// Retrieves an employee from database using their id 
        /// </summary>
        /// <param name="id"> Employee id number in the Database</param>
        /// <returns>The Employee object if found,or null otherwise</returns>
        public Employee GetEmployeeById(int id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(constring))
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(Sql_commands.getSingleEmployee, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Employee employee = new Employee();
                                employee.Employeeid = reader.GetInt32(0);
                                employee.firstName = reader.GetString(1);
                                employee.lastName = reader.GetString(2);
                                employee.email = reader.GetString(3);

                                Department employeeDepartment = new Department();
                                employeeDepartment.Id = reader.GetInt32(4);
                                employeeDepartment.Name = reader.GetString(6);
                                employee.departmentInfo = employeeDepartment;

                                return employee;

                            } // end if statement
                        } // end MySqlDataReader
                    } // end command
                } // end MySqlConnection
            } //end try block

            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            } // end catch block

            return null;

        } // end GetEmployeeById method

        /// <summary>
        /// Create a new employee record in the database
        /// </summary>
        /// <param name="employee">The employee object containing information to be inserted</param>
        public void createEmployee(Employee employee)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(constring))
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(Sql_commands.addEmployee, connection))
                    {
                        command.Parameters.AddWithValue("@firstName", employee.firstName);
                        command.Parameters.AddWithValue("@lastName", employee.lastName);
                        command.Parameters.AddWithValue("@email", employee.email);
                        command.Parameters.AddWithValue("@departmentId", employee.departmentInfo.Id);

                        command.ExecuteNonQuery();
                    }// end command
                } // end connection
            } // end try 

            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());

            } // end catch
        } // ends create method

        /// <summary>
        /// Updates an existing employee's information in the database. 
        /// </summary>
        /// <param name="employee">The employee object containing updated information</param>
        public void updateEmployee(Employee employee)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(constring))
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(Sql_commands.updateEmployee, connection))
                    {
                        command.Parameters.AddWithValue("@id", employee.Employeeid);
                        command.Parameters.AddWithValue("@name", employee.firstName);
                        command.Parameters.AddWithValue("@lastName", employee.lastName);
                        command.Parameters.AddWithValue("@email", employee.email);
                        command.Parameters.AddWithValue("@departmentId", employee.departmentInfo.Id);

                        command.ExecuteNonQuery();
                    } // end command
                } // end connection
            } // end try
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            } // end catch
        }// end  update method

        /// <summary>
        /// Delete an employee record from the database
        /// </summary>
        /// <param name="id">The id of the employee to be deleted</param>
        public bool DeleteEmployee(int id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(constring))
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(Sql_commands.deleteEmployee, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        int rows = command.ExecuteNonQuery();
                        return rows > 0;
                    } // end command
                } // end connection
            } // end try
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
                return false;
            } // end catch
        }// end  delete method
    }
}

