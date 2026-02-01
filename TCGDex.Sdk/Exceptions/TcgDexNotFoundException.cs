using System;

namespace TCGDex.Sdk.Exceptions
{
    public class TcgDexNotFoundException  : Exception
    {
        public TcgDexNotFoundException() : base()
        {
        }

        public TcgDexNotFoundException(string message) : base(message)
        {
        }

        public TcgDexNotFoundException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}