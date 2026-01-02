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
            scheduleConfig = new ScheduleConfig()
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
