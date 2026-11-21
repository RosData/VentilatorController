using nanoFramework.Json;
using nanoFramework.TestFramework;
using System;
using VentilatorController.Business.Configurations;

namespace VentilatorControllerTests
{
    [TestClass]
    public class ScheduleConfigTests
    {
        [TestMethod]
        public void SaveLoadJsonTest()
        {
            // Arrange
            var expected = CreateScheduleConfig();

            // Act
            string actualJson = expected.SaveToJson();
            ScheduleConfiguration actual = ScheduleConfiguration.GetFromJson(actualJson);

            // Assert
            Assert.AreEqual(expected.AlwaysRunning, actual.AlwaysRunning);
            Assert.AreEqual(expected.MainSwitchOn, actual.MainSwitchOn);
            Assert.AreEqual(expected.RunFrom, actual.RunFrom);
            Assert.AreEqual(expected.RunTo, actual.RunTo);
            Assert.AreEqual(expected.RunningTime, actual.RunningTime);
            Assert.AreEqual(expected.WaitingTime, actual.WaitingTime);
        }

        private ScheduleConfiguration CreateScheduleConfig()
        {

            return new ScheduleConfiguration
            {
                AlwaysRunning = true,
                MainSwitchOn = true,
                RunFrom = new System.DateTime(2000, 3, 8, 8, 15, 0),
                RunTo = new System.DateTime(2001, 10, 14, 22, 30, 0),
                RunningTime = TimeSpan.FromMinutes(50),
                WaitingTime = TimeSpan.FromMinutes(10),
            };
        }        
    }
}
