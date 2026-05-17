using System;
using System.IO.Ports;
using System.Text;
using System.Threading;

namespace At.Matus.IO.GpibLib
{
    public partial class Prologix
    {
        public void SetGpibAddress(int address)
        {
            this.ValidateGpibAddress(address);
            SendCommand($"++addr {address}");
        }

        public void SetGpibAddress(int primaryAddress, int secondaryAddress)
        {
            this.ValidateGpibAddress(primaryAddress);
            this.ValidateGpibAddress(secondaryAddress);
            SendCommand($"++addr {primaryAddress} {secondaryAddress + 96}");
        }

        // works only for primary addresses, secondary addresses are not supported by the method yet.
        public int GetGpibAddress()
        {
            string response = Query("++addr");
            if (int.TryParse(response.Trim(), out int address))
                return address;
            throw new InvalidOperationException("Failed to parse GPIB address from response: " + response);
        }

        public string GetVersion() => Query("++ver");

        public void DisableAutoSave() => SendCommand("++savecfg 0");

        public void Reset()
        {
            SendCommand("++rst");
            Thread.Sleep(5000); // Wait for the Prologix to reset
        }

        public void Close()
        {
            if (serialPort.IsOpen)
                serialPort.Close();
        }

        //===========================================

        private void InitializeSerialPort(string comPort)
        {
            // COM port parameters
            serialPort.PortName = comPort;
            serialPort.BaudRate = 115200;
            serialPort.Parity = System.IO.Ports.Parity.None;
            serialPort.DataBits = 8;
            serialPort.StopBits = System.IO.Ports.StopBits.One;
            // RTS/CTS handshaking
            serialPort.Handshake = System.IO.Ports.Handshake.RequestToSend;
            serialPort.DtrEnable = true;
            // Error handling
            serialPort.DiscardNull = false;
            serialPort.ParityReplace = 0;
            // additional settings from ChatGPT code example
            serialPort.ReadTimeout = 3000;
            serialPort.WriteTimeout = 2000;
            serialPort.NewLine = "\r\n";    // Prologix typically uses CRLF
            serialPort.Encoding = Encoding.ASCII;
        }

        private void InitializePrologix()
        {
            SendCommand("++savecfg 0");   // Disable auto save to prevent EEPROM wear
            SendCommand("++mode 1");      // Set to CONTROLLER mode
            SendCommand("++auto 0");      // Enable auto read-after-write
            SendCommand("++read_tmo_ms 2000");    // Set read timeout
            SendCommand("++eos 2");       // LF+CR  Set end-of-line termination
            SendCommand("++eoi 1");       // Enable EOI assertion
            Thread.Sleep(50);       // Short delay to allow settings to take effect
        }

        // for future use if we need to send binary data with special characters that might interfere with Prologix command parsing
        private char[] EscapeSpecialChars(char[] input)
        {
            if (input == null || input.Length == 0) 
                return Array.Empty<char>();
            const char ESC = (char)27; // ASCII ESC
            StringBuilder sb = new StringBuilder(input.Length * 2);
            foreach (var c in input)
            {
                if (c == '\r' || c == '\n' || c == ESC || c == '+')
                {
                    sb.Append(ESC);
                }
                sb.Append(c);
            }
            return sb.ToString().ToCharArray();
        }

        //===========================================

        private readonly SerialPort serialPort = new SerialPort();


    }
}
