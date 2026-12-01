namespace Straddle.Tests.Services;

/// <summary>
/// Smoke tests for <c>client.Bridge</c>. They skip unless <c>TEST_API_BASE_URL</c> is set; see
/// <c>SmokeSupport.cs</c> for how to run them.
/// </summary>
[global::Xunit.Trait("Category", "ScalarSmoke")]
public sealed class BridgeServiceTest
{
    [global::Xunit.Fact(DisplayName = "createBankAccountPaykey: required params")]
    public global::System.Threading.Tasks.Task CreateBankAccountPaykeyRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "bridge.createBankAccountPaykey:required",
            "createBankAccountPaykey",
            "/v1/bridge/bank_account",
            static async (client, cancellationToken) =>
            {
                _ = await client.Bridge.CreateBankAccountPaykey(
                    new global::Straddle.Models.Bridge.BridgeCreateBankAccountPaykeyParams
                    {
                        AccountNumber = "smoke",
                        AccountType = global::Straddle.Models.Bridge.AccountType.Checking,
                        CustomerID = "smoke",
                        RoutingNumber = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "createBankAccountPaykey: all params")]
    public global::System.Threading.Tasks.Task CreateBankAccountPaykeyAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "bridge.createBankAccountPaykey:all",
            "createBankAccountPaykey",
            "/v1/bridge/bank_account",
            static async (client, cancellationToken) =>
            {
                _ = await client.Bridge.CreateBankAccountPaykey(
                    new global::Straddle.Models.Bridge.BridgeCreateBankAccountPaykeyParams
                    {
                        AccountNumber = "smoke",
                        AccountType = global::Straddle.Models.Bridge.AccountType.Checking,
                        CustomerID = "smoke",
                        RoutingNumber = "smoke",
                        Config = new global::Straddle.Models.Bridge.PaykeyConfiguration(),
                        CorrelationID = "smoke",
                        ExternalID = null,
                        IdempotencyKey = "smoke",
                        Metadata = null,
                        RequestID = "smoke",
                        StraddleAccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "createPlaidPaykey: required params")]
    public global::System.Threading.Tasks.Task CreatePlaidPaykeyRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "bridge.createPlaidPaykey:required",
            "createPlaidPaykey",
            "/v1/bridge/plaid",
            static async (client, cancellationToken) =>
            {
                _ = await client.Bridge.CreatePlaidPaykey(
                    new global::Straddle.Models.Bridge.BridgeCreatePlaidPaykeyParams
                    {
                        CustomerID = "smoke",
                        PlaidToken = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "createPlaidPaykey: all params")]
    public global::System.Threading.Tasks.Task CreatePlaidPaykeyAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "bridge.createPlaidPaykey:all",
            "createPlaidPaykey",
            "/v1/bridge/plaid",
            static async (client, cancellationToken) =>
            {
                _ = await client.Bridge.CreatePlaidPaykey(
                    new global::Straddle.Models.Bridge.BridgeCreatePlaidPaykeyParams
                    {
                        CustomerID = "smoke",
                        PlaidToken = "smoke",
                        Config = new global::Straddle.Models.Bridge.PaykeyConfiguration(),
                        CorrelationID = "smoke",
                        ExternalID = null,
                        IdempotencyKey = "smoke",
                        Metadata = null,
                        RequestID = "smoke",
                        StraddleAccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "createQuilttPaykey: required params")]
    public global::System.Threading.Tasks.Task CreateQuilttPaykeyRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "bridge.createQuilttPaykey:required",
            "createQuilttPaykey",
            "/v1/bridge/quiltt",
            static async (client, cancellationToken) =>
            {
                _ = await client.Bridge.CreateQuilttPaykey(
                    new global::Straddle.Models.Bridge.BridgeCreateQuilttPaykeyParams
                    {
                        CustomerID = "smoke",
                        QuilttToken = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "createQuilttPaykey: all params")]
    public global::System.Threading.Tasks.Task CreateQuilttPaykeyAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "bridge.createQuilttPaykey:all",
            "createQuilttPaykey",
            "/v1/bridge/quiltt",
            static async (client, cancellationToken) =>
            {
                _ = await client.Bridge.CreateQuilttPaykey(
                    new global::Straddle.Models.Bridge.BridgeCreateQuilttPaykeyParams
                    {
                        CustomerID = "smoke",
                        QuilttToken = "smoke",
                        Config = new global::Straddle.Models.Bridge.PaykeyConfiguration(),
                        CorrelationID = "smoke",
                        ExternalID = null,
                        IdempotencyKey = "smoke",
                        Metadata = null,
                        RequestID = "smoke",
                        StraddleAccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "createToken: required params")]
    public global::System.Threading.Tasks.Task CreateTokenRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "bridge.createToken:required",
            "createToken",
            "/v1/bridge/initialize",
            static async (client, cancellationToken) =>
            {
                _ = await client.Bridge.CreateToken(
                    new global::Straddle.Models.Bridge.BridgeCreateTokenParams
                    {
                        CustomerID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "createToken: all params")]
    public global::System.Threading.Tasks.Task CreateTokenAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "bridge.createToken:all",
            "createToken",
            "/v1/bridge/initialize",
            static async (client, cancellationToken) =>
            {
                _ = await client.Bridge.CreateToken(
                    new global::Straddle.Models.Bridge.BridgeCreateTokenParams
                    {
                        CustomerID = "smoke",
                        Config = new global::Straddle.Models.Bridge.PaykeyConfiguration(),
                        CorrelationID = "smoke",
                        ExternalID = null,
                        IdempotencyKey = "smoke",
                        RequestID = "smoke",
                        StraddleAccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );
}
