using System;
using System.Net;
using System.Net.Http;

namespace Straddle.Exceptions;

public class StraddleApiApiException : StraddleApiException
{
    public new HttpRequestException InnerException
    {
        get
        {
            if (base.InnerException == null)
            {
                throw new ArgumentNullException();
            }
            return (HttpRequestException)base.InnerException;
        }
    }

    public StraddleApiApiException(string message, HttpRequestException? innerException = null)
        : base(message, innerException) { }

    protected StraddleApiApiException(HttpRequestException? innerException)
        : base(innerException) { }

    public required HttpStatusCode StatusCode { get; init; }

    public required string ResponseBody { get; init; }

    public override string Message
    {
        get
        {
            return string.Format("Status Code: {0}\n{1}", StatusCode, MessageBody(ResponseBody));
        }
    }

    // The body as the message carries it: cut to a few hundred characters with every control
    // character and Unicode line or paragraph separator replaced, so a logged message stays short
    // and a server cannot write extra log lines or terminal escapes into it. The cut never splits a
    // surrogate pair, which a strict encoder would refuse. `ResponseBody` keeps the body as read.
    static string MessageBody(string body)
    {
        var limit = 500;
        if (body.Length > limit && char.IsHighSurrogate(body[limit - 1]))
        {
            limit--;
        }
        var builder = new global::System.Text.StringBuilder();
        for (var index = 0; index < body.Length && index < limit; index++)
        {
            var c = body[index];
            builder.Append(char.IsControl(c) || c == '\u2028' || c == '\u2029' ? ' ' : c);
        }
        if (body.Length > limit)
        {
            builder.Append("...");
        }
        return builder.ToString();
    }
}
