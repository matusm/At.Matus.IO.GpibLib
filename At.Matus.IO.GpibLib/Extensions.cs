using System;

namespace At.Matus.IO.GpibLib
{
    public static class Extensions
    {
        public static void ValidateGpibAddress(this IGpib gpib, int address)
        {
            if (address < 0 || address > 30)
                throw new ArgumentOutOfRangeException(nameof(address), "GPIB address must be between 0 and 30.");
        }
    }
}
