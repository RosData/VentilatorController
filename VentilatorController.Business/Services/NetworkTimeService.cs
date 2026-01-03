using nanoFramework.Runtime.Native;
using System;
using System.Net;
using System.Net.Sockets;

namespace VentilatorController.Business.Services
{
    public class NetworkTimeService : ITimeService
    {
        private const int WINTER_TIME_OFFSET_HOURS = 1;
        private const int SUMMER_TIME_OFFSET_HOURS = 2;
        private static int SUMMER_MONTH_START = 3;
        private static int SUMMER_DAY_START = 29;

        private static int SUMMER_MONTH_END = 10;
        private static int SUMMER_DAY_END = 26;

        private bool systemTimeSet = false;

        /// <summary>
        /// Seznam: //https://www.cesnet.cz/sluzby/casove-sluzby/
        /// </summary>
        //string ntpServer = "tik.cesnet.cz"; // NTP server
        string ntpServer = "ntp.nic.cz";

        public DateTime GetLocalTime()
        {                        
            if (!systemTimeSet) {
                var current = GetNetworkTimeInternal(ntpServer);
                Rtc.SetSystemTime(current);
                systemTimeSet = true;
            }
            
            System.Diagnostics.Debug.WriteLine(DateTime.UtcNow.ToString());           

            return DateTime.UtcNow;
        }

        static DateTime GetNetworkTimeInternal(string ntpServer)
        {
            const int ntpPort = 123;
            const int ntpDataLength = 48; // Velikost zprávy
            const int timeOffset = 40; // Ofset času v odpovědi
            const ulong unixEpoch = 2208988800UL; // Posun mezi 1.1.1900 a 1.1.1970

            byte[] ntpData = new byte[ntpDataLength];

            // Nastavení NTP požadavku
            ntpData[0] = 0x1B; // Nastavení LI, VN, a Mode na "Client"

            // Připojení k NTP serveru
            using (UdpClient udpClient = new UdpClient())
            {
                udpClient.Connect(ntpServer, ntpPort);
                udpClient.Send(ntpData, offset: 0, ntpData.Length);

                // Přijetí odpovědi
                IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, ntpPort);
                udpClient.Receive(ntpData, ref remoteEndPoint);
            }

            // Extrakce času z odpovědi
            ulong intPart = (ulong)ntpData[timeOffset] << 24 |
                            (ulong)ntpData[timeOffset + 1] << 16 |
                            (ulong)ntpData[timeOffset + 2] << 8 |
                            ntpData[timeOffset + 3];

            ulong fracPart = (ulong)ntpData[timeOffset + 4] << 24 |
                             (ulong)ntpData[timeOffset + 5] << 16 |
                             (ulong)ntpData[timeOffset + 6] << 8 |
                             ntpData[timeOffset + 7];

            // Převod na DateTime
            ulong milliseconds = (intPart * 1000) + ((fracPart * 1000) / 0x100000000);
            DateTime networkDateTime = new DateTime(1900, 1, 1).AddMilliseconds((long)milliseconds);

            //return networkDateTime.ToLocalTime();
            return ToLocalTime(networkDateTime);
        }        

        private static DateTime ToLocalTime(DateTime utcTime)
        {
            int timeOffset;

            int month = utcTime.Month;
            int day = utcTime.Day;

            DateTime summerTimeStart = new DateTime(utcTime.Year, SUMMER_MONTH_START, SUMMER_DAY_START);
            DateTime summerTimeEnd = new DateTime(utcTime.Year, SUMMER_MONTH_END, SUMMER_DAY_END);

            if (utcTime >= summerTimeStart && utcTime <= summerTimeEnd) {
                timeOffset = SUMMER_TIME_OFFSET_HOURS;
            }
            else
            {
                timeOffset = WINTER_TIME_OFFSET_HOURS;
            }


            return ToLocalTime(utcTime, timeOffset);
        }

        private static DateTime ToLocalTime(DateTime utcTime, int offsetHours)
        {
            // Create a TimeSpan for the offset
            TimeSpan offset = new TimeSpan(offsetHours, minutes: 0, 0);

            // Add the offset to UTC time
            return utcTime.Add(offset);
        }
    }
}
