using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Straddle.Tests;

// Shared by every smoke test in this project. Each test calls one SDK method the way the SDK
// exposes it, against the server named by TEST_API_BASE_URL:
//
//   TEST_API_BASE_URL=http://localhost:4010 dotnet test --filter Category=ScalarSmoke
//
// Environment variables:
//   - TEST_API_BASE_URL: the server to call. Unset, every smoke test skips, so a plain
//     `dotnet test` never calls the real API. Credentials come from the variables the client reads.
//   - SCALAR_SMOKE_FILTER: comma-separated needles; only cases whose operation name or path
//     contains one of them run. Empty means no filter.
//   - SCALAR_SMOKE_REPORT_DIR: a directory; each test process appends one JSON line per case it
//     ran to its own file there. The generator uses this to collect per-case results.

/// <summary>The client and the recording helper every generated smoke test goes through.</summary>
internal static class SmokeSupport
{
    /// <summary>
    /// Fingerprint of the case list the generator's smoke runner checks this suite against (written
    /// only for generator tooling). The runner refuses a list whose digest differs, so a list left
    /// by an earlier generation is never trusted.
    /// </summary>
    public const string SmokeCaseListDigest = "54d0f38a26e50fd9";

    /// <summary>How long one case may take, every attempt included, before it is recorded as failed.</summary>
    private static readonly TimeSpan CaseBound = TimeSpan.FromSeconds(35);

    private static readonly string? BaseUrl = NonEmpty(
        Environment.GetEnvironmentVariable("TEST_API_BASE_URL")
    );

    private static readonly string[] Needles = (
        Environment.GetEnvironmentVariable("SCALAR_SMOKE_FILTER") ?? ""
    )
        .Split(',')
        .Select(needle => needle.Trim())
        .Where(needle => needle.Length > 0)
        .ToArray();

    // One file per loaded copy of this class, named by process id and a random token, so no two
    // writers share a file; appends within this process are serialized through `ReportLock`.
    private static readonly string? ReportFile = NonEmpty(
        Environment.GetEnvironmentVariable("SCALAR_SMOKE_REPORT_DIR")
    )
        is { } reportDir
        ? Path.Combine(reportDir, $"{Environment.ProcessId}-{Guid.NewGuid():N}.jsonl")
        : null;

    private static readonly object ReportLock = new();

    /// <summary>
    /// The client every smoke test calls through, built on first use so a plain test run that skips
    /// every case never constructs it. Retries and the per-attempt timeout are stated rather than
    /// inherited, because the client defaults are config-derived and can be zero retries.
    /// </summary>
    private static readonly Lazy<global::Straddle.StraddleApiClient> SharedClient = new(() =>
        new global::Straddle.StraddleApiClient
        {
            BaseUrl = BaseUrl!,
            MaxRetries = 2,
            Timeout = TimeSpan.FromSeconds(10),
        }
    );

    /// <summary>
    /// Runs one smoke case: <paramref name="id"/> is the stable id its result is recorded under,
    /// <paramref name="operation"/> and <paramref name="path"/> the fields the filter matches, and
    /// <paramref name="body"/> the SDK call. A failure is recorded and then rethrown, so xUnit sees it too.
    /// </summary>
    public static async Task Run(
        string id,
        string operation,
        string path,
        Func<global::Straddle.StraddleApiClient, CancellationToken, Task> body
    )
    {
        if (BaseUrl is null)
        {
            global::Xunit.Assert.Skip("TEST_API_BASE_URL is not set.");
        }
        if (
            Needles.Length > 0
            && !Needles.Any(needle => operation.Contains(needle) || path.Contains(needle))
        )
        {
            global::Xunit.Assert.Skip("Not selected by SCALAR_SMOKE_FILTER.");
        }

        var stopwatch = global::System.Diagnostics.Stopwatch.StartNew();
        using var caseCts = CancellationTokenSource.CreateLinkedTokenSource(
            global::Xunit.TestContext.Current.CancellationToken
        );
        caseCts.CancelAfter(CaseBound);
        try
        {
            await body(SharedClient.Value, caseCts.Token);
        }
        catch (OperationCanceledException exception)
            when (caseCts.IsCancellationRequested
                && !global::Xunit.TestContext.Current.CancellationToken.IsCancellationRequested
            )
        {
            var message = $"The case did not finish within {CaseBound.TotalSeconds} s.";
            Record(id, "failed", stopwatch.ElapsedMilliseconds, message);
            throw new TimeoutException(message, exception);
        }
        catch (Exception exception)
        {
            Record(id, "failed", stopwatch.ElapsedMilliseconds, exception.ToString());
            throw;
        }
        Record(id, "passed", stopwatch.ElapsedMilliseconds, null);
    }

    /// <summary>Appends one result line, when a report directory is set.</summary>
    private static void Record(string id, string status, long durationMs, string? error)
    {
        if (ReportFile is null)
            return;
        using var buffer = new MemoryStream();
        using (var writer = new Utf8JsonWriter(buffer))
        {
            writer.WriteStartObject();
            writer.WriteString("id", id);
            writer.WriteString("status", status);
            writer.WriteNumber("durationMs", durationMs);
            if (error is not null)
                writer.WriteString("error", error);
            writer.WriteEndObject();
        }
        var line = Encoding.UTF8.GetString(buffer.ToArray()) + "\n";
        lock (ReportLock)
        {
            File.AppendAllText(ReportFile, line);
        }
    }

    /// <summary>The value, or null when it is null or empty.</summary>
    private static string? NonEmpty(string? value) => string.IsNullOrEmpty(value) ? null : value;
}
