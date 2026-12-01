using System;

namespace Straddle.Exceptions;

public class StraddleApiInvalidDataException : StraddleApiException
{
    public StraddleApiInvalidDataException(string message, Exception? innerException = null)
        : base(message, innerException) { }
}
