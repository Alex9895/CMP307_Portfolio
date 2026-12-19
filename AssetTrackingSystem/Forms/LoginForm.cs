/*
 * Project: Asset Tracking System
 * 
 * This is the LoginForm that provide an interface for users to interact with the system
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

using AssetTrackingSystem.Models;
using AssetTrackingSystem.Services;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Common;
using Org.BouncyCastle.Pqc.Crypto.Lms;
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

        /// <summary>
        /// Handles the login button click event.
        /// It validates and checks info entered by user  using the LoginProcesses class.
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The event</param>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (ValidationInput.emailValidation(tbUserName.Text))
            {
                MessageBox.Show("Invalid format", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
           
                string result = LoginProcess.LoginCheck(tbUserName.Text, tbPassword.Text);

            if (result == "IT")
            {
                MainForm form = new MainForm();
                form.Show();
                this.Hide();
            }
            else if (result == "User")
            {
                UserForm Userform = new UserForm();
                Userform.Show();
                this.Hide();
            }
            else 
            {
                lblMessage.Text = result;
                lblMessage.ForeColor = System.Drawing.Color.Salmon;
            }

        }     

        /// <summary>
        ///  Shows or hides the password typed in the password text box.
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
