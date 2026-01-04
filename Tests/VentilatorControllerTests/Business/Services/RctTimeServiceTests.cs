using nanoFramework.TestFramework;
using System;
using System.Text;
using System.Threading;
using VentilatorController.Business.Services;
using VentilatorController.Business.Utils;

namespace VentilatorControllerTests.Business.Services
{
    [TestClass]
    public class RctTimeServiceTests
    {
        private static IRtcTimeTicker rtcTimeTicker;
        private static int RtcTimeTickerGetSystemTimeCounter = 0;
        private static int RtcTimeTickerSetSystemTimeCounter = 0;

        private static INetworkTimeService networkTimeService;

        private static RctTimeService ctTimeService;        

        [Setup]
        public void RunSetup()
        {
            rtcTimeTicker = new RtcTimeTicker();
            //ctTimeService = new RctTimeService(rtcTimeTicker);
            //if (staticCallerThread == null)
            //{
            //    // ThreadStart delegate.
            //    staticCallerThread = new Thread(
            //        new ThreadStart(RunTimeService));

            //    // Start the thread.
            //    staticCallerThread.Start();
            //}
        }

        [TestMethod]
        public void GetLocalTime_test()
        {
            Assert.IsTrue(true);
        }


        class RtcTimeTickerMock : IRtcTimeTicker
        {
            public DateTime GetSystemTime()
            {
                throw new NotImplementedException();
            }

            public void SetSystemTime(DateTime time)
            {
                throw new NotImplementedException();
            }
        }
    }
}
