namespace At.Matus.IO.GpibLib
{
    public interface IGpib
    {
        void SendCommand(string command);
        string ReadResponse();
        string Query(string command);
        void SendCommand(int address, string command);
        string ReadResponse(int address);
        string Query(int address, string command);
    }
}
