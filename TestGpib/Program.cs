using At.Matus.IO.GpibLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestGpib
{
    internal class Program
    {
        static Prologix prologix;

        static void Main(string[] args)
        {
            prologix = new Prologix("COM5");

            Console.WriteLine(prologix.GetVersion());
            prologix.SetGpibAddress(5);
            Console.WriteLine(prologix.GetGpibAddress());
            Debug("++auto");
            Debug("++eoi");
            Debug("++eot_enable");
            Debug("++mode");
            Debug("++srq");

            Console.WriteLine("press any key tp continue...");
            Console.ReadLine();

            Debug("++help");

            Console.WriteLine("press any key tp continue...");
            Console.ReadLine();
            prologix.Reset();

        }

        static void Debug(string cmnd)
        {
            Console.WriteLine($"Debug: {cmnd} -> {prologix.Query(cmnd)}");
        }

    }
}
