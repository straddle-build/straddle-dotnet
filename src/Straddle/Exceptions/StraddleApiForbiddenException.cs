using System.Net.Http;

namespace Straddle.Exceptions;

public class StraddleApiForbiddenException : StraddleApi4xxException
{
    public StraddleApiForbiddenException(HttpRequestException? innerException = null)
        : base(innerException) { }
}
