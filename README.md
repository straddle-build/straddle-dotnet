# Straddle .NET SDK

This library provides convenient access to the Straddle API from .NET applications written in C#.

The REST API documentation can be found on [docs.straddle.com](https://docs.straddle.com). The full API of this library can be found in [api.md](https://github.com/straddle-build/straddle-dotnet/blob/main/api.md).

<br />

## Contents

- [Installation](#installation)
- [Usage](#usage)
- [API Reference](https://github.com/straddle-build/straddle-dotnet/blob/main/api.md)
- [Environments and account scoping](#environments-and-account-scoping)
- [Requests and responses](#requests-and-responses)
- [Raw responses](#raw-responses)
- [Authentication](#authentication)
- [Errors](#errors)
- [Client Options](#client-options)
- [Retries and Timeouts](#retries-and-timeouts)
- [Requirements](#requirements)
- [Proxies and environments](#proxies-and-environments)
- [Undocumented API functionality](#undocumented-api-functionality)
- [Reference](#reference)
- [Semantic versioning](#semantic-versioning)
- [Known gaps](#known-gaps)
- [Advanced usage](#advanced-usage)
- [Straddle documentation and support](#straddle-documentation-and-support)

<br />

## Installation

```sh
dotnet add package Straddle
```

<br />

## Usage

```csharp
using Straddle;

// Configured using the BEARER environment variable
var client = new StraddleApiClient();

var page = await client.Customers.List(new global::Straddle.Models.Customers.CustomerListParams { PageNumber = 1, PageSize = 10 });
```

The examples in the following sections assume a `client` configured as shown above.

See the [API reference](https://github.com/straddle-build/straddle-dotnet/blob/main/api.md) for every available operation.

<br />

## Environments and account scoping

Create an API key in the [Straddle Dashboard](https://dashboard.straddle.com) and match it to the selected environment. Sandbox uses `https://sandbox.straddle.com` (the default) and Production uses `https://production.straddle.com`. You can also override the base URL with `STRADDLE_BASE_URL`. See [environments](https://docs.straddle.com/api-reference/environments) and [API authentication](https://docs.straddle.com/api-reference/authentication).

For SaaS platform keys, pass the `Straddle-Account-Id` parameter to select the embedded account you are acting on. Direct accounts and marketplaces omit `Straddle-Account-Id` on customer, paykey, and Bridge calls and supply it only on seller-scoped operations such as charges and payouts. See [platform account scoping](https://docs.straddle.com/guides/embed/api-headers).

For write operations, pass an `Idempotency-Key` (10 to 40 printable ASCII characters) and reuse the same key when retrying a request. Never reuse an idempotency key after a `400` response. See [idempotency](https://docs.straddle.com/api-reference/idempotency).

<br />

## Requests and responses

Each operation takes a `…Params` record and returns a model whose properties are read lazily from the raw JSON response, so an undocumented member costs nothing until it is asked for.

For example, `client.Customers.List` is called with `CustomerListParams` and returns `Task<CustomerSummaryList>`.

Generated XML documentation carries the OpenAPI descriptions where the document supplies them.

<br />

## Raw responses

The methods above deserialize the response and hand back the decoded value. To reach the status code, the headers, or the unparsed body, prefix the call with `WithRawResponse`:

```csharp
var response = await client.WithRawResponse.Customers.List(new global::Straddle.Models.Customers.CustomerListParams { PageNumber = 1, PageSize = 10 });
var statusCode = response.StatusCode;
var headers = response.Headers;

var page = await response.Deserialize();

// The underlying HttpResponseMessage is available as `response.RawMessage`.
```

<br />

## Authentication

Pass credentials to the generated client constructor. Environment variables are read automatically when supported by the target runtime.

| Option | Type | Default | Description |
| --- | --- | --- | --- |
| `Bearer` | `string` | - | Send the API key as a bearer token in the `Authorization` header. Defaults to BEARER. |

Declared schemes:

- `Bearer` bearer token

<br />

## Errors

A non-success response throws a subclass of `StraddleApiApiException`, chosen by the status:

| Status | Exception |
| --- | --- |
| 400 | `StraddleApiBadRequestException` |
| 401 | `StraddleApiUnauthorizedException` |
| 403 | `StraddleApiForbiddenException` |
| 404 | `StraddleApiNotFoundException` |
| 422 | `StraddleApiUnprocessableEntityException` |
| 429 | `StraddleApiRateLimitException` |
| 5xx | `StraddleApi5xxException` |
| others | `StraddleApiUnexpectedStatusCodeException` |

Every 4xx subclass additionally inherits from `StraddleApi4xxException`. Outside that hierarchy:

- `StraddleApiIOException` — transport failures, so a connection error is never mistaken for an API error.
- `StraddleApiInvalidDataException` — a successfully parsed response that does not match the expected type, thrown when the mismatched property is read.
- `StraddleApiException` — base class for every exception above.

```csharp
using System;
using Straddle.Exceptions;

try
{
    var page = await client.Customers.List(new global::Straddle.Models.Customers.CustomerListParams { PageNumber = 1, PageSize = 10 });
}
catch (StraddleApiApiException exception)
{
    Console.WriteLine(exception.StatusCode);
    Console.WriteLine(exception.ResponseBody);
}
```

Documented error statuses: `400`, `401`, `403`, `404`, `422`, `500`.

<br />

## Client Options

Configure the generated client by setting any of these options when you create it.

```csharp
using System;
using Straddle;

// Options are init-only properties on the client.
var client = new StraddleApiClient { MaxRetries = 3, Timeout = TimeSpan.FromSeconds(42) };

// `WithOptions` derives a client or service that differs only in its settings, reusing the
// same connection pool. The original is left untouched.
var patient = client.WithOptions(options => options with { Timeout = TimeSpan.FromMinutes(5) });
```

| Option | Type | Default | Description |
| --- | --- | --- | --- |
| `Bearer` | `string` | `Environment.GetEnvironmentVariable("BEARER")` | Send the API key as a bearer token in the `Authorization` header. |
| `BaseUrl` | `string` | `https://sandbox.straddle.com` | Base URL every request is sent to. Read from STRADDLE_BASE_URL when unset. |
| `MaxRetries` | `int?` | `2` | How many times a retriable failure is retried before the call gives up. |
| `Timeout` | `TimeSpan?` | `TimeSpan.FromMinutes(1)` | How long each request attempt may take. |
| `HttpClient` | `HttpClient` | - | Transport every request goes through; supply your own to change the transport or add a proxy. Build it over a handler with `AllowAutoRedirect = false`: the SDK follows redirects itself and drops credentials when one leaves the API's origin. Set its `Timeout` to `Timeout.InfiniteTimeSpan` so the SDK's own `Timeout` decides, and keep credentials out of its `DefaultRequestHeaders`. |
| `Handlers` | `IReadOnlyList<DelegatingHandler>` | `[]` | Handlers every request passes through before `HttpClient`, the first one outermost; attached on the first request. |
| `ResponseValidation` | `bool` | `false` | Whether response bodies are validated up front instead of when a property is read. |

<br />

## Retries and Timeouts

Generated clients support request timeouts and retry temporary failures such as network errors, 408, 409, 429, and 5xx responses. Retry delays honor `Retry-After` headers when present. Tune the retry and timeout client options shown above, or override them per request.

<br />

## Requirements

- .NET 8.0 or newer, or any runtime supporting .NET Standard 2.0

<br />

## Proxies and environments

### Proxies

Route requests through a proxy by supplying your own `HttpClient`:

```csharp
using System.Net;
using System.Net.Http;
using System.Threading;
using Straddle;

var httpClient = new HttpClient(
    new HttpClientHandler
    {
        Proxy = new WebProxy("https://proxy.example.com:8080"),
        // The SDK follows redirects itself, dropping credentials when one leaves the API's host.
        AllowAutoRedirect = false,
    }
)
{
    Timeout = Timeout.InfiniteTimeSpan,
};

var client = new StraddleApiClient { HttpClient = httpClient };
```

### Environments

Requests go to the `straddle_api_server` environment (`https://sandbox.straddle.com`) by default. `EnvironmentUrl.StraddleApiServer` holds its URL; set `BaseUrl` to send requests anywhere else.

<br />

## Undocumented API functionality

The SDK is typed for the documented API, and still lets you reach past it.

### Parameters

Every `…Params` record has a constructor taking raw header and query dictionaries — plus a body dictionary for operations that send one — alongside the documented properties:

```csharp
using System.Collections.Generic;
using System.Text.Json;
using Straddle.Models.Accounts;

var parameters = new AccountListParams(
    rawHeaderData: new Dictionary<string, JsonElement>
    {
        { "Custom-Header", JsonSerializer.SerializeToElement(42) },
    },
    rawQueryData: new Dictionary<string, JsonElement>
    {
        { "custom_query_param", JsonSerializer.SerializeToElement(42) },
    }
);
```

The same values are readable back through the `RawHeaderData`, `RawQueryData`, and (where present) `RawBodyData` properties.

A `required` property cannot be omitted from an object initializer, so setting one to an undocumented value goes through `FromRawUnchecked`, which takes the same dictionaries and skips the initializer entirely.

### Nested parameters

A nested parameter model — `PaykeyConfiguration`, which `BridgeCreateBankAccountPaykeyParams.Config` holds — takes the same raw-data dictionary in its constructor, for an undocumented property inside it or an undocumented value of a documented one:

```csharp
using System.Collections.Generic;
using System.Text.Json;
using Straddle.Models.Bridge;

var config = new PaykeyConfiguration(
    new Dictionary<string, JsonElement>
    {
        { "custom_nested_param", JsonSerializer.SerializeToElement(42) },
    }
);
```

`FromRawUnchecked` takes the same dictionary and skips the initializer's checks, which is how a nested model's required properties are changed or left out:

```csharp
using System.Collections.Generic;
using System.Text.Json;
using Straddle.Models.Bridge;

var config = PaykeyConfiguration.FromRawUnchecked(
    new Dictionary<string, JsonElement>
    {
        { "required_property", JsonSerializer.SerializeToElement("custom value") },
    }
);
```

Assign the result to `BridgeCreateBankAccountPaykeyParams.Config` as usual.

### Response properties

A model decoded from a JSON object exposes `RawData`, an `IReadOnlyDictionary<string, JsonElement>` holding everything the server sent — including members the document never described:

```csharp
using System.Text.Json;

// `model` is any object-shaped value decoded from a response.
if (model.RawData.TryGetValue("my_custom_key", out JsonElement value))
{
    // Do something with `value`.
}
```

### Response validation

By default a response that does not match the expected type only throws `StraddleApiInvalidDataException` when the mismatched property is read. Call `Validate()` on a decoded model to check the whole body up front, or set `ResponseValidation = true` on the client to validate every response.

<br />

## Reference

See `reference.md` for every generated operation signature, and `snippets.md` for a copyable version of the example above.

<br />

## Semantic versioning

This package follows [SemVer](https://semver.org/spec/v2.0.0.html), with two classes of change released as minor versions rather than major ones:

1. Changes to library internals that are technically public but neither intended nor documented for external use.
2. Changes not expected to affect the vast majority of users in practice.

See `VERSIONING.md` for how versions are chosen and released in this repository.

Open an [issue](https://github.com/straddle-build/straddle-dotnet/issues) if you rely on library internals, or with a question, bug report, or suggestion.

<br />

## Known gaps

Webhook helpers are not generated: deliveries decode into `Straddle.Models.Webhooks.UnwrapWebhookEvent`, but no method parses or verifies one. Verify each delivery's signature yourself before deserializing its body into this type.

<br />

## Advanced usage

See [USAGE.md](./USAGE.md) for advanced client options, raw HTTP responses, proxies, exception types, and response validation.

<br />

## Straddle documentation and support

- [API method reference](./api.md) for every generated method, parameter, and type.
- [Straddle guides](https://docs.straddle.com) for payment flows, sandbox testing, and API concepts.
- [API errors](https://docs.straddle.com/api-reference/errors) for status codes and recovery guidance.
- [Straddle Dashboard](https://dashboard.straddle.com) for API keys, webhooks, and sandbox testing.

Powered by Scalar.
