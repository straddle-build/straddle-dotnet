# Straddle Api C# Snippets

```csharp
using Straddle;

// Configured using the BEARER environment variable
var client = new StraddleApiClient();

var page = await client.Customers.List(new global::Straddle.Models.Customers.CustomerListParams { PageNumber = 1, PageSize = 10 });
```
