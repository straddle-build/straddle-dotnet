using System.Net.Http;

namespace Straddle.Exceptions;

public class StraddleApiNotFoundException : StraddleApi4xxException
{
    public StraddleApiNotFoundException(HttpRequestException? innerException = null)
        : base(innerException) { }
}
