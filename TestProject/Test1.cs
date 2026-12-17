using AssetTrackingSystem;
using AssetTrackingSystem.Models;
using AssetTrackingSystem.Services;
namespace TestProject

{
    [TestClass]
    public sealed class Test1
    {
        /// <summary>
        /// Verifies that an valid email does not triggers an error
        /// Should return false
        /// </summary>
        [TestMethod]
        public void ValidationRightEmail()
        {
            bool result = ValidationInput.emailValidation("rightemail@mail.com");
            Assert.IsFalse(result);
        }

        /// <summary>
        /// Verifies that an invalid email triggers an error (51 symbols)
        /// Should return true
        /// </summary>
        [TestMethod]
        public void ValidatinLong_51_symbolsEmail()
        {
            bool result = ValidationInput.emailValidation("lllllllllllllllllllllllllllllllllllllllllllllllllll@mail.com");
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Verifies that an valid email does not triggers an error (49 symbols)
        /// Should return false
        /// </summary>
        [TestMethod]
        public void ValidatinLong_49_symbolsEmail()
        {
            bool result = ValidationInput.emailValidation("rrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrr@mail.com");
            Assert.IsFalse(result);
        }

        /// <summary>
        /// Verifies that an invalid email triggers an error (missing @ symbol)
        /// Should return true
        /// </summary>
        [TestMethod]
        public void MissingAtSymbol()
        {
            bool result = ValidationInput.emailValidation("missing_at_symbol.com");
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Verifies that an invalid email triggers an error (missing dot)
        /// Should return true
        /// </summary>
        [TestMethod]
        public void MissingDotSymbol()
        {
            bool result = ValidationInput.emailValidation("rightemail@mailcom");
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Verifies that an invalid email triggers an error
        /// Should return true
        /// </summary>
        [TestMethod]
        public void ValidationSymbols()
        {
            bool result = ValidationInput.emailValidation("rig'?htemail@mail.com");
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Verifies that an valid email does not triggers an error
        /// Should return false
        /// </summary>
        [TestMethod]
        public void ValidationWith_symbolsEmail()
        {
            bool result = ValidationInput.emailValidation("right_email@mail.com");
            Assert.IsFalse(result);
        }

        /// <summary>
        /// Verifies that an invalid email triggers an error
        /// Should return true
        /// </summary>
        [TestMethod]
        public void ValidationWith_symbolOnEndl()
        {
            bool result = ValidationInput.emailValidation("wrong_email@mai_l.com");
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Verifies that valid entered name does not triggered an error
        /// Should return false
        /// </summary>
        [TestMethod]
        public void RightNameValidation()
        {
            bool result = ValidationInput.NameValidation("John");
            Assert.IsFalse(result);
        }

        /// <summary>
        /// Verifies that an invalid entered name triggered an error (contain _ symbol)
        /// Should return true
        /// </summary>
        [TestMethod]
        public void WrongNameValidation()
        {
            bool result = ValidationInput.NameValidation("Joh_");
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Verifies that an invalid entered name triggered an error (contain numbers)
        /// Should return true
        /// </summary>
        [TestMethod]
        public void NumberNameValidation()
        {
            bool result = ValidationInput.NameValidation("J12345");
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Verifies that an invalid entered name triggered an error (contain whitespace)
        /// Should return true
        /// </summary>
        [TestMethod]
        public void WhiteSpaceNameValidation()
        {
            bool result = ValidationInput.NameValidation("Joh  _");
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Verifies that an invalid entered name triggered an error (52 symbols)
        /// Should return true
        /// </summary>
        [TestMethod]
        public void LonggNameValidation()
        {
            bool result = ValidationInput.NameValidation("JohnJohnJohnJohnJohnJohnJohnJohnJohnJohnJohnJohnJohn");
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Verifies that an valid entered name does not triggered an error (48 symbols)
        /// Should return false
        /// </summary>
        [TestMethod]
        public void Long_NameValidation()
        {
            bool result = ValidationInput.NameValidation("JohnJohnJohnJohnJohnJohnJohnJohnJohnJohnJohnJohn");
            Assert.IsFalse(result);
        }

        /// <summary>
        /// Verifies that an valid does not triggered an error (symbol -)
        /// Should return false
        /// </summary>
        [TestMethod]
        public void RightValidation()
        {
            bool result = ValidationInput.AllValidation("tb-r");
            Assert.IsFalse(result);
        }

        /// <summary>
        /// Verifies that an valid does not triggered an error (49 symbols)
        /// Should return false
        /// </summary>
        [TestMethod]
        public void AllValidation0Validation()
        {
            bool result = ValidationInput.AllValidation("tbtreyuiojtbtreyuiojtbtreyuiojtbtreyuiojqwertyuit");
            Assert.IsFalse(result);
        }

        /// <summary>
        /// Verifies that an valid entered name does not triggered an error (contain - and numbers symbols)
        /// Should return false
        /// </summary>
        [TestMethod]
        public void AllFiledValidation()
        {
            bool result = ValidationInput.AllValidation("tb-4");
            Assert.IsFalse(result);
        }


        /// <summary>
        /// Verifies that an valid entered name does not triggered an error (contain -  and _ symbols)
        /// Should return false
        /// </summary>
        [TestMethod]
        public void AllFiled2Validation()
        {
            bool result = ValidationInput.AllValidation("tb-4_tb-5");
            Assert.IsFalse(result);
        }


        /// <summary>
        /// Verifies that an invalid input triggered an error (contain @ symbol)
        /// Should return true
        /// </summary>
        [TestMethod]
        public void AllFile32Validation()
        {
            bool result = ValidationInput.AllValidation("tb@4");
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Verifies that an invalid entered name triggered an error (52 symbols)
        /// Should return true
        /// </summary>
        [TestMethod]
        public void AllFiled4Validation()
        {
            bool result = ValidationInput.AllValidation("TBSDADwwwwTBSDADwwwwTBSDADwwwwTBSDADwwwwwertyuiokjhg");
            Assert.IsTrue(result);
        }


        /// <summary>
        /// Verifies that an valid entered ip address does not triggered an error
        /// Should return false
        /// </summary>
        [TestMethod]
        public void IPAddressValidation()
        {
            bool result = ValidationInput.IPValidation("192.168.1.1");
            Assert.IsFalse(result);
        }

        /// <summary>
        /// Verifies that an valid entered ip address does not triggered an error (15 symbols)
        /// Should return false
        /// </summary>
        [TestMethod]
        public void IPAddress0Validation()
        {
            bool result = ValidationInput.IPValidation("192.168.1.1.1.1");
            Assert.IsFalse(result);
        }

        /// <summary>
        /// Verifies that an invalid entered ip address triggered an error (letters)
        /// Should return true
        /// </summary>
        [TestMethod]
        public void IPAddress1Validation()
        {
            bool result = ValidationInput.IPValidation("192.IP");
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Verifies that an invalid entered ip address triggered an error (letters only)
        /// Should return true
        /// </summary>
        [TestMethod]
        public void IPAddress2Validation()
        {
            bool result = ValidationInput.IPValidation("rrIP");
            Assert.IsTrue(result);
        }


        /// <summary>
        /// Verifies that an invalid entered ip address triggered an error (letters and numbers)
        /// Should return true
        /// </summary>
        [TestMethod]
        public void IPAddress22Validation()
        {
            bool result = ValidationInput.IPValidation("192.rrIP");
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Verifies that an invalid entered ip address triggered an error (symbol -)
        /// Should return true
        /// </summary>
        [TestMethod]
        public void IPAddress3Validation()
        {
            bool result = ValidationInput.IPValidation("192-2-2");
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Verifies that an invalid entered ip address triggered an error (52 symbol )
        /// Should return true
        /// </summary>
        [TestMethod]
        public void IPAddress4Validation()
        {
            bool result = ValidationInput.IPValidation("192.192.54.192.192.54.192.192.54.192.192.54.192.192.54.192.192.54");
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Verifies that an invalid entered ip address triggered an error (16 symbol )
        /// Should return true
        /// </summary>
        [TestMethod]
        public void IPAddress5Validation()
        {
            bool result = ValidationInput.IPValidation("192.192.192.192.");
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Verifies that an invalid entered date triggered an error (DD-MM-YYYY)
        /// Should return true
        /// </summary>
        [TestMethod]
        public void Date_Validation()
        {
            bool result = ValidationInput.DateValidation("12-12-2025");
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Verifies that an invalid entered date triggered an error (MM-DD-YYYY)
        /// Should return true
        /// </summary>
        [TestMethod]
        public void Date1_Validation()
        {
            bool result = ValidationInput.DateValidation("12-12-2025");
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Verifies that an invalid entered date triggered an error (YYYY/MM/DD)
        /// Should return true
        /// </summary>
        [TestMethod]
        public void Date2_Validation()
        {
            bool result = ValidationInput.DateValidation("1026/12/12");
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Verifies that an invalid entered date triggered an error (RRttww)
        /// Should return true
        /// </summary>
        [TestMethod]
        public void Date3_Validation()
        {
            bool result = ValidationInput.DateValidation("RRttww");
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Verifies that an valid entered date does not triggered an error (right format)
        /// Should return false
        /// </summary>
        [TestMethod]
        public void Date4_Validation()
        {
            bool result = ValidationInput.DateValidation("2026-12-12");
            Assert.IsFalse(result);
        }


        [TestMethod]
        public void DepartmentCheck()
        {
            string result = LoginProcess.LoginCheck("sam@gg.com" ,"sa");
            Assert.AreEqual(result, "Current user not exists");
        }


        [TestMethod]
        public void DepartmentCheck1()
        {
            string result = LoginProcess.LoginCheck("admin@exaple.com", "Password-1");
            Assert.AreEqual(result, "Current user not exists");
        }
    }
}
