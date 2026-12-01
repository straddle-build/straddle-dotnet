using System.Net.Http;

namespace Straddle.Exceptions;

public class StraddleApi4xxException : StraddleApiApiException
{
    public StraddleApi4xxException(HttpRequestException? innerException = null)
        : base(innerException) { }
}
