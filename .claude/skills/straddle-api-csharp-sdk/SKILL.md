---
name: straddle-api-csharp-sdk
description: "C# SDK for Straddle API. Use when writing C# code that calls Straddle API with the Straddle package: installing it, constructing and authenticating the client, and calling API operations."
---

# Straddle API C# SDK

Generated C# client for Straddle API, published as `Straddle`. Use the generated client instead of hand-writing HTTP requests.

## Install

```sh
dotnet add package Straddle
```

## Client setup and authentication

```csharp
using Straddle;

// Configured using the BEARER environment variable
var client = new StraddleApiClient();
```

Provide credentials using the options below. Environment variables are read automatically when the target runtime supports them:

- `Bearer` (env: `BEARER`) — Send the API key as a bearer token in the `Authorization` header.

## Calling operations

```csharp
using Straddle;

// Configured using the BEARER environment variable
var client = new StraddleApiClient();

var page = await client.Customers.List(new global::Straddle.Models.Customers.CustomerListParams { PageNumber = 1, PageSize = 10 });
```

Method names, parameter shapes, and response types are generated from the API description — do not guess them. Look up the exact call signature in [api.md](../../../api.md) before writing a call.

## Error handling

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

## Requirements

- .NET 8.0 or newer, or any runtime supporting .NET Standard 2.0

## Reference files

- [README.md](../../../README.md) — full feature tour: client options, retries and timeouts.
- [api.md](../../../api.md) — complete catalogue of every operation with request and response types.
