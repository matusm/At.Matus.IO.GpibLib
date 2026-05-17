using System;
using System.IO.Ports;
using System.Text;
using System.Threading;

namespace At.Matus.IO.GpibLib
{
    public partial class Keithley500Serial
    {
        // Instruction Manual 3-3
        public void DeviceClear() => Send500("C", noDelay);


        //===========================================

        private void Send500(string command, int delay = defaultDelay)
        {
            if (!serialPort.IsOpen)
                throw new InvalidOperationException("Serial port is not open.");
            serialPort.WriteLine(command);
            Thread.Sleep(delay);
        }

        private string Read500()
        {
            try
            {
                char[] buffer = new char[512];
                serialPort.Read(buffer, 0, buffer.Length);
                char[] charsToTrim = { (char)0, '\r', '\n' };
                return new string(buffer).TrimEnd(charsToTrim);
            }
            catch (TimeoutException)
            {
                Console.WriteLine(">read timeout<");
                return string.Empty;
            }
        }

        private void InitializeSerialPort(string comPort)
        {
            serialPort.PortName = comPort;
            serialPort.BaudRate = 9600;
            serialPort.Parity = Parity.None;
            serialPort.DataBits = 8;
            serialPort.StopBits = StopBits.One;
            serialPort.Handshake = Handshake.RequestToSend;
            serialPort.NewLine = "\r";
            serialPort.ReadTimeout = hugeDelay;
            serialPort.WriteTimeout = hugeDelay;
            serialPort.DtrEnable = true;            //ob wirlich?
            serialPort.DiscardNull = false;         //ob wirlich?
            serialPort.ParityReplace = 0;           //ob wirlich?
            serialPort.Encoding = Encoding.ASCII;   //ob wirlich?
        }

        private void Initialize500Serial()
        {
            // send five carriage returns separated by a 0.1 s delay (=defaultDelay)
            // to allow the 500-SERIAL to adjust its baud rate
            Send500("");
            Send500("");
            Send500("");
            Send500("");
            Send500("");
            Send500("I",    noDelay);   // INIT command
            Send500("EC;0", noDelay);   // turn echo off
            Send500("H;1",  noDelay);   // turn on hardware handshake
            Send500("X;0",  noDelay);   // turn off XON/XOFF handshake
            Send500("TC;2", noDelay);   // set serial terminator to CR
            Send500("TB;4");            // set bus terminator to CR+LF
            Read500();                  // clear buffer
            DeviceClear();              // (Device Clear) to clear the GPIB bus
        }

        private void TogglePower()
        {
            serialPort.DtrEnable = false;
            Thread.Sleep(hugeDelay);
            serialPort.DtrEnable = true;
            Thread.Sleep(defaultDelay);
        }

        //===========================================

        private readonly SerialPort serialPort = new SerialPort();
        private const int defaultDelay = 100;   // in ms
        private const int hugeDelay = 5000;     // in ms
        private const int noDelay = 0;          // no delay at all
    }
}
