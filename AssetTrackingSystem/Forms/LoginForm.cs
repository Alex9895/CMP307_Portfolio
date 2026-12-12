/*
 * Project: Asset Tracking System
 * 
 * This is the LoginForm
 *
 * Author: Aleksandrs Doroscenko.
 * Student number: 2512576
 * 
 * References:  https://www.youtube.com/watch?v=JgdPrbgHVoE
 * 
 *              https://stackoverflow.com/questions/5548746/c-sharp-open-a-new-form-then-close-the-current-form
 *              
 *              https://stackoverflow.com/questions/8185747/how-can-i-unmask-password-text-box-and-mask-it-back-to-password 
 *
 * Created: 16/11/2026
 */

using AssetTrackingSystem.Services;
using MySql.Data.MySqlClient;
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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            tbPassword.PasswordChar = '*';
        }
        private static string constring = "Server=lochnagar.abertay.ac.uk;Database=sql2512576;User=sql2512576;Password=genius-remains-shark-ryan;";
        private void btnLogin_Click(object sender, EventArgs e)
        {

            try
            {
                using (MySqlConnection connection = new MySqlConnection(constring))
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(Sql_commands.getLogin, connection))
                    {
                        command.Parameters.AddWithValue("@username", tbUserName.Text);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string hash = reader.GetString("password_hash").Trim();

                                if (BCrypt.Net.BCrypt.Verify(tbPassword.Text, hash))
                                {
                                    MainForm form = new MainForm();
                                    form.Show();
                                    this.Hide();
                                    return;
                                }
                            }
                            
                                lblMessage.Text = "Your username or password is incorrect";
                                lblMessage.ForeColor = System.Drawing.Color.Salmon;
                        }
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Database error: ");
            } 
        }     

        /// <summary>
        ///  Show or hides the password typed in the password text box.
        /// </summary>
        /// <param name="sender">The checkbox that raised the event</param>
        /// <param name="e">Event data for the CheckedChanged event</param>
        private void checkBoxShow_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxShow.Checked)
            {
                tbPassword.PasswordChar = '\0';
                checkBoxShow.Text = "Hide password";
            }
            else
            {
                tbPassword.PasswordChar = '*';
                checkBoxShow.Text = "Show password";
            }

        }
    
    }
}
