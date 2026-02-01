using System;

namespace TCGDex.Sdk.Exceptions
{
    public class TcgDexApiServiceException : Exception
    {
        public TcgDexApiServiceException() : base()
        {
        }

        public TcgDexApiServiceException(string message) : base(message)
        {
        }

        public TcgDexApiServiceException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}