using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Straddle.Exceptions;

namespace Straddle.Core;

/// <summary>
/// A class representing the SDK client configuration.
/// </summary>
public record struct ClientOptions
{
    /// <summary>
    /// The default value used for <see cref="MaxRetries"/>.
    /// </summary>
    public static readonly int DefaultMaxRetries = 2;

    /// <summary>
    /// The default value used for <see cref="Timeout"/>.
    /// </summary>
    public static readonly TimeSpan DefaultTimeout = TimeSpan.FromMinutes(1);

    // Redirects are followed by the SDK, not the handler: the handler would resend every header
    // but `Authorization` to whatever host a redirect names, credentials included.
    HttpClient _httpClient = new(
        new HttpClientHandler()
        {
            AutomaticDecompression = DecompressionMethods.Available,
            AllowAutoRedirect = false,
        }
    )
    {
        Timeout = global::System.Threading.Timeout.InfiniteTimeSpan,
    };
    Lazy<HttpMessageInvoker> _messageInvoker;

    /// <summary>
    /// The HTTP client to use for making requests in the SDK.
    ///
    /// <para>When <see cref="Handlers"/> is non-empty, the handlers are attached to
    /// this client when the first request is sent.</para>
    ///
    /// <para>Note: The HttpClient has a built-in timeout, which defaults to 100 seconds. When passing a custom HttpClient,
    /// this timeout may conflict with the SDK's own timeout handler and cause premature cancellation.</para>
    ///
    /// <para>Important: a custom HttpClient must not follow redirects itself. Build it over a handler
    /// with <c>AllowAutoRedirect = false</c>, as the default one is. The SDK follows redirects on its
    /// own and drops its authorization, cookie and API key headers when one leaves the API's origin,
    /// but a client that follows them first resends those to whatever host the redirect names.
    /// Keep credentials out of its <c>DefaultRequestHeaders</c> too: those are added to every request
    /// below the SDK, so while one is set, a redirect that leaves the API's origin is refused. For
    /// the same reason, a handler inside this client must not add credentials: it runs below the
    /// SDK, where nothing is dropped. Each redirect the SDK follows is a new request to the handler,
    /// so handler-level <c>Credentials</c> or <c>UseDefaultCredentials</c> answer an authentication
    /// challenge from whatever host a redirect names: leave them unset, or use a
    /// <c>CredentialCache</c> keyed to the API's origin.</para>
    /// </summary>
    public HttpClient HttpClient
    {
        readonly get { return _httpClient; }
        set
        {
            _httpClient = value;
            var handlers = _handlers;
            _messageInvoker = new(() => AttachHandlers(value, handlers));
        }
    }

    IReadOnlyList<DelegatingHandler> _handlers = [];

    /// <summary>
    /// The handlers to attach to <see cref="HttpClient"/> when the first request is sent.
    ///
    /// <para>Each handler wraps the next one, and the last handler wraps <see cref="HttpClient"/>
    /// itself, making the last handler the innermost one.</para>
    ///
    /// <para>Setting this property throws an <see cref="ArgumentException"/> if any handler is already
    /// attached to a client.</para>
    ///
    /// <para>The handlers run again for every redirect the SDK follows. On a redirect that leaves the
    /// API's origin, the authorization, cookie and API key headers are removed from the request after
    /// every handler has run. A handler that passes on a different <c>HttpRequestMessage</c>,
    /// or puts a credential in another header, is not covered.</para>
    /// </summary>
    public IReadOnlyList<DelegatingHandler> Handlers
    {
        readonly get { return _handlers; }
        set
        {
            var handlers = new List<DelegatingHandler>(value);
            foreach (var handler in handlers)
            {
                if (handler.InnerHandler != null)
                {
                    throw new ArgumentException(
                        "Handler is already attached to a client",
                        nameof(value)
                    );
                }
            }

            _handlers = handlers;
            var httpClient = _httpClient;
            _messageInvoker = new(() => AttachHandlers(httpClient, handlers));
        }
    }

    Lazy<string> _baseUrl = new(() =>
        Environment.GetEnvironmentVariable("STRADDLE_BASE_URL") ?? EnvironmentUrl.StraddleApiServer
    );

    /// <summary>
    /// The base URL to use for every request.
    ///
    /// <para>Defaults to the straddle_api_server environment: <see cref="EnvironmentUrl.StraddleApiServer"/></para>
    /// </summary>
    public string BaseUrl
    {
        readonly get { return _baseUrl.Value; }
        set { _baseUrl = new(() => value); }
    }

    /// <summary>
    /// Whether to validate response bodies before returning them.
    ///
    /// <para>Defaults to false, which means the shape of the response body will not be validated upfront.
    /// Instead, validation will only occur for the parts of the response body that are accessed.</para>
    ///
    /// <para>Note that when set to true, the response body is only validated if the response is
    /// deserialized. Methods that don't eagerly deserialize the response, such as those on
    /// <see cref="IStraddleApiClient.WithRawResponse"/>, don't perform validation until deserialization
    /// is triggered.</para>
    /// </summary>
    public bool ResponseValidation { get; set; } = false;

    /// <summary>
    /// The maximum number of times to retry failed requests, with a short exponential backoff between requests.
    ///
    /// <para>
    /// Only the following error types are retried:
    /// <list type="bullet">
    ///   <item>Connection errors (for example, due to a network connectivity problem)</item>
    ///   <item>408 Request Timeout</item>
    ///   <item>409 Conflict</item>
    ///   <item>429 Rate Limit</item>
    ///   <item>5xx Internal</item>
    /// </list>
    /// </para>
    ///
    /// <para>The API may also explicitly instruct the SDK to retry or not retry a request.</para>
    ///
    /// <para>Defaults to 2 when null. Set to 0 to
    /// disable retries, which also ignores API instructions to retry.</para>
    /// </summary>
    public int? MaxRetries { get; set; } = null;

    /// <summary>
    /// Sets the maximum time allowed for a complete HTTP call, not including retries.
    ///
    /// <para>This includes resolving DNS, connecting, writing the request body, server processing, as
    /// well as reading the response body.</para>
    ///
    /// <para>Defaults to <c>TimeSpan.FromMinutes(1)</c> when null.</para>
    /// </summary>
    public TimeSpan? Timeout { get; set; } = null;

    /// <summary>
    /// Send the API key as a bearer token in the `Authorization` header.
    /// </summary>
    Lazy<string> _bearer = new(() =>
        Environment.GetEnvironmentVariable("BEARER")
        ?? throw new StraddleApiInvalidDataException(
            string.Format("{0} cannot be null", nameof(Bearer)),
            new ArgumentNullException(nameof(Bearer))
        )
    );

    /// <summary>
    /// Send the API key as a bearer token in the `Authorization` header.
    /// </summary>
    public string Bearer
    {
        readonly get { return _bearer.Value; }
        set { _bearer = new(() => value); }
    }

    /// <summary>
    /// Prints the settings for <c>ToString()</c> with every credential masked, so a formatted
    /// <see cref="ClientOptions"/> never carries a secret.
    /// </summary>
    bool PrintMembers(global::System.Text.StringBuilder builder)
    {
        builder.Append("HttpClient = ");
        builder.Append(this.HttpClient);
        builder.Append(", Handlers = ");
        builder.Append(this.Handlers);
        builder.Append(", BaseUrl = ");
        builder.Append(this.BaseUrl);
        builder.Append(", ResponseValidation = ");
        builder.Append(this.ResponseValidation);
        builder.Append(", MaxRetries = ");
        builder.Append(this.MaxRetries);
        builder.Append(", Timeout = ");
        builder.Append(this.Timeout);
        builder.Append(", Bearer = [redacted]");
        return true;
    }

    /// <summary>
    /// Chains the given handlers together (last handler is the innermost one), attaches
    /// them to the given HTTP client, and returns an invoker that sends requests
    /// through the chain.
    /// </summary>
    static HttpMessageInvoker AttachHandlers(
        HttpClient httpClient,
        IReadOnlyList<DelegatingHandler> handlers
    )
    {
        HttpMessageHandler innerHandler = new HttpClientPassthroughHandler(httpClient);
        for (var index = handlers.Count - 1; index >= 0; index--)
        {
            var handler = handlers[index];
            if (handler.InnerHandler != null)
            {
                throw new InvalidOperationException("Handler is already attached to a client");
            }

            handler.InnerHandler = innerHandler;
            innerHandler = handler;
        }

        return new(innerHandler);
    }

    /// <summary>
    /// Sends the given request through <see cref="Handlers"/> and
    /// <see cref="HttpClient"/>.
    /// </summary>
    internal readonly Task<HttpResponseMessage> SendRequestAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        return _messageInvoker.Value.SendAsync(request, cancellationToken);
    }

    /// <summary>
    /// Disposes <see cref="HttpClient"/> along with any attached
    /// <see cref="Handlers"/>.
    /// </summary>
    internal readonly void DisposeHttpResources()
    {
        if (_messageInvoker.IsValueCreated)
        {
            // Disposes the attached handlers, which in turn dispose the HTTP client.
            _messageInvoker.Value.Dispose();
        }
        else
        {
            _httpClient.Dispose();
        }
    }

    public ClientOptions()
    {
        var httpClient = _httpClient;
        var handlers = _handlers;
        _messageInvoker = new(() => AttachHandlers(httpClient, handlers));
    }
}
