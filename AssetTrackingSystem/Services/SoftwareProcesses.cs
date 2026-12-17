/*
 * Project: Asset Tracking System
 * 
 * This is the SoftwareProcesses class, which connects to the MySQL database 
 * and manages Software asset information.
 *
 * Author: Aleksandrs Doroscenko.
 * Student number: 2512576
 * 
 * References: https://www.youtube.com/watch?v=T8Mq8_Y7tgY&t=1227s
 *             https://learn.microsoft.com/en-us/dotnet/api/system.data.sqlclient.sqldatareader.isdbnull?view=netframework-4.8.1
 * Created: 11/12/2026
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
    public class SoftwareProcesses
    {
        /// <summary>
        /// Retrieves all software assets and linked hardware records from the database
        /// </summary>
        /// <returns>A list of all software</returns>
        public static List<Software> DisplayAllSoftware()
        {
            List<Software> softwares = new List<Software>();
            try
            {
                using (MySqlConnection connection = DatabaseConnection.Connection())
                {
                    using (MySqlCommand command = new MySqlCommand(Sql_commands.SoftwareGetALL, connection))

                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Software software = new Software();
                                software.softwareID = reader.GetInt32(0);
                                software.softwareName = reader.GetString(1);
                                software.softwareVersion = reader.GetString(2);
                                software.date = reader.GetDateTime(3).ToString("yyyy-MM-dd");

                                Asset asset = new Asset();
                                asset.id = reader.GetInt32(4);
                                asset.systemName = reader.GetString(5);
                                asset.model = reader.GetString(6);
                                software.AssetInfo = asset;


                                softwares.Add(software);

                            } // end while loop
                        } // MySqlDataReader
                    } // end MySqlCommand
                } // end MySqlConnection
            } // end try block

            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            } // end catch block

            return softwares;

        } // end method

        /// <summary>
        /// Retrieves the single software record from database using their id 
        /// </summary>
        /// <param name="id">The Software Asset id number in the Database</param>
        /// <returns>The Software Asset object if found,or null otherwise</returns>
        public Software GetSoftwareById(int id)
        {
            try
            {
                using (MySqlConnection connection = DatabaseConnection.Connection())
                {
                    using (MySqlCommand command = new MySqlCommand(Sql_commands.getSingleSoftware, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Software software = new Software();
                                software.softwareID = reader.GetInt32(0);
                                software.softwareName = reader.GetString(1);
                                software.softwareVersion = reader.GetString(2);
                                software.date = reader.GetDateTime(3).ToString("yyyy-MM-dd");

                                Asset asset = new Asset();
                                asset.id = reader.GetInt32(4);
                                asset.systemName = reader.GetString(5);
                                asset.model = reader.GetString(6);

                                software.AssetInfo = asset;
                                return software;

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

        } // end method

        /// <summary>
        /// Create a new hardware asset record in the database
        /// </summary>
        /// <param name="software">The hardware asset object containing information to be inserted</param>
        public void AddSoftware(Software software)
        {
            try
            {
                using (MySqlConnection connection = DatabaseConnection.Connection())
                {
                    using (MySqlCommand command = new MySqlCommand(Sql_commands.addSoftware, connection))
                    {
                        command.Parameters.AddWithValue("@softwareName", software.softwareName);
                        command.Parameters.AddWithValue("@softwareVersion", software.softwareVersion);
                        command.Parameters.AddWithValue("@date", software.date);
                        command.Parameters.AddWithValue("@asset_id", software.AssetInfo.id);

                        command.ExecuteNonQuery();
                    }// end command
                } // end coonection
            } // end try 
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            } // end catch
        } // ends CreateSoftware method

        /// <summary>
        /// Updates an existing software's information in the database. 
        /// </summary>
        /// <param name="software">The software object containing updated information</param>
        public void updateSoftware(Software software)
        {
            try
            {
                using (MySqlConnection connection = DatabaseConnection.Connection())
                {
                    using (MySqlCommand command = new MySqlCommand(Sql_commands.updateSoftware, connection))
                    {
                        command.Parameters.AddWithValue("@softwareID", software.softwareID);
                        command.Parameters.AddWithValue("@softwareName", software.softwareName);
                        command.Parameters.AddWithValue("@softwareVersion", software.softwareVersion);
                        command.Parameters.AddWithValue("@date", software.date);
                        command.Parameters.AddWithValue("@AssetInfo", software.AssetInfo.id);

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
        /// Delete an software asset record from the database
        /// </summary>
        /// <param name="id">The id of the software asset to be deleted</param>
        public bool DeleteSoftware(int software_id)
        {
            try
            {
                using (MySqlConnection connection = DatabaseConnection.Connection())
                {
                    using (MySqlCommand command = new MySqlCommand(Sql_commands.deleteSoftware, connection))
                    {
                        command.Parameters.AddWithValue("@software_id", software_id);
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

        public static List<Software> VulnerabilitiesCheck()
        {
            List<Software> softwares = new List<Software>();
            try
            {
                using (MySqlConnection connection = DatabaseConnection.Connection())
                {
                    using (MySqlCommand command = new MySqlCommand(Sql_commands.vulner_check, connection))

                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Software software = new Software();
                                software.softwareID = reader.GetInt32(0);
                                software.softwareName = reader.GetString(1);
                                software.softwareVersion = reader.GetString(2);
                               
                                softwares.Add(software);

                            } // end while loop
                        } // MySqlDataReader
                    } // end MySqlCommand
                } // end MySqlConnection
            } // end try block

            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            } // end catch block

            return softwares;
        } // end method

        /// <summary>
        /// Retrieves hardware and software records from the database for a single employee
        /// </summary>
        /// <returns>A list of assets belong to single employees</returns>
        public static List<Software> DisplayAssetsForEmployees()
        {
            List<Software> softwares = new List<Software>();
            try
            {
                using (MySqlConnection connection = DatabaseConnection.Connection())
                {
                    using (MySqlCommand command = new MySqlCommand(Sql_commands.GetAssetsForEmployee, connection))

                    {
                        command.Parameters.AddWithValue("@currentEmployee", Login.CurrentEmployee.Employeeid);
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                            
                                Software software = new Software();
                                software.softwareName = reader.GetString(9);
                                software.softwareVersion = reader.GetString(10);
                                
                                Asset asset = new Asset();
                                asset.id = reader.GetInt32(0);
                                asset.model = reader.GetString(2);
                                asset.manufacturer = reader.GetString(3);
                                asset.type = reader.GetString(4 );
                                asset.ipAddress = reader.GetString(5).ToString();

                                software.AssetInfo = asset;

                                softwares.Add(software);

                            } // end while loop
                        } // MySqlDataReader
                    } // end MySqlCommand
                } // end MySqlConnection
            } // end try block

            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            } // end catch block

            return softwares;
        } // end displayALLAssets method

    }
}
