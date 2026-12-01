using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Web;

namespace Straddle.Core;

public abstract record class ParamsBase
{
    static readonly IReadOnlyDictionary<string, string> defaultHeaders;

    static ParamsBase()
    {
        var runtime = GetRuntime();
        var headers = new Dictionary<string, string>
        {
            ["User-Agent"] = GetUserAgent(),
            ["X-Scalar-Arch"] = GetOSArch(),
            ["X-Scalar-Lang"] = "csharp",
            ["X-Scalar-OS"] = GetOS(),
            ["X-Scalar-Package-Version"] = GetPackageVersion(),
            ["X-Scalar-Runtime"] = runtime.Name,
            ["X-Scalar-Runtime-Version"] = runtime.Version,
        };

        var customHeadersEnv = Environment.GetEnvironmentVariable("STRADDLE_CUSTOM_HEADERS");
        if (customHeadersEnv != null)
        {
            foreach (var line in customHeadersEnv.Split('\n'))
            {
                var colon = line.IndexOf(':');
                if (colon >= 0)
                {
                    headers[line.Substring(0, colon).Trim()] = line.Substring(colon + 1).Trim();
                }
            }
        }

        defaultHeaders = headers;
    }

    private protected JsonDictionary _rawQueryData = new();

    private protected JsonDictionary _rawHeaderData = new();

    protected ParamsBase(ParamsBase paramsBase)
    {
        this._rawHeaderData = new(paramsBase._rawHeaderData);
        this._rawQueryData = new(paramsBase._rawQueryData);
    }

    public IReadOnlyDictionary<string, JsonElement> RawQueryData
    {
        get { return this._rawQueryData.Freeze(); }
    }

    public IReadOnlyDictionary<string, JsonElement> RawHeaderData
    {
        get { return this._rawHeaderData.Freeze(); }
    }

    public abstract Uri Url(ClientOptions options);

    protected static void AddQueryElementToCollection(
        NameValueCollection collection,
        string key,
        JsonElement element
    )
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Undefined:
            case JsonValueKind.Null:
                collection.Add(key, "");
                break;
            case JsonValueKind.String:
            case JsonValueKind.Number:
                collection.Add(key, element.ToString());
                break;
            case JsonValueKind.True:
                collection.Add(key, "true");
                break;
            case JsonValueKind.False:
                collection.Add(key, "false");
                break;
            case JsonValueKind.Object:
                foreach (var item in element.EnumerateObject())
                {
                    AddQueryElementToCollection(
                        collection,
                        string.Format("{0}[{1}]", key, item.Name),
                        item.Value
                    );
                }
                break;
            case JsonValueKind.Array:
                // Each element is URL-encoded on its own and the encoded elements are joined with a
                // literal `,`, so an element holding a comma stays one element on the server.
                // `QueryString` recognizes the joined value and sends it without encoding it again.
                var encodedItems = string.Join(
                    ",",
                    Enumerable.Select(
                        Enumerable.Select(
                            element.EnumerateArray(),
                            x =>
                                x.ValueKind switch
                                {
                                    JsonValueKind.Null => "",
                                    JsonValueKind.True => "true",
                                    JsonValueKind.False => "false",
                                    // `GetString()` throws on any element that is not a string, so an
                                    // array of numbers or of objects reached the wire as an exception
                                    // rather than as a query value. `ToString()` renders a number as
                                    // its digits and an object as its JSON text, and returns the same
                                    // text `GetString()` does for a string.
                                    JsonValueKind.String => x.GetString(),
                                    _ => x.ToString(),
                                }
                        ),
                        item => HttpUtility.UrlEncode(item)
                    )
                );
                collection.Add(key, encodedItems);
                if (collection is EncodedQueryCollection encoded)
                {
                    encoded.MarkEncoded(key, encodedItems);
                }
                break;
        }
    }

    protected static void AddHeaderElementToRequest(
        HttpRequestMessage request,
        string key,
        JsonElement element
    )
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Undefined:
            case JsonValueKind.Null:
                request.Headers.Add(key, "");
                break;
            case JsonValueKind.String:
            case JsonValueKind.Number:
                request.Headers.Add(key, element.ToString());
                break;
            case JsonValueKind.True:
                request.Headers.Add(key, "true");
                break;
            case JsonValueKind.False:
                request.Headers.Add(key, "false");
                break;
            case JsonValueKind.Object:
                foreach (var item in element.EnumerateObject())
                {
                    AddHeaderElementToRequest(
                        request,
                        string.Format("{0}.{1}", key, item.Name),
                        item.Value
                    );
                }
                break;
            case JsonValueKind.Array:
                foreach (var item in element.EnumerateArray())
                {
                    request.Headers.Add(
                        key,
                        item.ValueKind switch
                        {
                            JsonValueKind.Null => "",
                            JsonValueKind.True => "true",
                            JsonValueKind.False => "false",
                            // Same as the query fragments: `GetString()` throws on a non-string
                            // element, so a numeric or object header item threw instead of sending.
                            JsonValueKind.String => item.GetString(),
                            _ => item.ToString(),
                        }
                    );
                }
                break;
        }
    }

    // The query collection `QueryString` builds, plus the values an array fragment has already
    // URL-encoded element by element, each recorded under its key. A mark by value alone would also
    // skip encoding a different parameter whose raw value happens to read the same.
    sealed class EncodedQueryCollection : NameValueCollection
    {
        // Case-insensitive like the collection's own keys, which merge `Tags` into `tags`.
        readonly Dictionary<string, HashSet<string>> _encoded = new(
            StringComparer.OrdinalIgnoreCase
        );

        /// <summary>
        /// Records that <paramref name="value"/>, added under <paramref name="key"/>, is already
        /// URL-encoded.
        /// </summary>
        internal void MarkEncoded(string key, string value)
        {
            if (!_encoded.TryGetValue(key, out var values))
            {
                values = new HashSet<string>(StringComparer.Ordinal);
                _encoded[key] = values;
            }
            values.Add(value);
        }

        /// <summary>
        /// Whether <paramref name="value"/> under <paramref name="key"/> was recorded as encoded.
        /// </summary>
        internal bool IsEncoded(string? key, string value) =>
            key != null && _encoded.TryGetValue(key, out var values) && values.Contains(value);
    }

    internal string QueryString(ClientOptions options)
    {
        EncodedQueryCollection collection = new();
        foreach (var item in this.RawQueryData)
        {
            ParamsBase.AddQueryElementToCollection(collection, item.Key, item.Value);
        }
        StringBuilder sb = new();
        bool first = true;
        foreach (var key in collection.AllKeys)
        {
            foreach (var value in collection.GetValues(key) ?? [])
            {
                if (!first)
                {
                    sb.Append('&');
                }
                first = false;
                sb.Append(HttpUtility.UrlEncode(key));
                sb.Append('=');
                sb.Append(collection.IsEncoded(key, value) ? value : HttpUtility.UrlEncode(value));
            }
        }
        return sb.ToString();
    }

    internal abstract void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options);

    internal virtual HttpContent? BodyContent()
    {
        return null;
    }

    internal static void AddDefaultHeaders(HttpRequestMessage request, ClientOptions options)
    {
        foreach (var header in defaultHeaders)
        {
            request.Headers.Add(header.Key, header.Value);
        }

        if (options.Bearer != null && !request.Headers.Contains("Authorization"))
        {
            request.Headers.Add("Authorization", string.Format("Bearer {0}", options.Bearer));
        }
        // Invariant culture: a de-DE process would otherwise send `60,5`, which is not an HTTP number.
        request.Headers.Add(
            "X-Scalar-Timeout",
            (options.Timeout ?? ClientOptions.DefaultTimeout).TotalSeconds.ToString(
                global::System.Globalization.CultureInfo.InvariantCulture
            )
        );
    }

    // The SDK's name, fixed at generation time rather than read from the client's type name.
    static string GetUserAgent() => $"StraddleApi/C# {GetPackageVersion()}";

    static string GetPackageVersion() =>
        Assembly
            .GetExecutingAssembly()
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
            ?.InformationalVersion
        ?? "unknown";

    static string GetOSArch() =>
        RuntimeInformation.OSArchitecture switch
        {
            Architecture.X86 => "x32",
            Architecture.X64 => "x64",
            Architecture.Arm => "arm",
            Architecture.Arm64 => "arm64",
#if !NETSTANDARD2_0
            Architecture.Armv6 => "arm64",
            Architecture.Wasm
            or Architecture.S390x
            or Architecture.LoongArch64
            or Architecture.Ppc64le => $"other:{RuntimeInformation.OSArchitecture}",
#endif
            _ => "unknown",
        };

    static string GetOS()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return "Windows";
        }
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            return "MacOS";
        }
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            return "Linux";
        }
        return $"Other:{RuntimeInformation.OSDescription}";
    }

    static Runtime GetRuntime()
    {
        var runtimeDescription = RuntimeInformation.FrameworkDescription;
        var lastSpaceIndex = runtimeDescription.LastIndexOf(' ');
        if (lastSpaceIndex == -1)
        {
            return new() { Name = runtimeDescription, Version = "unknown" };
        }

        var name = runtimeDescription.Substring(0, lastSpaceIndex).Trim();
        var version = runtimeDescription.Substring(lastSpaceIndex + 1).Trim();
        return new()
        {
            Name = name.Length == 0 ? "unknown" : name,
            Version = version.Length == 0 ? "unknown" : version,
        };
    }

    readonly record struct Runtime
    {
        public string Name { get; init; }

        public string Version { get; init; }
    }
}
