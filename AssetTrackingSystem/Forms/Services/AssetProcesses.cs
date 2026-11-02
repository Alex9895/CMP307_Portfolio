using AssetTrackingSystem.Forms.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetTrackingSystem.Forms.Services
{
    public class AssetProcesses
    {
        private static string constring = "Server=lochnagar.abertay.ac.uk;Database=sql2512576;User=sql2512576;Password=genius-remains-shark-ryan;";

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
                                asset.purchaseDate = reader.GetDateTime(6).ToString();
                                asset.textNotes = reader.GetString(7);

                                Employee employee = new Employee();
                                employee.Employeeid = reader.GetInt32(8);
                                employee.firstName = reader.GetString(9);
                                employee.lastName = reader.GetString(10);

                                asset.employeeInfo = employee;

                                assets.Add(asset);

                            } //end while
                        } // end using reader
                    } // end mySQL command
                } // end using connection
            } // end try

            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            } // end catch

            return assets;

        } // end displayALLAssets method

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
                                asset.purchaseDate = reader.GetDateTime(6).ToString();
                                asset.textNotes = reader.GetString(7);

                                return asset;

                            } // end if
                        } // end reader
                    } // end command
                } // end connection
            } //end try

            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
            } // end catch
            return null;
        } // end GetAssetById
    }
}
