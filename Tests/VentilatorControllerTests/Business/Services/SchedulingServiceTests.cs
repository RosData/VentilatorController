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
        private static SchedulingService testee;
        

        [Setup]
        public void RunSetup()
        {
            
        }        

        [TestMethod]
        public void IsRunning_when_Start_test()
        {               
            //// Act
            //testee.Start();
            //bool result = testee.IsRunning();
           
            //// Assert
            //Assert.IsTrue(result);            
        }
    }
}
