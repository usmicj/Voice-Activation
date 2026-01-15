using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoiceControl_Lib_VKCP;
using System.Net.Sockets; // for udp

namespace VoiceControlTest
{
    class Program
    {
        public static VoiceControl_VKCP m_VoiceController;
        public static UdpClient m_udp = new UdpClient();
        static int portnum = 30331;
        static void Main(string[] args)
        {

            m_VoiceController = new VoiceControl_VKCP();
            m_VoiceController.VoiceRecognized += new VoiceControl_VKCP.VoiceControlEventHandler(VoiceCommandHandler); // event call back set
            while (true)
            {

            }

        }
        public static void VoiceCommandHandler(object sender, VoiceControlEventArgs VoiceEventArgs)
        { // Event Callback

           
            Console.WriteLine("Recognized Command is : < {0} >", VoiceEventArgs.Recog_Text);
            Console.WriteLine("Grammar ID is: {0}", VoiceEventArgs.ProcessedCommand[0]);

            string msg = String.Format("{0};1;Get_State;true", VoiceEventArgs.ProcessedCommand[0]);
            string packet = msg + VoiceEventArgs.Recog_Text;
            Byte[] sendBytes = Encoding.UTF8.GetBytes(packet);
            m_udp.Send(sendBytes, sendBytes.Length, "127.0.0.1", portnum);

        }
    }
}
