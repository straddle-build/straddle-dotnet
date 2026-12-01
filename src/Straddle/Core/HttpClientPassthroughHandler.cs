using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Straddle.Core;

/// <summary>
/// An HTTP message handler that forwards requests to an <see cref="HttpClient"/>.
///
/// <para>Used as the innermost handler of the handler chain that requests are sent through.</para>
/// </summary>
sealed class HttpClientPassthroughHandler : HttpMessageHandler
{
    readonly HttpClient _httpClient;

    public HttpClientPassthroughHandler(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // The headers a redirect hop off the API's origin must not carry. The client drops them from
    // what it copies onto the hop, but every `Handlers` entry runs again on each hop and may set
    // them anew; this is the last layer before the `HttpClient`, so it strips them here.
#if NET
    static readonly HttpRequestOptionsKey<string[]> DroppedHeadersKey = new(
        "sdk.redirect.dropped-headers"
    );
#else
    const string DroppedHeadersKey = "sdk.redirect.dropped-headers";
#endif

    /// <summary>
    /// Marks a redirect hop so that <paramref name="names"/> are removed from it after every
    /// handler has run.
    /// </summary>
    internal static void DropHeaders(HttpRequestMessage request, string[] names)
    {
#if NET
        request.Options.Set(DroppedHeadersKey, names);
#else
        request.Properties[DroppedHeadersKey] = names;
#endif
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
#if NET
        if (request.Options.TryGetValue(DroppedHeadersKey, out var dropped))
#else
        if (
            request.Properties.TryGetValue(DroppedHeadersKey, out var marked)
            && marked is string[] dropped
        )
#endif
        {
            foreach (var name in dropped)
            {
                request.Headers.Remove(name);
            }
        }
        return _httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken
        );
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _httpClient.Dispose();
        }

        base.Dispose(disposing);
    }
}
