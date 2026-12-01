using System.Net.Http;

namespace Straddle.Exceptions;

public class StraddleApiRateLimitException : StraddleApi4xxException
{
    public StraddleApiRateLimitException(HttpRequestException? innerException = null)
        : base(innerException) { }
}
