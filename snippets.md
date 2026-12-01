# Straddle Api C# Snippets

```csharp
using Straddle;
using Straddle.Models.Accounts;

// Configured using the BEARER environment variable
var client = new StraddleApiClient();

var result = await client.Accounts.List(new AccountListParams());
```
