using System;
using System.Text;
using System.Threading;

namespace At.Matus.IO.GpibLib
{
    public partial class Prologix : IGpib
    {
        public Prologix(string comPort)
        {
            InitializeSerialPort(comPort);
            serialPort.Open();
            InitializePrologix();
        }

        public void SendCommand(string command)
        {
            if (!serialPort.IsOpen)
                throw new InvalidOperationException("Serial port is not open.");
            serialPort.Write(command + "\r\n");
            Thread.Sleep(20); // Short delay to allow command processing
        }

        public void SendCommand(int address, string command)
        {
            SetGpibAddress(address);
            SendCommand(command);
        }

        public string ReadResponse()
        {
            if (!serialPort.IsOpen)
                throw new InvalidOperationException("Serial port is not open.");
            DateTime lastRead = DateTime.Now;
            TimeSpan elapsedTime = new TimeSpan();
            // 2 second timespan
            TimeSpan TIMEOUT = new TimeSpan(0, 0, 2);
            // Read from port until TIMEOUT time has elapsed since
            // last successful read
            StringBuilder stringBuilder = new StringBuilder();
            while (TIMEOUT.CompareTo(elapsedTime) > 0)
            {
                string buffer = serialPort.ReadExisting();
                if (buffer.Length > 0)
                {
                    stringBuilder.Append(buffer);
                    lastRead = DateTime.Now;
                }
                elapsedTime = DateTime.Now - lastRead;
            }
            return stringBuilder.ToString();
        }

        public string ReadResponse(int address)
        {
            SetGpibAddress(address);
            return ReadResponse();
        }

        public string Query(string command)
        {
            SendCommand(command);
            return ReadResponse();
        }

        public string Query(int address, string command)
        {
            SetGpibAddress(address);
            return Query(command); // ???
        }

        //===========================================
        public string ReadResponseAlt()
        {
            if (!serialPort.IsOpen)
                throw new InvalidOperationException("Serial port is not open.");
            SendCommand("++read eoi");
            try
            {
                string response = serialPort.ReadLine();
                return response.TrimEnd('\r', '\n').Trim(); // Remove any trailing CRLF
            }
            catch (TimeoutException)
            {
                return string.Empty; // Return empty string on timeout
            }
        }
        //===========================================

    }
}
