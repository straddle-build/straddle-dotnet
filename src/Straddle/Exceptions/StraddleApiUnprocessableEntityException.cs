using System.Net.Http;

namespace Straddle.Exceptions;

public class StraddleApiUnprocessableEntityException : StraddleApi4xxException
{
    public StraddleApiUnprocessableEntityException(HttpRequestException? innerException = null)
        : base(innerException) { }
}
