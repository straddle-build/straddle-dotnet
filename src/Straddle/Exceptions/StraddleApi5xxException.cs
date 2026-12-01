using System.Net.Http;

namespace Straddle.Exceptions;

public class StraddleApi5xxException : StraddleApiApiException
{
    public StraddleApi5xxException(HttpRequestException? innerException = null)
        : base(innerException) { }
}
