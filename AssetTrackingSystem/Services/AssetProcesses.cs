/*
 * Project: Asset Tracking System
 * 
 * This is the AssetProcesses class, which connects to the MySQL database 
 * and manages asset information.
 *
 * Author: Aleksandrs Doroscenko.
 * Student number: 2512576
 * 
 * References: https://www.youtube.com/watch?v=T8Mq8_Y7tgY&t=1227s
 *             https://learn.microsoft.com/en-us/dotnet/api/system.data.sqlclient.sqldatareader.isdbnull?view=netframework-4.8.1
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
    public class AssetProcesses
    {
        // Stores the connection details required to connect to MySQL
        private static string constring = "Server=lochnagar.abertay.ac.uk;Database=sql2512576;User=sql2512576;Password=genius-remains-shark-ryan;";

        /// <summary>
        /// Retrieves all assets records from the database
        /// </summary>
        /// <returns>A list of all assets and the names of their assigned employees</returns>
        public List<Asset> DisplayAllAssets()
        {
            List<Asset> assets = new List<Asset>();
            try
            {
                using (MySqlConnection connection = new MySqlConnection(constring))
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(Sql_commands.AssetGetALL, connection))

                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Asset asset = new Asset();
                                asset.id = reader.GetInt32(0);
                                asset.systemName = reader.GetString(1);
                                asset.model = reader.GetString(2);
                                asset.manufacturer = reader.GetString(3);
                                asset.type = reader.GetString(4);
                                asset.ipAddress = reader.GetString(5).ToString();

                                if (!reader.IsDBNull(6))
                                {
                                    asset.purchaseDate = reader.GetDateTime(6).ToString("yyyy-MM-dd");
                                }
                                else
                                {
                                    asset.purchaseDate = null;
                                    
                                }

                                if (!reader.IsDBNull(7))
                                {
                                    asset.textNotes = reader.GetString(7);
                                    
                                }
                                else
                                {
                                    asset.textNotes = null;
                                }

                                Employee employee = new Employee();
                                employee.Employeeid = reader.GetInt32(8);
                                employee.firstName = reader.GetString(9);
                                employee.lastName = reader.GetString(10);
                                asset.employeeInfo = employee;

                                assets.Add(asset);

                            } // end while loop
                        } // MySqlDataReader
                    } // end MySqlCommand
                } // end MySqlConnection
            } // end try block

            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            } // end catch block

            return assets;

        } // end displayALLAssets method


        /// <summary>
        /// Retrieves assets records from the database
        /// </summary>
        /// <returns>A list of all assets</returns>
        public static List<Asset> DisplayAssetsItems()
        {
            List<Asset> assets = new List<Asset>();
            try
            {
                using (MySqlConnection connection = new MySqlConnection(constring))
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(Sql_commands.AssetGetALL, connection))

                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Asset asset = new Asset();
                                asset.id = reader.GetInt32(0);
                                asset.systemName = reader.GetString(1);
                                asset.model = reader.GetString(2);

                                assets.Add(asset);

                            } // end while loop
                        } // MySqlDataReader
                    } // end MySqlCommand
                } // end MySqlConnection
            } // end try block

            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            } // end catch block

            return assets;

        } // end displayALLAssets method

        /// <summary>
        /// Retrieves an asset from database using their id 
        /// </summary>
        /// <param name="id"> Asset id number in the Database</param>
        /// <returns>The Asset object if found,or null otherwise</returns>
        public Asset GetAssetById(int id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(constring))
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(Sql_commands.getSingleAsset, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Asset asset = new Asset();
                                asset.id = reader.GetInt32(0);
                                asset.systemName = reader.GetString(1);
                                asset.model = reader.GetString(2);
                                asset.manufacturer = reader.GetString(3);
                                asset.type = reader.GetString(4);
                                asset.ipAddress = reader.GetString(5).ToString();

                                if (!reader.IsDBNull(6))
                                {
                                    asset.purchaseDate = reader.GetDateTime(6).ToString("yyyy-MM-dd");
                                }
                                else
                                {
                                    asset.purchaseDate = null;

                                }

                                if (!reader.IsDBNull(7))
                                {
                                    asset.textNotes = reader.GetString(7);

                                }
                                else
                                {
                                    asset.textNotes = null;
                                }

                                Employee employee = new Employee();
                                employee.Employeeid = reader.GetInt32(8);
                                employee.firstName = reader.GetString(9);
                                employee.lastName = reader.GetString(10);

                                asset.employeeInfo = employee;

                                return asset;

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

        } // end GetAssetById method

        /// <summary>
        /// Create a new hardware asset record in the database
        /// </summary>
        /// <param name="asset">The hardware asset object containing information to be inserted</param>
        public void AddAsset(Asset asset)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(constring))
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(Sql_commands.addAsset, connection))
                    {
                        command.Parameters.AddWithValue("@systemName", asset.systemName);
                        command.Parameters.AddWithValue("@model", asset.model);
                        command.Parameters.AddWithValue("@manufacturer", asset.manufacturer);
                        command.Parameters.AddWithValue("@type", asset.type);
                        command.Parameters.AddWithValue("@ipAddress", asset.ipAddress);
                        command.Parameters.AddWithValue("@purchaseDate", asset.purchaseDate);
                        command.Parameters.AddWithValue("@textNotes", asset.textNotes);
                        command.Parameters.AddWithValue("@employee_id", asset.employeeInfo.Employeeid);

                        command.ExecuteNonQuery();
                    }// end command
                } // end coonection
            } // end try 
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            } // end catch
        } // ends CreateAasset method

        /// <summary>
        /// Updates an existing hardware's information in the database. 
        /// </summary>
        /// <param name="asset">The hardware object containing updated information</param>
        public void updateAsset(Asset asset)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(constring))
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(Sql_commands.updateAsset, connection))
                    {
                        command.Parameters.AddWithValue("@id", asset.id);
                        command.Parameters.AddWithValue("@systemName", asset.systemName);
                        command.Parameters.AddWithValue("@model", asset.model);
                        command.Parameters.AddWithValue("@manufacturer", asset.manufacturer);
                        command.Parameters.AddWithValue("@type", asset.type);
                        command.Parameters.AddWithValue("@ipAddress", asset.ipAddress);
                        command.Parameters.AddWithValue("@purchaseDate", asset.purchaseDate);
                        command.Parameters.AddWithValue("@textNotes", asset.textNotes);
                        command.Parameters.AddWithValue("@employee_id", asset.employeeInfo.Employeeid);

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
        /// Delete an hardware asset record from the database
        /// </summary>
        /// <param name="id">The id of the hardware asset to be deleted</param>
        public bool DeleteAsset(int id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(constring))
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(Sql_commands.deleteAsset, connection))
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
