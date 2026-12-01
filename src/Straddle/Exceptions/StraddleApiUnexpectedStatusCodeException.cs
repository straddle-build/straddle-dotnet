using System.Net.Http;

namespace Straddle.Exceptions;

public class StraddleApiUnexpectedStatusCodeException : StraddleApiApiException
{
    public StraddleApiUnexpectedStatusCodeException(HttpRequestException? innerException = null)
        : base(innerException) { }
}
