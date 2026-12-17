using AssetTrackingSystem.Forms;
using AssetTrackingSystem.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetTrackingSystem.Services
{
    public class LoginProcess
    {

        public static string LoginCheck(string user_email, string user_password)
        {
            try
            {
                using (MySqlConnection connection = DatabaseConnection.Connection())
                {
                    using (MySqlCommand command = new MySqlCommand(Sql_commands.GetLogin, connection))
                    { 
                        command.Parameters.AddWithValue("@email", user_email);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string hash = reader.GetString("password_hash").Trim();

                                if (BCrypt.Net.BCrypt.Verify(user_password, hash))
                                {
                                    Employee cur_em = new Employee();
                                    cur_em.Employeeid = reader.GetInt32("employee_id");
                                    cur_em.firstName = reader.GetString("name");
                                    cur_em.lastName = reader.GetString("lastName");
                                    cur_em.email = reader.GetString("email");

                                    Department dep = new Department();
                                    dep.Id = reader.GetInt32("department_id");
                                    dep.Name = reader.GetString("department_name");

                                    cur_em.departmentInfo = dep;

                                    Login.CurrentEmployee = cur_em;

                                    if (dep.Id == 5)
                                    {
                                        // IT department User
                                        return "IT";
                                    }
                                    else
                                    {
                                        // Normal user
                                        return "User";
                                    }
                                }
                                else 
                                {
                                    // Incorrect details
                                    return "Your username or password is incorrect";
                                }


                            }
                            else 
                            {
                                // No records
                                return "Current user not exists";
                            }


                        } // MySqlDataReader
                    } // end MySqlCommand
                } // end MySqlConnection
            } // end try block

            catch (Exception ex)
            {
                Console.WriteLine("Database connection error.: " + ex.ToString());
                return "Database connection error. Please contact the IT !!!";
            } // end catch block

        } // end method

    }
}
