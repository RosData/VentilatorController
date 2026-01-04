using nanoFramework.TestFramework;
using System;
using System.Diagnostics;
using System.Text;
using System.Threading;
using VentilatorController.Business.Utils;

namespace VentilatorControllerTests.Business.Utils
{
    [TestClass]
    public class RtcTimerTests
    {
        [Setup]
        public void Setup()
        {

        }

        [Cleanup]
        public void Cleanup()
        {
            RtcTimer.Stop();
        }

        [TestMethod]
        public void GetSystemTime_when_not_set_test()
        {
            // Arrange
            DateTime startTime = RtcTimer.GetSystemTime();

            // Act
            DateTime actualTime = RtcTimer.GetSystemTime();

            // Arrange
            Assert.AreEqual(startTime, actualTime);
        }

        //[TestMethod]
        //public void GetSystemTime_when_set_test()
        //{
        //    // Arrange
        //    DateTime startTime = RtcTimer.GetSystemTime();
        //    // RtcTimer works in 1s tick so give him the time
        //    TimeSpan expectedTimeSpan = TimeSpan.FromSeconds(1200);

        //    // Act
        //    RtcTimer.SetSystemTime(startTime);
        //    Thread.Sleep(expectedTimeSpan);
        //    DateTime actualTime = RtcTimer.GetSystemTime();

        //    // Arrange
        //    TimeSpan actualSpan = actualTime - startTime;
        //    Assert.AreEqual(actualSpan, expectedTimeSpan);
        //}
              
    }
}
