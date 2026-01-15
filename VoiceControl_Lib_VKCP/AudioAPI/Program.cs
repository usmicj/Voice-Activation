using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AudioAPI
{
    class Program
    {
      //  AudioManager m_Audio = new AudioManager();
        static void Main(string[] args)
        {
            float currentVolume = AudioManager.GetMasterVolume();
            Console.WriteLine("Current Master Volume is {0}", currentVolume);

            AudioManager.SetMasterVolume(50);

        }
    }
}
