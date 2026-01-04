using System;
using System.Net;
using System.Net.Sockets;

namespace VentilatorController.Business.Services
{
    public class NetworkTimeService : INetworkTimeService
    {                
        /// <summary>
        /// Seznam: //https://www.cesnet.cz/sluzby/casove-sluzby/
        /// </summary>
        //string ntpServer = "tik.cesnet.cz"; // NTP server
        string ntpServer = "ntp.nic.cz";

        public DateTime GetUtcDateTime()
        {         
            return GetNetworkTimeInternal(ntpServer);            
        }

        static DateTime GetNetworkTimeInternal(string ntpServer)
        {
            const int ntpPort = 123;
            const int ntpDataLength = 48; // Velikost zprávy
            const int timeOffset = 40; // Ofset času v odpovědi            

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

            return networkDateTime;           
        }        
    }
}
