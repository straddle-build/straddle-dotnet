using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Straddle.Core;
using Straddle.Exceptions;
using Straddle.Services;

namespace Straddle;

/// <inheritdoc/>
public sealed class StraddleApiClient : IStraddleApiClient
{
    readonly ClientOptions _options;

    /// <inheritdoc/>
    public HttpClient HttpClient
    {
        get { return this._options.HttpClient; }
        init { this._options.HttpClient = value; }
    }

    /// <inheritdoc/>
    public IReadOnlyList<DelegatingHandler> Handlers
    {
        get { return this._options.Handlers; }
        init { this._options.Handlers = value; }
    }

    /// <inheritdoc/>
    public string BaseUrl
    {
        get { return this._options.BaseUrl; }
        init { this._options.BaseUrl = value; }
    }

    /// <inheritdoc/>
    public bool ResponseValidation
    {
        get { return this._options.ResponseValidation; }
        init { this._options.ResponseValidation = value; }
    }

    /// <inheritdoc/>
    public int? MaxRetries
    {
        get { return this._options.MaxRetries; }
        init { this._options.MaxRetries = value; }
    }

    /// <inheritdoc/>
    public TimeSpan? Timeout
    {
        get { return this._options.Timeout; }
        init { this._options.Timeout = value; }
    }

    /// <inheritdoc/>
    public string Bearer
    {
        get { return this._options.Bearer; }
        init { this._options.Bearer = value; }
    }

    readonly Lazy<IStraddleApiClientWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IStraddleApiClientWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    /// <inheritdoc/>
    public IStraddleApiClient WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new StraddleApiClient(modifier(this._options));
    }

    readonly Lazy<IAccountService> _accounts;
    public IAccountService Accounts
    {
        get { return _accounts.Value; }
    }

    readonly Lazy<ICapabilityRequestService> _capabilityRequests;
    public ICapabilityRequestService CapabilityRequests
    {
        get { return _capabilityRequests.Value; }
    }

    readonly Lazy<ILinkedBankAccountService> _linkedBankAccounts;
    public ILinkedBankAccountService LinkedBankAccounts
    {
        get { return _linkedBankAccounts.Value; }
    }

    readonly Lazy<IOrganizationService> _organizations;
    public IOrganizationService Organizations
    {
        get { return _organizations.Value; }
    }

    readonly Lazy<IRepresentativeService> _representatives;
    public IRepresentativeService Representatives
    {
        get { return _representatives.Value; }
    }

    readonly Lazy<IBridgeService> _bridge;
    public IBridgeService Bridge
    {
        get { return _bridge.Value; }
    }

    readonly Lazy<ICustomerService> _customers;
    public ICustomerService Customers
    {
        get { return _customers.Value; }
    }

    readonly Lazy<IPaykeyService> _paykeys;
    public IPaykeyService Paykeys
    {
        get { return _paykeys.Value; }
    }

    readonly Lazy<IChargeService> _charges;
    public IChargeService Charges
    {
        get { return _charges.Value; }
    }

    readonly Lazy<IFundingEventService> _fundingEvents;
    public IFundingEventService FundingEvents
    {
        get { return _fundingEvents.Value; }
    }

    readonly Lazy<IPaymentService> _payments;
    public IPaymentService Payments
    {
        get { return _payments.Value; }
    }

    readonly Lazy<IPayoutService> _payouts;
    public IPayoutService Payouts
    {
        get { return _payouts.Value; }
    }

    readonly Lazy<IAccountSettingService> _accountSettings;
    public IAccountSettingService AccountSettings
    {
        get { return _accountSettings.Value; }
    }

    readonly Lazy<IWebhookService> _webhooks;
    public IWebhookService Webhooks
    {
        get { return _webhooks.Value; }
    }

    public void Dispose() => this._options.DisposeHttpResources();

    public StraddleApiClient()
    {
        _options = new();

        _withRawResponse = new(() => new StraddleApiClientWithRawResponse(this._options));
        _accounts = new(() => new AccountService(this));
        _capabilityRequests = new(() => new CapabilityRequestService(this));
        _linkedBankAccounts = new(() => new LinkedBankAccountService(this));
        _organizations = new(() => new OrganizationService(this));
        _representatives = new(() => new RepresentativeService(this));
        _bridge = new(() => new BridgeService(this));
        _customers = new(() => new CustomerService(this));
        _paykeys = new(() => new PaykeyService(this));
        _charges = new(() => new ChargeService(this));
        _fundingEvents = new(() => new FundingEventService(this));
        _payments = new(() => new PaymentService(this));
        _payouts = new(() => new PayoutService(this));
        _accountSettings = new(() => new AccountSettingService(this));
        _webhooks = new(() => new WebhookService(this));
    }

    public StraddleApiClient(ClientOptions options)
        : this()
    {
        _options = options;
    }
}

/// <inheritdoc/>
public sealed class StraddleApiClientWithRawResponse : IStraddleApiClientWithRawResponse
{
#if NET
    static readonly Random Random = Random.Shared;
#else
    static readonly ThreadLocal<Random> _threadLocalRandom = new(() => new Random());

    static Random Random
    {
        get { return _threadLocalRandom.Value!; }
    }
#endif

    internal static HttpMethod PatchMethod = new("PATCH");

    readonly ClientOptions _options;

    /// <inheritdoc/>
    public HttpClient HttpClient
    {
        get { return this._options.HttpClient; }
        init { this._options.HttpClient = value; }
    }

    /// <inheritdoc/>
    public IReadOnlyList<DelegatingHandler> Handlers
    {
        get { return this._options.Handlers; }
        init { this._options.Handlers = value; }
    }

    /// <inheritdoc/>
    public string BaseUrl
    {
        get { return this._options.BaseUrl; }
        init { this._options.BaseUrl = value; }
    }

    /// <inheritdoc/>
    public bool ResponseValidation
    {
        get { return this._options.ResponseValidation; }
        init { this._options.ResponseValidation = value; }
    }

    /// <inheritdoc/>
    public int? MaxRetries
    {
        get { return this._options.MaxRetries; }
        init { this._options.MaxRetries = value; }
    }

    /// <inheritdoc/>
    public TimeSpan? Timeout
    {
        get { return this._options.Timeout; }
        init { this._options.Timeout = value; }
    }

    /// <inheritdoc/>
    public string Bearer
    {
        get { return this._options.Bearer; }
        init { this._options.Bearer = value; }
    }

    /// <inheritdoc/>
    public IStraddleApiClientWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new StraddleApiClientWithRawResponse(modifier(this._options));
    }

    readonly Lazy<IAccountServiceWithRawResponse> _accounts;
    public IAccountServiceWithRawResponse Accounts
    {
        get { return _accounts.Value; }
    }

    readonly Lazy<ICapabilityRequestServiceWithRawResponse> _capabilityRequests;
    public ICapabilityRequestServiceWithRawResponse CapabilityRequests
    {
        get { return _capabilityRequests.Value; }
    }

    readonly Lazy<ILinkedBankAccountServiceWithRawResponse> _linkedBankAccounts;
    public ILinkedBankAccountServiceWithRawResponse LinkedBankAccounts
    {
        get { return _linkedBankAccounts.Value; }
    }

    readonly Lazy<IOrganizationServiceWithRawResponse> _organizations;
    public IOrganizationServiceWithRawResponse Organizations
    {
        get { return _organizations.Value; }
    }

    readonly Lazy<IRepresentativeServiceWithRawResponse> _representatives;
    public IRepresentativeServiceWithRawResponse Representatives
    {
        get { return _representatives.Value; }
    }

    readonly Lazy<IBridgeServiceWithRawResponse> _bridge;
    public IBridgeServiceWithRawResponse Bridge
    {
        get { return _bridge.Value; }
    }

    readonly Lazy<ICustomerServiceWithRawResponse> _customers;
    public ICustomerServiceWithRawResponse Customers
    {
        get { return _customers.Value; }
    }

    readonly Lazy<IPaykeyServiceWithRawResponse> _paykeys;
    public IPaykeyServiceWithRawResponse Paykeys
    {
        get { return _paykeys.Value; }
    }

    readonly Lazy<IChargeServiceWithRawResponse> _charges;
    public IChargeServiceWithRawResponse Charges
    {
        get { return _charges.Value; }
    }

    readonly Lazy<IFundingEventServiceWithRawResponse> _fundingEvents;
    public IFundingEventServiceWithRawResponse FundingEvents
    {
        get { return _fundingEvents.Value; }
    }

    readonly Lazy<IPaymentServiceWithRawResponse> _payments;
    public IPaymentServiceWithRawResponse Payments
    {
        get { return _payments.Value; }
    }

    readonly Lazy<IPayoutServiceWithRawResponse> _payouts;
    public IPayoutServiceWithRawResponse Payouts
    {
        get { return _payouts.Value; }
    }

    readonly Lazy<IAccountSettingServiceWithRawResponse> _accountSettings;
    public IAccountSettingServiceWithRawResponse AccountSettings
    {
        get { return _accountSettings.Value; }
    }

    readonly Lazy<IWebhookServiceWithRawResponse> _webhooks;
    public IWebhookServiceWithRawResponse Webhooks
    {
        get { return _webhooks.Value; }
    }

    /// <inheritdoc/>
    public async Task<HttpResponse> Execute<T>(
        HttpRequest<T> request,
        CancellationToken cancellationToken = default
    )
        where T : ParamsBase
    {
        var maxRetries = this.MaxRetries ?? ClientOptions.DefaultMaxRetries;
        var retries = 0;
        while (true)
        {
            HttpResponse? response = null;
            try
            {
                response = await ExecuteOnce(request, retries, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (Exception e)
            {
                if (++retries > maxRetries || !ShouldRetry(e))
                {
                    throw;
                }
            }

            if (response != null && (++retries > maxRetries || !ShouldRetry(response)))
            {
                if (response.IsSuccessStatusCode)
                {
                    return response;
                }

                try
                {
                    throw StraddleApiExceptionFactory.CreateApiException(
                        response.StatusCode,
                        await response.ReadErrorBody(cancellationToken).ConfigureAwait(false)
                    );
                }
                catch (HttpRequestException e)
                {
                    throw new StraddleApiIOException("I/O Exception", e);
                }
                finally
                {
                    response.Dispose();
                }
            }

            TimeSpan backoff;
            try
            {
                backoff = ComputeRetryBackoff(retries, response);
            }
            finally
            {
                response?.Dispose();
            }
            await global::System
                .Threading.Tasks.Task.Delay(backoff, cancellationToken)
                .ConfigureAwait(false);
        }
    }

    async Task<HttpResponse> ExecuteOnce<T>(
        HttpRequest<T> request,
        int retryCount,
        CancellationToken cancellationToken = default
    )
        where T : ParamsBase
    {
        using HttpRequestMessage requestMessage = new(
            request.Method,
            request.Params.Url(this._options)
        )
        {
            Content = request.Params.BodyContent(),
        };
        request.Params.AddHeadersToRequest(requestMessage, this._options);
        if (!requestMessage.Headers.Contains("x-scalar-retry-count"))
        {
            requestMessage.Headers.Add("x-scalar-retry-count", retryCount.ToString());
        }
        // The headers the SDK set, taken before any handler or the `HttpClient` adds its own. Every
        // hop starts from these, so what those layers add is added once per hop, not once more for
        // each hop before it.
        var sentHeaders = SnapshotHeaders(requestMessage);
        // Whether any hop so far left the origin: from then on, no credential goes with the chain.
        var leftOrigin = false;
        // Not `using`: a buffered body is read after this method returns, so the response takes both
        // sources over and disposes them with itself. Disposed here, the timer would never fire and
        // a body that stalls after its headers would never time out.
        CancellationTokenSource timeoutCts = new(this.Timeout ?? ClientOptions.DefaultTimeout);
        var cts = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(
            timeoutCts.Token,
            cancellationToken
        );
        // The message the current hop sends. Redirects are followed here rather than by the
        // transport (see `ClientOptions.HttpClient`), so each hop decides what may go with it.
        var hop = requestMessage;
        try
        {
            for (var redirects = 0; ; redirects++)
            {
                HttpResponseMessage responseMessage;
                try
                {
                    responseMessage = await this
                        ._options.SendRequestAsync(hop, cts.Token)
                        .ConfigureAwait(false);
                }
                catch (Exception e)
                    when (redirects > 0 && hop.Content != null && IsUnreplayableBody(e))
                {
                    throw new RedirectRefusedException(
                        "Redirection would resend a request body that cannot be rewound"
                    );
                }
                catch (HttpRequestException e)
                {
                    throw new StraddleApiIOException("I/O exception", e);
                }

                if (!IsFollowedRedirect(responseMessage))
                {
                    HttpResponse response = new()
                    {
                        RawMessage = responseMessage,
                        CancellationToken = cts.Token,
                    };
                    response.TakeDeadline(timeoutCts, cts);
                    return response;
                }

                HttpRequestMessage next;
                try
                {
                    if (redirects >= MaxRedirects)
                    {
                        throw new RedirectRefusedException(
                            string.Format("Stopped following redirects after {0}", MaxRedirects)
                        );
                    }
                    next = FollowRedirect(
                        hop,
                        responseMessage,
                        sentHeaders,
                        this._options.HttpClient.DefaultRequestHeaders,
                        ref leftOrigin
                    );
                }
                finally
                {
                    responseMessage.Dispose();
                }

                ReleaseHop(hop, requestMessage);
                hop = next;
            }
        }
        catch
        {
            cts.Dispose();
            timeoutCts.Dispose();
            throw;
        }
        finally
        {
            ReleaseHop(hop, requestMessage);
        }
    }

    /// <summary>
    /// The most redirects one request follows before it fails.
    /// </summary>
    const int MaxRedirects = 20;

    /// <summary>
    /// Every header a credential can ride in: the generic ones, and each header the SDK's auth
    /// schemes place a credential in. A redirect that leaves the origin drops them.
    /// </summary>
    static readonly string[] RedirectCredentialHeaders = new string[]
    {
        "Authorization",
        "Cookie",
        "Proxy-Authorization",
    };

    /// <summary>
    /// Every query key the SDK's auth schemes place a credential in. A redirect that stays on the
    /// origin carries them over to a target that does not set them.
    /// </summary>
    static readonly string[] RedirectCredentialQueryKeys = new string[] { };

    /// <summary>
    /// A redirect the SDK will not follow. Never retried: the next attempt would be answered the
    /// same way.
    /// </summary>
    sealed class RedirectRefusedException : StraddleApiIOException
    {
        public RedirectRefusedException(string message)
            : base(message) { }
    }

    /// <summary>
    /// Whether a response is a redirect the client follows: a 301, 302, 303, 307 or 308 that names
    /// a <c>Location</c>. Any other 3xx is handed back as it is.
    /// </summary>
    static bool IsFollowedRedirect(HttpResponseMessage response)
    {
        var status = (int)response.StatusCode;
        return (status == 301 || status == 302 || status == 303 || status == 307 || status == 308)
            && response.Headers.TryGetValues("Location", out var values)
            && !string.IsNullOrWhiteSpace(global::System.Linq.Enumerable.FirstOrDefault(values));
    }

    /// <summary>
    /// The request a followed redirect sends next.
    ///
    /// <para>Only http and https targets are followed, and never from https down to http. A 303
    /// answering anything but HEAD, and a 301 or 302 answering a POST, become a bodiless GET; every
    /// other redirect keeps its method and its body. Leaving the origin (scheme, host and port)
    /// drops every credential header, so a redirect cannot hand them to another host, and the drop
    /// sticks for the rest of the chain (<paramref name="leftOrigin"/>). The hop is marked so the
    /// innermost handler strips any credential a <c>Handlers</c> entry sets on it again, and it is
    /// refused when the <c>HttpClient</c>'s own default headers carry one, since those are merged in
    /// below every handler. No query is ever merged into a target once the chain has left the
    /// origin, so a query-placed key cannot leave either.</para>
    /// </summary>
    static HttpRequestMessage FollowRedirect(
        HttpRequestMessage hop,
        HttpResponseMessage response,
        global::System.Collections.Generic.KeyValuePair<string, string[]>[] sentHeaders,
        global::System.Net.Http.Headers.HttpRequestHeaders defaultHeaders,
        ref bool leftOrigin
    )
    {
        var from = hop.RequestUri!;
        var location = global::System.Linq.Enumerable.First(response.Headers.GetValues("Location"));
        if (!global::System.Uri.TryCreate(from, location.Trim(), out var target))
        {
            throw new RedirectRefusedException("Redirection with an unusable Location header");
        }
        if (
            target.Scheme != global::System.Uri.UriSchemeHttp
            && target.Scheme != global::System.Uri.UriSchemeHttps
        )
        {
            throw new RedirectRefusedException("Redirection to an unsupported scheme");
        }
        if (
            from.Scheme == global::System.Uri.UriSchemeHttps
            && target.Scheme == global::System.Uri.UriSchemeHttp
        )
        {
            throw new RedirectRefusedException("Redirection from https to insecure http");
        }

        var status = (int)response.StatusCode;
        var asGet =
            (status == 303 && hop.Method != global::System.Net.Http.HttpMethod.Head)
            || (
                (status == 301 || status == 302)
                && hop.Method == global::System.Net.Http.HttpMethod.Post
            );
        // `Uri` lowercases the scheme and host and fills in a default port, so `https://a` and
        // `https://A:443` compare equal.
        var sameOrigin =
            from.Scheme == target.Scheme
            && string.Equals(
                from.Host,
                target.Host,
                global::System.StringComparison.OrdinalIgnoreCase
            )
            && from.Port == target.Port;
        if (!sameOrigin)
        {
            leftOrigin = true;
        }
        if (leftOrigin && HasCredentialHeader(defaultHeaders))
        {
            throw new RedirectRefusedException(
                "Redirection off the origin would send default credential headers"
            );
        }
        // The body object itself travels on: a seekable stream rewinds when it is sent again, and
        // one that cannot throws, which `ExecuteOnce` turns into a refusal. Dropping it drops the
        // Content-* headers with it, since they live on the content.
        HttpRequestMessage next = new(
            asGet ? global::System.Net.Http.HttpMethod.Get : hop.Method,
            leftOrigin ? target : WithCredentialQuery(target, from)
        )
        {
            Version = hop.Version,
            Content = asGet ? null : hop.Content,
        };
        foreach (var header in sentHeaders)
        {
            if (leftOrigin && IsRedirectCredentialHeader(header.Key))
            {
                continue;
            }
            // Framing, not a setting: the handler decides it again for the body this hop sends,
            // and refuses a chunked GET with no body at all.
            if (
                string.Equals(
                    header.Key,
                    "Transfer-Encoding",
                    global::System.StringComparison.OrdinalIgnoreCase
                )
            )
            {
                continue;
            }
            next.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }
        if (leftOrigin)
        {
            HttpClientPassthroughHandler.DropHeaders(next, RedirectCredentialHeaders);
        }
        return next;
    }

    /// <summary>
    /// A copy of a request's headers as they stand now, each value list copied too, so later
    /// changes to the message do not reach it.
    /// </summary>
    static global::System.Collections.Generic.KeyValuePair<string, string[]>[] SnapshotHeaders(
        HttpRequestMessage request
    )
    {
        var headers =
            new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<
                string,
                string[]
            >>();
        foreach (var header in request.Headers)
        {
            headers.Add(
                new global::System.Collections.Generic.KeyValuePair<string, string[]>(
                    header.Key,
                    global::System.Linq.Enumerable.ToArray(header.Value)
                )
            );
        }
        return headers.ToArray();
    }

    /// <summary>
    /// Whether the <c>HttpClient</c>'s default headers hold a header a credential can ride in.
    /// </summary>
    static bool HasCredentialHeader(global::System.Net.Http.Headers.HttpRequestHeaders headers)
    {
        foreach (var name in RedirectCredentialHeaders)
        {
            if (headers.TryGetValues(name, out _))
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Whether a header is one a redirect off the origin must drop.
    /// </summary>
    static bool IsRedirectCredentialHeader(string name)
    {
        foreach (var credential in RedirectCredentialHeaders)
        {
            if (string.Equals(name, credential, global::System.StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// The same-origin target with the query credentials of the URL it was redirected from: a
    /// relative <c>Location</c> (<c>/v2/x</c>) cannot carry them, and that origin was sent them
    /// already. A key the target sets itself keeps the target's value.
    /// </summary>
    static global::System.Uri WithCredentialQuery(
        global::System.Uri target,
        global::System.Uri from
    )
    {
        if (RedirectCredentialQueryKeys.Length == 0 || from.Query.Length <= 1)
        {
            return target;
        }

        var targetKeys = new global::System.Collections.Generic.HashSet<string>();
        if (target.Query.Length > 1)
        {
            foreach (var pair in target.Query.Substring(1).Split('&'))
            {
                targetKeys.Add(QueryPairKey(pair));
            }
        }
        var carried = new global::System.Collections.Generic.List<string>();
        foreach (var pair in from.Query.Substring(1).Split('&'))
        {
            var key = QueryPairKey(pair);
            if (
                global::System.Array.IndexOf(RedirectCredentialQueryKeys, key) >= 0
                && !targetKeys.Contains(key)
            )
            {
                carried.Add(pair);
            }
        }
        if (carried.Count == 0)
        {
            return target;
        }

        var query = target.Query.Length > 1 ? target.Query.Substring(1) + "&" : "";
        return new global::System.Uri(
            target.GetLeftPart(global::System.UriPartial.Path)
                + "?"
                + query
                + string.Join("&", carried)
        );
    }

    /// <summary>
    /// The decoded key of one <c>key=value</c> query pair, so <c>api%5Fkey</c> reads as <c>api_key</c>.
    /// </summary>
    static string QueryPairKey(string pair) =>
        global::System.Uri.UnescapeDataString(pair.Split('=')[0].Replace('+', ' '));

    /// <summary>
    /// Whether a send failed because its body was a stream that had already been read and cannot
    /// seek back, which is what <c>StreamContent</c> throws when it is sent a second time.
    /// </summary>
    static bool IsUnreplayableBody(Exception e)
    {
        for (Exception? current = e; current != null; current = current.InnerException)
        {
            if (current is global::System.InvalidOperationException)
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Disposes a redirect hop's message, but not the body it shares with the first one, which is
    /// disposed with that message once every hop is done.
    /// </summary>
    static void ReleaseHop(HttpRequestMessage hop, HttpRequestMessage first)
    {
        if (ReferenceEquals(hop, first))
        {
            return;
        }
        hop.Content = null;
        hop.Dispose();
    }

    static TimeSpan ComputeRetryBackoff(int retries, HttpResponse? response)
    {
        // The API's wait is taken only when it is a finite, positive number of milliseconds up to a
        // minute. Anything else (NaN, infinity, a negative or past value, one too large for a
        // `TimeSpan`) falls through to the backoff below, so a malformed header can neither throw
        // here nor stall the client.
        var apiBackoffMs = ParseRetryAfterMsHeader(response) ?? ParseRetryAfterHeader(response);
        if (apiBackoffMs is double milliseconds && milliseconds > 0 && milliseconds <= 60_000)
        {
            return global::System.TimeSpan.FromMilliseconds(milliseconds);
        }

        // Apply exponential backoff, but not more than the max.
        var backoffSeconds = global::System.Math.Min(
            0.5 * global::System.Math.Pow(2.0, retries - 1),
            8.0
        );
        var jitter = 1.0 - 0.25 * Random.NextDouble();
        return global::System.TimeSpan.FromSeconds(backoffSeconds * jitter);
    }

    /// <summary>
    /// The <c>Retry-After-Ms</c> header as milliseconds, unchecked: <see cref="ComputeRetryBackoff"/>
    /// decides whether the value is usable.
    /// </summary>
    static double? ParseRetryAfterMsHeader(HttpResponse? response)
    {
        IEnumerable<string>? headerValues = null;
        response?.TryGetHeaderValues("Retry-After-Ms", out headerValues);
        var headerValue =
            headerValues == null
                ? null
                : global::System.Linq.Enumerable.FirstOrDefault(headerValues);
        if (headerValue == null)
        {
            return null;
        }

        // Header numbers use `.` whatever the process culture; a culture parse misreads `0.2` on de-DE.
        if (
            double.TryParse(
                headerValue,
                global::System.Globalization.NumberStyles.Float,
                global::System.Globalization.CultureInfo.InvariantCulture,
                out var retryAfterMs
            )
        )
        {
            return retryAfterMs;
        }

        return null;
    }

    /// <summary>
    /// The <c>Retry-After</c> header, seconds or an HTTP-date, as milliseconds from now, unchecked:
    /// <see cref="ComputeRetryBackoff"/> decides whether the value is usable.
    /// </summary>
    static double? ParseRetryAfterHeader(HttpResponse? response)
    {
        IEnumerable<string>? headerValues = null;
        response?.TryGetHeaderValues("Retry-After", out headerValues);
        var headerValue =
            headerValues == null
                ? null
                : global::System.Linq.Enumerable.FirstOrDefault(headerValues);
        if (headerValue == null)
        {
            return null;
        }

        if (
            double.TryParse(
                headerValue,
                global::System.Globalization.NumberStyles.Float,
                global::System.Globalization.CultureInfo.InvariantCulture,
                out var retryAfterSeconds
            )
        )
        {
            return retryAfterSeconds * 1000;
        }
        // An HTTP-date is RFC 1123 in GMT, never the process culture's date format.
        else if (
            global::System.DateTimeOffset.TryParseExact(
                headerValue,
                "r",
                global::System.Globalization.CultureInfo.InvariantCulture,
                global::System.Globalization.DateTimeStyles.AssumeUniversal,
                out var retryAfterDate
            )
        )
        {
            // Any two `DateTimeOffset`s are under 10,000 years apart, which a `TimeSpan` holds.
            return (retryAfterDate - global::System.DateTimeOffset.Now).TotalMilliseconds;
        }

        return null;
    }

    static bool ShouldRetry(HttpResponse response)
    {
        // A success is never sent again, whatever `X-Should-Retry` says: the server has done the
        // work, and resending would do it twice and throw the result away.
        if (response.IsSuccessStatusCode)
        {
            return false;
        }

        if (
            response.TryGetHeaderValues("X-Should-Retry", out var headerValues)
            && bool.TryParse(
                global::System.Linq.Enumerable.FirstOrDefault(headerValues),
                out var shouldRetry
            )
        )
        {
            // If the server explicitly says whether to retry, then we obey.
            return shouldRetry;
        }

        return (int)response.StatusCode switch
        {
            // Retry on request timeouts
            408
            or
            // Retry on lock timeouts
            409
            or
            // Retry on rate limits
            429
            or
            // Retry internal errors
            >= 500 => true,
            _ => false,
        };
    }

    static bool ShouldRetry(Exception e)
    {
        // A refused redirect would be answered the same way again.
        if (e is RedirectRefusedException)
        {
            return false;
        }

        return e is IOException || e is StraddleApiIOException;
    }

    public void Dispose() => this._options.DisposeHttpResources();

    public StraddleApiClientWithRawResponse()
    {
        _options = new();

        _accounts = new(() => new AccountServiceWithRawResponse(this));
        _capabilityRequests = new(() => new CapabilityRequestServiceWithRawResponse(this));
        _linkedBankAccounts = new(() => new LinkedBankAccountServiceWithRawResponse(this));
        _organizations = new(() => new OrganizationServiceWithRawResponse(this));
        _representatives = new(() => new RepresentativeServiceWithRawResponse(this));
        _bridge = new(() => new BridgeServiceWithRawResponse(this));
        _customers = new(() => new CustomerServiceWithRawResponse(this));
        _paykeys = new(() => new PaykeyServiceWithRawResponse(this));
        _charges = new(() => new ChargeServiceWithRawResponse(this));
        _fundingEvents = new(() => new FundingEventServiceWithRawResponse(this));
        _payments = new(() => new PaymentServiceWithRawResponse(this));
        _payouts = new(() => new PayoutServiceWithRawResponse(this));
        _accountSettings = new(() => new AccountSettingServiceWithRawResponse(this));
        _webhooks = new(() => new WebhookServiceWithRawResponse(this));
    }

    public StraddleApiClientWithRawResponse(ClientOptions options)
        : this()
    {
        _options = options;
    }
}
