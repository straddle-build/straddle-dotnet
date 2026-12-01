using System;
using System.Net.Http;

namespace Straddle.Exceptions;

public class StraddleApiIOException : StraddleApiException
{
    public new HttpRequestException InnerException
    {
        get
        {
            if (base.InnerException == null)
            {
                throw new ArgumentNullException();
            }
            return (HttpRequestException)base.InnerException;
        }
    }

    public StraddleApiIOException(string message, HttpRequestException? innerException = null)
        : base(message, innerException) { }
}
