using nanoFramework.TestFramework;
using System;
using System.Collections;
using System.Text;
using VentilatorController.Web.Helpers;

namespace VentilatorControllerTests.Web.Helpers
{
    [TestClass]
    public class CustomHtmlHelperTests
    {
        [TestMethod]
        public void FormatTime_Test()
        {
            // Arrange
            DateTime dt_08 = new DateTime(2025, 4, 1, 8, 20, 0);
            string expected_08 = "08:20";

            DateTime dt_18 = new DateTime(2025, 12, 1, 18, 30, 0);
            string expected_18 = "18:30";

            // Act
            string actual_08 = CustomHtmlHelper.FormatTime(dt_08);
            string actual_18 = CustomHtmlHelper.FormatTime(dt_18);

            Assert.AreEqual(expected_08, actual_08);
            Assert.AreEqual(expected_18, actual_18);
        }

        [TestMethod]
        public void FormatChecked_Test()
        {
            // Arrange
            bool checkedTrue = true;
            string expectedCheckedTrue = "checked";

            bool checkedFalse = false;
            string expectedCheckedFalse = "";


            // Act
            string actual_true = CustomHtmlHelper.FormatChecked(checkedTrue);
            string actual_false = CustomHtmlHelper.FormatChecked(checkedFalse);

            Assert.AreEqual(expectedCheckedTrue, actual_true);
            Assert.AreEqual(expectedCheckedFalse, actual_false);
        }        
    }
}
