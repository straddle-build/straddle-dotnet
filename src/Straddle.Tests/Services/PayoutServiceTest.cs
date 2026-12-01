namespace Straddle.Tests.Services;

/// <summary>
/// Smoke tests for <c>client.Payouts</c>. They skip unless <c>TEST_API_BASE_URL</c> is set; see
/// <c>SmokeSupport.cs</c> for how to run them.
/// </summary>
[global::Xunit.Trait("Category", "ScalarSmoke")]
public sealed class PayoutServiceTest
{
    [global::Xunit.Fact(DisplayName = "create: required params")]
    public global::System.Threading.Tasks.Task CreateRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "payouts.create:required",
            "create",
            "/v1/payouts",
            static async (client, cancellationToken) =>
            {
                _ = await client.Payouts.Create(
                    new global::Straddle.Models.Payouts.PayoutCreateParams
                    {
                        Amount = 10000,
                        Currency = "USD",
                        Description = "Vendor invoice payment",
                        Device = new global::Straddle.Models.Charges.PaymentDevice
                        {
                            IPAddress = "192.168.1.1",
                        },
                        ExternalID = "smoke",
                        Paykey = "smoke",
                        PaymentDate = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "create: all params")]
    public global::System.Threading.Tasks.Task CreateAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "payouts.create:all",
            "create",
            "/v1/payouts",
            static async (client, cancellationToken) =>
            {
                _ = await client.Payouts.Create(
                    new global::Straddle.Models.Payouts.PayoutCreateParams
                    {
                        Amount = 10000,
                        Currency = "USD",
                        Description = "Vendor invoice payment",
                        Device = new global::Straddle.Models.Charges.PaymentDevice
                        {
                            IPAddress = "192.168.1.1",
                        },
                        ExternalID = "smoke",
                        Paykey = "smoke",
                        PaymentDate = "smoke",
                        Config = new global::Straddle.Models.Charges.PayoutConfiguration(),
                        CorrelationID = "smoke",
                        IdempotencyKey = "smoke",
                        Metadata = null,
                        RequestID = "smoke",
                        StraddleAccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "retrieve: required params")]
    public global::System.Threading.Tasks.Task RetrieveRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "payouts.retrieve:required",
            "retrieve",
            "/v1/payouts/{id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.Payouts.Retrieve(
                    new global::Straddle.Models.Payouts.PayoutRetrieveParams { ID = "smoke" },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "retrieve: all params")]
    public global::System.Threading.Tasks.Task RetrieveAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "payouts.retrieve:all",
            "retrieve",
            "/v1/payouts/{id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.Payouts.Retrieve(
                    new global::Straddle.Models.Payouts.PayoutRetrieveParams
                    {
                        ID = "smoke",
                        CorrelationID = "smoke",
                        RequestID = "smoke",
                        StraddleAccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "update: required params")]
    public global::System.Threading.Tasks.Task UpdateRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "payouts.update:required",
            "update",
            "/v1/payouts/{id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.Payouts.Update(
                    new global::Straddle.Models.Payouts.PayoutUpdateParams
                    {
                        ID = "smoke",
                        Amount = 10000,
                        Description = null,
                        PaymentDate = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "update: all params")]
    public global::System.Threading.Tasks.Task UpdateAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "payouts.update:all",
            "update",
            "/v1/payouts/{id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.Payouts.Update(
                    new global::Straddle.Models.Payouts.PayoutUpdateParams
                    {
                        ID = "smoke",
                        Amount = 10000,
                        Description = null,
                        PaymentDate = "smoke",
                        CorrelationID = "smoke",
                        IdempotencyKey = "smoke",
                        Metadata = null,
                        RequestID = "smoke",
                        StraddleAccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "cancel: required params")]
    public global::System.Threading.Tasks.Task CancelRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "payouts.cancel:required",
            "cancel",
            "/v1/payouts/{id}/cancel",
            static async (client, cancellationToken) =>
            {
                _ = await client.Payouts.Cancel(
                    new global::Straddle.Models.Payouts.PayoutCancelParams { ID = "smoke" },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "cancel: all params")]
    public global::System.Threading.Tasks.Task CancelAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "payouts.cancel:all",
            "cancel",
            "/v1/payouts/{id}/cancel",
            static async (client, cancellationToken) =>
            {
                _ = await client.Payouts.Cancel(
                    new global::Straddle.Models.Payouts.PayoutCancelParams
                    {
                        ID = "smoke",
                        CorrelationID = "smoke",
                        IdempotencyKey = "smoke",
                        Reason = null,
                        RequestID = "smoke",
                        StraddleAccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "hold: required params")]
    public global::System.Threading.Tasks.Task HoldRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "payouts.hold:required",
            "hold",
            "/v1/payouts/{id}/hold",
            static async (client, cancellationToken) =>
            {
                _ = await client.Payouts.Hold(
                    new global::Straddle.Models.Payouts.PayoutHoldParams { ID = "smoke" },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "hold: all params")]
    public global::System.Threading.Tasks.Task HoldAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "payouts.hold:all",
            "hold",
            "/v1/payouts/{id}/hold",
            static async (client, cancellationToken) =>
            {
                _ = await client.Payouts.Hold(
                    new global::Straddle.Models.Payouts.PayoutHoldParams
                    {
                        ID = "smoke",
                        CorrelationID = "smoke",
                        IdempotencyKey = "smoke",
                        Reason = null,
                        RequestID = "smoke",
                        StraddleAccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "listUnmasked: required params")]
    public global::System.Threading.Tasks.Task ListUnmaskedRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "payouts.listUnmasked:required",
            "listUnmasked",
            "/v1/payouts/{id}/unmask",
            static async (client, cancellationToken) =>
            {
                _ = await client.Payouts.ListUnmasked(
                    new global::Straddle.Models.Payouts.PayoutListUnmaskedParams { ID = "smoke" },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "listUnmasked: all params")]
    public global::System.Threading.Tasks.Task ListUnmaskedAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "payouts.listUnmasked:all",
            "listUnmasked",
            "/v1/payouts/{id}/unmask",
            static async (client, cancellationToken) =>
            {
                _ = await client.Payouts.ListUnmasked(
                    new global::Straddle.Models.Payouts.PayoutListUnmaskedParams
                    {
                        ID = "smoke",
                        CorrelationID = "smoke",
                        RequestID = "smoke",
                        StraddleAccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "release: required params")]
    public global::System.Threading.Tasks.Task ReleaseRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "payouts.release:required",
            "release",
            "/v1/payouts/{id}/release",
            static async (client, cancellationToken) =>
            {
                _ = await client.Payouts.Release(
                    new global::Straddle.Models.Payouts.PayoutReleaseParams { ID = "smoke" },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "release: all params")]
    public global::System.Threading.Tasks.Task ReleaseAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "payouts.release:all",
            "release",
            "/v1/payouts/{id}/release",
            static async (client, cancellationToken) =>
            {
                _ = await client.Payouts.Release(
                    new global::Straddle.Models.Payouts.PayoutReleaseParams
                    {
                        ID = "smoke",
                        CorrelationID = "smoke",
                        IdempotencyKey = "smoke",
                        Reason = null,
                        RequestID = "smoke",
                        StraddleAccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "resubmit: required params")]
    public global::System.Threading.Tasks.Task ResubmitRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "payouts.resubmit:required",
            "resubmit",
            "/v1/payouts/{id}/resubmit",
            static async (client, cancellationToken) =>
            {
                _ = await client.Payouts.Resubmit(
                    new global::Straddle.Models.Payouts.PayoutResubmitParams { ID = "smoke" },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "resubmit: all params")]
    public global::System.Threading.Tasks.Task ResubmitAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "payouts.resubmit:all",
            "resubmit",
            "/v1/payouts/{id}/resubmit",
            static async (client, cancellationToken) =>
            {
                _ = await client.Payouts.Resubmit(
                    new global::Straddle.Models.Payouts.PayoutResubmitParams
                    {
                        ID = "smoke",
                        CorrelationID = "smoke",
                        Description = null,
                        ExternalID = null,
                        IdempotencyKey = "smoke",
                        PaymentDate = null,
                        RequestID = "smoke",
                        StraddleAccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "uploadAuthorizationProof: required params")]
    public global::System.Threading.Tasks.Task UploadAuthorizationProofRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "payouts.uploadAuthorizationProof:required",
            "uploadAuthorizationProof",
            "/v1/payouts/{id}/authorization",
            static async (client, cancellationToken) =>
            {
                _ = await client.Payouts.UploadAuthorizationProof(
                    new global::Straddle.Models.Payouts.PayoutUploadAuthorizationProofParams
                    {
                        ID = "smoke",
                        File = new global::System.IO.MemoryStream(
                            global::System.Text.Encoding.UTF8.GetBytes("smoke")
                        ),
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "uploadAuthorizationProof: all params")]
    public global::System.Threading.Tasks.Task UploadAuthorizationProofAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "payouts.uploadAuthorizationProof:all",
            "uploadAuthorizationProof",
            "/v1/payouts/{id}/authorization",
            static async (client, cancellationToken) =>
            {
                _ = await client.Payouts.UploadAuthorizationProof(
                    new global::Straddle.Models.Payouts.PayoutUploadAuthorizationProofParams
                    {
                        ID = "smoke",
                        File = new global::System.IO.MemoryStream(
                            global::System.Text.Encoding.UTF8.GetBytes("smoke")
                        ),
                        CorrelationID = "smoke",
                        IdempotencyKey = "smoke",
                        RequestID = "smoke",
                        StraddleAccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );
}
