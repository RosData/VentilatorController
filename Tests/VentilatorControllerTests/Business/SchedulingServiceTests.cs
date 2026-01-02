using nanoFramework.TestFramework;
using System;
using System.Diagnostics;
using System.Text;
using VentilatorController.Business.Configurations;
using VentilatorController.Business.Services;

namespace VentilatorControllerTests.Business
{
    [TestClass]
    public class SchedulingServiceTests
    {
        private IAppConfigurationService appConfigurationService;
        ITimeService timeService;

        // must be all static, otherwise null exception
        private static TimerServiceMock timerServiceMock;
        private static AppConfigurationServiceMock appConfigurationServiceMock;

        private static ScheduleConfig scheduleConfig;

        private static SchedulingService testee;
        

        [Setup]
        public void RunSetup()
        {
            Debug.WriteLine("Setup");
            SchedulingServiceTests.scheduleConfig = new ScheduleConfig()
            {
                AlwaysRunning = false,
                MainSwitchOnOff = true,
                RunFrom = new DateTime(2000, 1, 1, 9, 0, 0),
                RunTo = new DateTime(2000, 1, 1, 20, 0, 0),
                RunningTime = TimeSpan.FromMinutes(10),
                WaitingTime = TimeSpan.FromMinutes(30),
            };

            appConfigurationServiceMock = new AppConfigurationServiceMock(scheduleConfig);
            timerServiceMock = new TimerServiceMock();

            testee = new SchedulingService(appConfigurationServiceMock, timerServiceMock);
        }

        [TestMethod]
        public void ParseNowButTimeFromSource_test()
        {
            DateTime now = new DateTime(2025, 4, 10, 13, 25, 0);
            DateTime timeSource = new DateTime(2000, 1, 1, 15, 35, 0);
            int expectedHH = 15;
            int expectedmm = 35;

            //Act
            DateTime result = testee.ParseNowButTimeFromSource(now, timeSource);

            //Assert
            Assert.AreEqual(expectedHH, result.Hour);
            Assert.AreEqual(expectedmm, result.Minute);
            //preserved date
            Assert.AreEqual(now.Year, result.Year);
            Assert.AreEqual(now.Month, result.Month);
            Assert.AreEqual(now.Day, result.Day);
        }

        [TestMethod]
        public void Start_IsRunning_true_test()
        {            
            testee.Start();
            bool result = testee.IsRunning();

            Assert.IsTrue(result);            
        }

        [TestMethod]
        public void Wait_IsRunning_false_test()
        {
            testee.Wait();
            bool result = testee.IsRunning();

            Assert.IsFalse(result);
        }              
        

        [TestMethod]
        [DataRow("10:20",  "9:00", "22:20", true)]
        [DataRow("8:20",  "9:00", "22:20", false)] //now too early
        [DataRow("22:20", "9:00", "22:20", false)] //now after timeRunTo
        public void IsToStart_test(string timeNow, string timeRunFrom, string timeRunTo, bool shouldMatch)
        {
            //Arrange
            scheduleConfig.RunFrom = GetDateTimeForTime(timeRunFrom);

            DateTime currentTime = GetDateTimeForTime(timeNow);
            timerServiceMock.SetTime(currentTime);

            // Act
            bool result = testee.IsToStart();

            // Assert
            Assert.AreEqual(shouldMatch, result, $"timeRunFrom:{timeRunFrom} forNow:{timeNow} should be:{shouldMatch}");
        }

        
        [TestMethod]
        [DataRow(4, false)] // less running than config time -> should NOT stop
        [DataRow(6, true)] // running one minute over config time -> should stop
        public void IsToStop_test(int addMinutes, bool shouldMatch)
        {
            // Arrange
            int runningTimeMinutes = 5;
            SchedulingServiceTests.scheduleConfig.RunningTime = TimeSpan.FromMinutes(runningTimeMinutes);
            DateTime now = timerServiceMock.GetLocalTime();
            // start timer
            testee.Start();

            //simulate elasped running       
            DateTime nowNew = now.AddMinutes(addMinutes);
            timerServiceMock.SetTime(nowNew);

            // Act
            bool result = testee.IsToStop();

            // Assert
            Assert.AreEqual(shouldMatch, result, $"For running:{runningTimeMinutes}min and elapsed:{addMinutes}min must match:{shouldMatch}");
        }

        private DateTime GetDateTimeForTime(string timestring)
        {
            string[] parts = timestring.Split(':');
            int hours = int.Parse(parts[0]);
            int minutes = int.Parse(parts[1]);

            return new DateTime(2000, 1, 1, hours, minutes, 0);
        }


        class AppConfigurationServiceMock : IAppConfigurationService
        {
            private ScheduleConfig scheduleConfig;

            public AppConfigurationServiceMock(ScheduleConfig scheduleConfig)
            {
                this.scheduleConfig = scheduleConfig;
            }

            public ScheduleConfig GetScheduleConfig()
            {
                return scheduleConfig;
            }

            public VentilatorRunnerConfig GetVentilatorRunnerConfig()
            {
                throw new NotImplementedException();
            }

            public void SaveScheduleConfig(ScheduleConfig config)
            {
                throw new NotImplementedException();
            }
        }

        class TimerServiceMock : ITimeService
        {
            DateTime dateTime;

            public DateTime GetLocalTime()
            {
                return dateTime;
            }

            public void SetTime(DateTime time)
            {
                this.dateTime = time;
            }
        }
    }
}
