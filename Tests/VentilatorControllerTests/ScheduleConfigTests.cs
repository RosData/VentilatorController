using nanoFramework.Json;
using nanoFramework.TestFramework;
using System;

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
            ScheduleConfig actual = ScheduleConfig.GetFromJson(actualJson);

            // Assert
            Assert.AreEqual(expected.AlwaysRunning, actual.AlwaysRunning);
            Assert.AreEqual(expected.MainSwitchOnOff, actual.MainSwitchOnOff);
            Assert.AreEqual(expected.RunFrom, actual.RunFrom);
            Assert.AreEqual(expected.RunTo, actual.RunTo);
            Assert.AreEqual(expected.RunningTime, actual.RunningTime);
            Assert.AreEqual(expected.WaitingTime, actual.WaitingTime);
        }

        private ScheduleConfig CreateScheduleConfig()
        {

            return new ScheduleConfig
            {
                AlwaysRunning = true,
                MainSwitchOnOff = true,
                RunFrom = new System.DateTime(2000, 3, 8, 8, 15, 0),
                RunTo = new System.DateTime(2001, 10, 14, 22, 30, 0),
                RunningTime = TimeSpan.FromMinutes(50),
                WaitingTime = TimeSpan.FromMinutes(10),
            };
        }


        internal class ScheduleConfig
        {
            /// <summary>
            /// When true -> run according conditions, false -> Off
            /// </summary>
            public bool MainSwitchOnOff { get; set; } = false;

            /// <summary>
            /// When trrue ignore the scheduling and run
            /// </summary>
            public bool AlwaysRunning { get; set; } = false;

            public DateTime RunFrom { get; set; }

            public DateTime RunTo { get; set; }

            public TimeSpan RunningTime { get; set; }

            // each hour, minute etc
            public TimeSpan WaitingTime { get; set; }

            public string SaveToJson()
            {                
               return JsonConvert.SerializeObject(this);
            }

            public static ScheduleConfig GetFromJson(string json)
            {
                return (ScheduleConfig)JsonConvert.DeserializeObject(json, typeof(ScheduleConfig));
            }
        }

    }
}
