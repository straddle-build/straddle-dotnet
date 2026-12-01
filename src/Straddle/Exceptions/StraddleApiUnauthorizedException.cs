using System.Net.Http;

namespace Straddle.Exceptions;

public class StraddleApiUnauthorizedException : StraddleApi4xxException
{
    public StraddleApiUnauthorizedException(HttpRequestException? innerException = null)
        : base(innerException) { }
}
