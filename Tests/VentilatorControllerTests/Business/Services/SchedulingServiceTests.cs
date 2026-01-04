using nanoFramework.TestFramework;
using System;
using System.Diagnostics;
using VentilatorController.Business.Configurations;
using VentilatorController.Business.Services;

namespace VentilatorControllerTests.Business.Services
{
    [TestClass]
    public class SchedulingServiceTests
    {       
        // must be all static, otherwise null exception
        private static TimerServiceMock timerServiceMock;
        private static AppConfigurationServiceMock appConfigurationServiceMock;
        private static ScheduleConfig scheduleConfigMock;

        private static SchedulingService testee;
        

        [Setup]
        public void RunSetup()
        {
            Debug.WriteLine("Setup");
            scheduleConfigMock = new ScheduleConfig()
            {
                AlwaysRunning = false,
                MainSwitchOnOff = true,
                RunFrom = new DateTime(2000, 1, 1, 9, 0, 0),
                RunTo = new DateTime(2000, 1, 1, 20, 0, 0),
                RunningTime = TimeSpan.FromMinutes(10),
                WaitingTime = TimeSpan.FromMinutes(30),
            };

            appConfigurationServiceMock = new AppConfigurationServiceMock(scheduleConfigMock);
            timerServiceMock = new TimerServiceMock();

            DateTime now = scheduleConfigMock.RunFrom.AddMinutes(10);
            timerServiceMock.SetTime(now);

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
        public void IsRunning_when_Start_test()
        {               
            // Act
            testee.Start();
            bool result = testee.IsRunning();
           
            // Assert
            Assert.IsTrue(result);            
        }

        [TestMethod]
        public void IsRunning_when_Wait_test()
        {
            testee.Wait();
            bool result = testee.IsRunning();

            Assert.IsFalse(result);
        }              
        

        [TestMethod]
        [DataRow("10:20", true, true)]
        [DataRow("8:20", true, false)] //now is too early
        [DataRow("22:20", true, false)] //now is after timeRunTo

        [DataRow("10:20", false, false)] //ad1 but mainSwitchOnOff false -> NOT to start
        public void IsToStart_test(string timeNow, bool mainSwitchOnOff, bool shouldMatch)
        {
            //Arrange
            string timeRunFrom = "9:00";
            string timeRunTo = "22:20";
            scheduleConfigMock.RunFrom = GetDateTimeForTime(timeRunFrom);
            scheduleConfigMock.RunTo = GetDateTimeForTime(timeRunTo);

            scheduleConfigMock.MainSwitchOnOff = mainSwitchOnOff;
            scheduleConfigMock.AlwaysRunning = false;

            // mock timer
            MockTimerServiceTime(GetDateTimeForTime(timeNow));

            // Act
            bool result = testee.IsToStart();

            // Assert
            Assert.AreEqual(shouldMatch, result, $"timeRunFrom:{timeRunFrom} forNow:{timeNow} should be:{shouldMatch}");
        }

        
        [TestMethod]
        [DataRow(4, true, false)] // less running than config time -> should NOT stop
        [DataRow(6, true, true)] // running one minute over config time -> should stop

        [DataRow(4, false, true)] // ad1 but mainSwitchOnOff false -> should stop        
        public void IsToStop_test(int addMinutes, bool mainSwitchOnOff, bool shouldMatch)
        {            
            MockTimerServiceTime(scheduleConfigMock.RunTo.AddMinutes(-20));            

            // Arrange
            int runningTimeMinutes = 5;
            scheduleConfigMock.RunningTime = TimeSpan.FromMinutes(runningTimeMinutes);
            DateTime now = timerServiceMock.GetLocalTime();

            scheduleConfigMock.MainSwitchOnOff = mainSwitchOnOff;

            // start timer
            testee.Start();

            //simulate elasped running       
            MockTimerServiceTime(now.AddMinutes(addMinutes));

            // Act
            bool result = testee.IsToStop();

            // Assert
            Assert.AreEqual(shouldMatch, result, $"For running:{runningTimeMinutes}min and elapsed:{addMinutes}min must match:{shouldMatch}");            
        }

        [TestMethod]       
        public void IsToStop_when_now_after_runTo_test()
        {
            // Arrange            
            int runningTimeMinutes = 5;
            scheduleConfigMock.RunningTime = TimeSpan.FromMinutes(runningTimeMinutes);

            //set now
            DateTime now = scheduleConfigMock.RunTo.AddMinutes(-2);
            MockTimerServiceTime(now);

            // start timer
            testee.Start();

            //simulate elasped running time one minute after runTo 
            MockTimerServiceTime(now.AddMinutes(3));            

            // Act
            bool result = testee.IsToStop();

            // Assert
            Assert.IsTrue(result, $"For running one minute after time:{scheduleConfigMock.RunTo} must be true.");
        }
       

        [TestMethod]
        [DataRow(20)]
        [DataRow(6)]
        public void Wait_test(int addMinutes)
        {            
            //set now
            DateTime now = scheduleConfigMock.RunFrom.AddMinutes(addMinutes);
            MockTimerServiceTime(now);

            // Act            
            testee.Wait();

            //Wait should set the start time     
            DateTime startedTime = testee.GetWaitingStartedTime();
            bool isRunning = testee.IsRunning();

            // Assert
            Assert.AreEqual(now, startedTime, $"Now and started time must match.");
            Assert.IsFalse(isRunning);
        }

        [TestMethod]
        public void Refresh_test()
        {
            // Arrange
            appConfigurationServiceMock.CallMethodCounter = 0;

            // Act
            testee.Refresh();

            // Assert
            Assert.IsFalse(testee.IsRunning());
            Assert.AreEqual(DateTime.MinValue, testee.GetRunningStartedTime());
            Assert.AreEqual(DateTime.MinValue, testee.GetWaitingStartedTime());
            Assert.AreEqual(1, appConfigurationServiceMock.CallMethodCounter);
        }

        [TestMethod]
        public void AlwaysRunning_true_never_stop_test()
        {
            scheduleConfigMock.MainSwitchOnOff = true;
            scheduleConfigMock.AlwaysRunning = true;

            // Act
            bool resultStop = testee.IsToStop();
            bool resultStart = testee.IsToStart();

            // Assert
            Assert.IsFalse(resultStop);
            Assert.IsTrue(resultStart);
        }

        private DateTime GetDateTimeForTime(string timestring)
        {
            string[] parts = timestring.Split(':');
            int hours = int.Parse(parts[0]);
            int minutes = int.Parse(parts[1]);

            return new DateTime(2000, 1, 1, hours, minutes, 0);
        }
        
        private void MockTimerServiceTime(DateTime now)
        {
            timerServiceMock.SetTime(now);
        }

        class AppConfigurationServiceMock : IAppConfigurationService
        {
            public int CallMethodCounter { get; set; } = 0;

            private ScheduleConfig scheduleConfig;

            public AppConfigurationServiceMock(ScheduleConfig scheduleConfig)
            {
                this.scheduleConfig = scheduleConfig;
            }

            public ScheduleConfig GetScheduleConfig()
            {
                CallMethodCounter++;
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
                dateTime = time;
            }
        }
    }
}
