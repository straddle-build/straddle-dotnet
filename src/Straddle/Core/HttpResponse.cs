using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading.Tasks;
using Straddle.Exceptions;
using Threading = System.Threading;

namespace Straddle.Core;

public class HttpResponse : IDisposable
{
    public required HttpResponseMessage RawMessage { get; init; }

    public IEnumerable<KeyValuePair<string, IEnumerable<string>>> Headers
    {
        get { return RawMessage.Headers; }
    }

    public bool IsSuccessStatusCode
    {
        get { return RawMessage.IsSuccessStatusCode; }
    }

    public HttpStatusCode StatusCode
    {
        get { return RawMessage.StatusCode; }
    }

    public Threading::CancellationToken CancellationToken { get; init; } = default;

    // The attempt's deadline: its timeout timer, and the source linking that timer to the caller's
    // token, which is `CancellationToken`. Owned here rather than by the send so the timer keeps
    // running while a buffered body is read, and disposed with the response.
    Threading::CancellationTokenSource? _timeoutSource;
    Threading::CancellationTokenSource? _deadlineSource;

    // A body read whole is kept, so a second read sees it again rather than a drained stream. It is
    // held in a box a typed response shares with the response it wraps, because the typed one's
    // deserializer reads the inner one.
    sealed class BodyCache
    {
        internal byte[]? Bytes;
    }

    BodyCache _body = new();

    // The most a buffered body may hold once decompressed, and the most of an error body that is
    // read before the rest is dropped; neither applies to a stream handed to the caller.
    internal const long MaxBodyBytes = 64L * 1024 * 1024;
    internal const int MaxErrorBodyBytes = 64 * 1024;

    internal void TakeDeadline(
        Threading::CancellationTokenSource timeoutSource,
        Threading::CancellationTokenSource deadlineSource
    )
    {
        this._timeoutSource = timeoutSource;
        this._deadlineSource = deadlineSource;
    }

    // Moves the deadline from the response a typed one wraps, which is never disposed itself.
    internal void TakeDeadline(HttpResponse response)
    {
        this._timeoutSource = response._timeoutSource;
        this._deadlineSource = response._deadlineSource;
        this._body = response._body;
        response._timeoutSource = null;
        response._deadlineSource = null;
    }

    // A stream is read for as long as the caller keeps reading, so its timer stops once the
    // headers are in; the caller's own token still cancels it.
    internal void DisarmDeadline() => this._timeoutSource?.CancelAfter(Threading::Timeout.Infinite);

    public IEnumerable<string> GetHeaderValues(string name) => RawMessage.Headers.GetValues(name);

    public bool TryGetHeaderValues(
        string name,
        [NotNullWhen(true)] out IEnumerable<string>? values
    ) => RawMessage.Headers.TryGetValues(name, out values);

    public sealed override string ToString() => this.RawMessage.ToString();

    public override bool Equals(object? obj)
    {
        if (obj is not HttpResponse other)
        {
            return false;
        }

        return this.RawMessage.Equals(other.RawMessage);
    }

    public override int GetHashCode() => this.RawMessage.GetHashCode();

    public async Task<T> Deserialize<T>(Threading::CancellationToken cancellationToken = default)
    {
        using var cts = Threading::CancellationTokenSource.CreateLinkedTokenSource(
            this.CancellationToken,
            cancellationToken
        );
        try
        {
            using var body = new MemoryStream(
                await this.ReadBody(MaxBodyBytes, false, cts.Token).ConfigureAwait(false),
                false
            );
            return await JsonSerializer
                    .DeserializeAsync<T>(body, ModelBase.SerializerOptions, cts.Token)
                    .ConfigureAwait(false)
                ?? throw new StraddleApiInvalidDataException("Response cannot be null");
        }
        catch (HttpRequestException e)
        {
            throw new StraddleApiIOException("I/O Exception", e);
        }
    }

    // A JSON `null` body decoded for a method whose response may be `null` is the value, not a
    // malformed response, so this returns it where `Deserialize<T>` throws.
    internal async Task<T?> DeserializeNullable<T>(
        Threading::CancellationToken cancellationToken = default
    )
    {
        using var cts = Threading::CancellationTokenSource.CreateLinkedTokenSource(
            this.CancellationToken,
            cancellationToken
        );
        try
        {
            using var body = new MemoryStream(
                await this.ReadBody(MaxBodyBytes, false, cts.Token).ConfigureAwait(false),
                false
            );
            return await JsonSerializer
                .DeserializeAsync<T>(body, ModelBase.SerializerOptions, cts.Token)
                .ConfigureAwait(false);
        }
        catch (HttpRequestException e)
        {
            throw new StraddleApiIOException("I/O Exception", e);
        }
    }

    public async Task<Stream> ReadAsStream(Threading::CancellationToken cancellationToken = default)
    {
        using var cts = Threading::CancellationTokenSource.CreateLinkedTokenSource(
            this.CancellationToken,
            cancellationToken
        );
        if (this._body.Bytes != null)
        {
            return new MemoryStream(this._body.Bytes, false);
        }
        return await RawMessage.Content.ReadAsStreamAsync(
#if NET
            cts.Token
#endif
        ).ConfigureAwait(false);
    }

    public async Task<string> ReadAsString(Threading::CancellationToken cancellationToken = default)
    {
        using var cts = Threading::CancellationTokenSource.CreateLinkedTokenSource(
            this.CancellationToken,
            cancellationToken
        );
        return this.Decode(
            await this.ReadBody(MaxBodyBytes, false, cts.Token).ConfigureAwait(false)
        );
    }

    // The body of an error response, cut off at `MaxErrorBodyBytes`: it only feeds an exception, and
    // a server must not be able to make the client buffer an unbounded one to raise it.
    internal async Task<string> ReadErrorBody(
        Threading::CancellationToken cancellationToken = default
    )
    {
        using var cts = Threading::CancellationTokenSource.CreateLinkedTokenSource(
            this.CancellationToken,
            cancellationToken
        );
        return this.Decode(
            await this.ReadBody(MaxErrorBodyBytes, true, cts.Token).ConfigureAwait(false)
        );
    }

    // Reads the (decompressed) body into memory, up to `limit` bytes. Past the limit it either keeps
    // what fits (`truncate`) or throws, so a huge or endless body cannot exhaust memory. Each read
    // takes the token, so the deadline covers the body and not only the headers.
    async Task<byte[]> ReadBody(
        long limit,
        bool truncate,
        Threading::CancellationToken cancellationToken
    )
    {
        if (this._body.Bytes != null)
        {
            return this._body.Bytes;
        }

        using var stream = await RawMessage
            .Content.ReadAsStreamAsync(
#if NET
                cancellationToken
#endif
            )
            .ConfigureAwait(false);
        using var buffer = new MemoryStream();
        var chunk = new byte[81920];
        var truncated = false;
        while (true)
        {
            // One byte past the room left, so a body of exactly `limit` bytes is not mistaken for a
            // longer one.
            var room = limit - buffer.Length;
            var wanted = (int)Math.Min(chunk.Length, room + 1);
#if NET
            var read = await stream
                .ReadAsync(chunk.AsMemory(0, wanted), cancellationToken)
                .ConfigureAwait(false);
#else
            var read = await stream
                .ReadAsync(chunk, 0, wanted, cancellationToken)
                .ConfigureAwait(false);
#endif
            if (read == 0)
            {
                break;
            }
            if (read > room)
            {
                if (!truncate)
                {
                    throw new StraddleApiIOException(
                        string.Format(
                            "Response body exceeds the {0} MiB limit",
                            MaxBodyBytes / (1024 * 1024)
                        )
                    );
                }
                buffer.Write(chunk, 0, (int)room);
                truncated = true;
                break;
            }
            buffer.Write(chunk, 0, read);
        }

        var body = buffer.ToArray();
        if (!truncated)
        {
            this._body.Bytes = body;
        }
        return body;
    }

    // Decodes a body the way `HttpContent.ReadAsStringAsync` does: the Content-Type charset when it
    // names a known one, UTF-8 otherwise, and a byte order mark over either.
    string Decode(byte[] body)
    {
        global::System.Text.Encoding encoding = global::System.Text.Encoding.UTF8;
        var charset = RawMessage.Content.Headers.ContentType?.CharSet;
        if (!string.IsNullOrEmpty(charset))
        {
            try
            {
                encoding = global::System.Text.Encoding.GetEncoding(charset!.Trim('"'));
            }
            catch (ArgumentException) { }
        }
        using var reader = new StreamReader(new MemoryStream(body, false), encoding, true);
        return reader.ReadToEnd();
    }

    public void Dispose()
    {
        this.RawMessage.Dispose();
        this._deadlineSource?.Dispose();
        this._timeoutSource?.Dispose();
        GC.SuppressFinalize(this);
    }
}

public sealed class HttpResponse<T> : HttpResponse
{
    readonly Func<Threading::CancellationToken, Task<T>> _deserialize;

    internal HttpResponse(Func<Threading::CancellationToken, Task<T>> deserialize)
    {
        this._deserialize = deserialize;
    }

    [SetsRequiredMembers]
    internal HttpResponse(
        HttpResponse response,
        Func<Threading::CancellationToken, Task<T>> deserialize
    )
        : this(deserialize)
    {
        this.RawMessage = response.RawMessage;
        this.CancellationToken = response.CancellationToken;
        this.TakeDeadline(response);
    }

    public async Task<T> Deserialize(Threading::CancellationToken cancellationToken = default)
    {
        // Awaited inside the `using`: returning the task would dispose the linked source while the
        // body is still being read, and a disposed source never cancels.
        using var cts = Threading::CancellationTokenSource.CreateLinkedTokenSource(
            this.CancellationToken,
            cancellationToken
        );
        return await this._deserialize(cts.Token).ConfigureAwait(false);
    }
}

public sealed class StreamingHttpResponse<T> : HttpResponse
{
    readonly Func<Threading::CancellationToken, IAsyncEnumerable<T>> _enumerate;

    internal StreamingHttpResponse(
        Func<Threading::CancellationToken, IAsyncEnumerable<T>> enumerate
    )
    {
        this._enumerate = enumerate;
    }

    [SetsRequiredMembers]
    internal StreamingHttpResponse(
        HttpResponse response,
        Func<Threading::CancellationToken, IAsyncEnumerable<T>> enumerate
    )
        : this(enumerate)
    {
        this.RawMessage = response.RawMessage;
        this.CancellationToken = response.CancellationToken;
        this.TakeDeadline(response);
        this.DisarmDeadline();
    }

    public async IAsyncEnumerable<T> Enumerate(
        [EnumeratorCancellationAttribute] Threading::CancellationToken cancellationToken = default
    )
    {
        using var cts = Threading::CancellationTokenSource.CreateLinkedTokenSource(
            this.CancellationToken,
            cancellationToken
        );
        await foreach (var item in this._enumerate(cts.Token))
        {
            yield return item;
        }
    }
}
