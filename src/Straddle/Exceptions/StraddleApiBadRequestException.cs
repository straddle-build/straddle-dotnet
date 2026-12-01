using System.Net.Http;

namespace Straddle.Exceptions;

public class StraddleApiBadRequestException : StraddleApi4xxException
{
    public StraddleApiBadRequestException(HttpRequestException? innerException = null)
        : base(innerException) { }
}
