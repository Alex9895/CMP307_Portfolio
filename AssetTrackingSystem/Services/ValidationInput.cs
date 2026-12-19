/*
 * Project: Asset Tracking System
 * 
 * This is the ValidationInput class, that contains functions to validating user inputs
 * 
 *
 * Author: Aleksandrs Doroscenko.
 * Student number: 2512576
 * Created: 16/12/2026
 * 
 * Reference: https://www.youtube.com/watch?v=M1RrBtH5zCY
 *            https://stackoverflow.com/questions/371987/how-to-validate-a-datetime-in-c
 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace AssetTrackingSystem.Services
{

    /// <summary>
    /// Class that containing the user input validation functions
    /// </summary>
    public class ValidationInput
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="email">Validates user's email
        /// Checks that input is not empty, not longer that 50 characters and validating for symbols</param>
        /// <returns>True or False</returns>
        public static  bool emailValidation(string email)
        {
          bool isValid = false;

            if (string.IsNullOrWhiteSpace(email) || email.Length > 50 || !Regex.IsMatch(email, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
            {
                isValid = true;
            }
            return isValid;
        }

        /// <summary>
        /// Validates user's first or Last Name
        /// Checks that input is not empty, not longer that 50 characters and contains A-z
        /// </summary>
        /// <param name="name">The name entered by user</param>
        /// <returns>True or False</returns>
        public static bool NameValidation(string name)
        {
            bool isValid = false;

            if (string.IsNullOrWhiteSpace(name) || name.Length > 50 || !Regex.IsMatch(name, @"^[a-zA-Z]+$"))
            {
                isValid = true;
            }
            return isValid;
        }

        /// <summary>
        /// Validates inputs fields in type, model, version, system name, manufacturer
        /// Checks that input is not empty, not longer that 50 characters and contains only A-z, numbers, - , and_
        /// </summary>
        /// <param name="info">The input value to validate</param>
        /// <returns>True or False</returns>
        public static bool AllValidation(string info)
        {
            bool isValid = false;

            if (string.IsNullOrWhiteSpace(info) || info.Length > 50 || !Regex.IsMatch(info, @"^[a-zA-Z0-9_.\- ]+$"))
            {
                isValid = true;
            }
            return isValid;
        }

        /// <summary>
        /// Validates ip input field. Check that input is not empty and contains only 0-9 and .
        /// </summary>
        /// <param name="ip">The ip address entered by user</param>
        /// <returns>True or False</returns>
        public static bool IPValidation(string ip)
        {
            bool isValid = false;

            if (string.IsNullOrWhiteSpace(ip) || ip.Length > 15 || !Regex.IsMatch(ip, @"^[0-9.]+$"))
            {
                isValid = true;
            }
            return isValid;
        }

        /// <summary>
        /// Validates the date format and checks whether the date is valid
        /// </summary>
        /// <param name="date">The date entered by user</param>
        /// <returns>True or False</returns>
        public static bool DateValidation(string date)
        {
            bool isValid = false;

            if (!string.IsNullOrWhiteSpace(date) && !DateTime.TryParseExact(date, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out _))
            {
                isValid = true;
            }
            return isValid;
        }

    }
}
