namespace At.Matus.IO.GpibLib
{
    public partial class Keithley500Serial : IGpib
    {
        public Keithley500Serial(string comPort)
        {
            InitializeSerialPort(comPort);
            serialPort.Open();
            TogglePower(); // this is essential!
            Initialize500Serial();
        }

        public string Query(string command)
        {
            SendCommand(command);
            return ReadResponse();
        }

        public string Query(int address, string command)
        {
            SendCommand(address, command);
            return ReadResponse(address);
        }

        // Instruction Manual 3-6
        public string ReadResponse()
        {
            Send500("EN");
            return Read500();
        }

        // Instruction Manual 3-6
        public string ReadResponse(int address)
        {
            this.ValidateGpibAddress(address);
            Send500($"EN;{address.ToString("D2")}");
            return Read500();
        }

        // Instruction Manual 3-9
        public void SendCommand(string command)
        {
            Send500($"O;{command}");
        }

        // Instruction Manual 3-9
        public void SendCommand(int address, string command)
        {
            this.ValidateGpibAddress(address);
            Send500($"OA;{address.ToString("D2")};{command}");
        }
    }
}
