using AssetTrackingSystem;
using AssetTrackingSystem.Models;
using AssetTrackingSystem.Services;
namespace TestProject

{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void ValidationRightEmail()
        {
            bool result = ValidationInput.emailValidation("rightemail@mail.com");
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void ValidatinLong_51_symbolsEmail()
        {
            bool result = ValidationInput.emailValidation("lllllllllllllllllllllllllllllllllllllllllllllllllll@mail.com");
            Assert.IsTrue(result);
        }
        public void ValidatinLong_49_symbolsEmail()
        {
            bool result = ValidationInput.emailValidation("rrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrr@mail.com");
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void MissingAtSymbol()
        {
            bool result = ValidationInput.emailValidation("missing_at_symbol.com");
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void MissingDotSymbol()
        {
            bool result = ValidationInput.emailValidation("rightemail@mailcom");
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ValidationSymbols()
        {
            bool result = ValidationInput.emailValidation("rig'?htemail@mail.com");
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ValidationWith_symbolsEmail()
        {
            bool result = ValidationInput.emailValidation("right_email@mail.com");
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void ValidationWith_symbolOnEndl()
        {
            bool result = ValidationInput.emailValidation("wrong_email@mai_l.com");
            Assert.IsTrue(result);
        }
    }
}
