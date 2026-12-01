using System;
using System.Net.Http;

namespace Straddle.Exceptions;

public class StraddleApiException : Exception
{
    public StraddleApiException(string message, Exception? innerException = null)
        : base(message, innerException) { }

    protected StraddleApiException(HttpRequestException? innerException)
        : base(null, innerException) { }
}
