namespace Straddle.Tests.Services;

/// <summary>
/// Smoke tests for <c>client.Charges</c>. They skip unless <c>TEST_API_BASE_URL</c> is set; see
/// <c>SmokeSupport.cs</c> for how to run them.
/// </summary>
[global::Xunit.Trait("Category", "ScalarSmoke")]
public sealed class ChargeServiceTest
{
    [global::Xunit.Fact(DisplayName = "create: required params")]
    public global::System.Threading.Tasks.Task CreateRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "charges.create:required",
            "create",
            "/v1/charges",
            static async (client, cancellationToken) =>
            {
                _ = await client.Charges.Create(
                    new global::Straddle.Models.Charges.ChargeCreateParams
                    {
                        Amount = 10000,
                        Config = new global::Straddle.Models.Charges.ChargeConfiguration
                        {
                            BalanceCheck = global::Straddle.Models.Charges.BalanceCheckMode.Enabled,
                        },
                        ConsentType = global::Straddle.Models.Charges.ConsentType.Internet,
                        Currency = "USD",
                        Description = "Monthly subscription fee",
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
            "charges.create:all",
            "create",
            "/v1/charges",
            static async (client, cancellationToken) =>
            {
                _ = await client.Charges.Create(
                    new global::Straddle.Models.Charges.ChargeCreateParams
                    {
                        Amount = 10000,
                        Config = new global::Straddle.Models.Charges.ChargeConfiguration
                        {
                            BalanceCheck = global::Straddle.Models.Charges.BalanceCheckMode.Enabled,
                        },
                        ConsentType = global::Straddle.Models.Charges.ConsentType.Internet,
                        Currency = "USD",
                        Description = "Monthly subscription fee",
                        Device = new global::Straddle.Models.Charges.PaymentDevice
                        {
                            IPAddress = "192.168.1.1",
                        },
                        ExternalID = "smoke",
                        Paykey = "smoke",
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

    [global::Xunit.Fact(DisplayName = "retrieve: required params")]
    public global::System.Threading.Tasks.Task RetrieveRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "charges.retrieve:required",
            "retrieve",
            "/v1/charges/{id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.Charges.Retrieve(
                    new global::Straddle.Models.Charges.ChargeRetrieveParams { ID = "smoke" },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "retrieve: all params")]
    public global::System.Threading.Tasks.Task RetrieveAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "charges.retrieve:all",
            "retrieve",
            "/v1/charges/{id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.Charges.Retrieve(
                    new global::Straddle.Models.Charges.ChargeRetrieveParams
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
            "charges.update:required",
            "update",
            "/v1/charges/{id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.Charges.Update(
                    new global::Straddle.Models.Charges.ChargeUpdateParams
                    {
                        ID = "smoke",
                        Amount = 10000,
                        Description = "Monthly subscription fee",
                        PaymentDate = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "update: all params")]
    public global::System.Threading.Tasks.Task UpdateAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "charges.update:all",
            "update",
            "/v1/charges/{id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.Charges.Update(
                    new global::Straddle.Models.Charges.ChargeUpdateParams
                    {
                        ID = "smoke",
                        Amount = 10000,
                        Description = "Monthly subscription fee",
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
            "charges.cancel:required",
            "cancel",
            "/v1/charges/{id}/cancel",
            static async (client, cancellationToken) =>
            {
                _ = await client.Charges.Cancel(
                    new global::Straddle.Models.Charges.ChargeCancelParams { ID = "smoke" },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "cancel: all params")]
    public global::System.Threading.Tasks.Task CancelAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "charges.cancel:all",
            "cancel",
            "/v1/charges/{id}/cancel",
            static async (client, cancellationToken) =>
            {
                _ = await client.Charges.Cancel(
                    new global::Straddle.Models.Charges.ChargeCancelParams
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
            "charges.hold:required",
            "hold",
            "/v1/charges/{id}/hold",
            static async (client, cancellationToken) =>
            {
                _ = await client.Charges.Hold(
                    new global::Straddle.Models.Charges.ChargeHoldParams { ID = "smoke" },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "hold: all params")]
    public global::System.Threading.Tasks.Task HoldAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "charges.hold:all",
            "hold",
            "/v1/charges/{id}/hold",
            static async (client, cancellationToken) =>
            {
                _ = await client.Charges.Hold(
                    new global::Straddle.Models.Charges.ChargeHoldParams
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
            "charges.listUnmasked:required",
            "listUnmasked",
            "/v1/charges/{id}/unmask",
            static async (client, cancellationToken) =>
            {
                _ = await client.Charges.ListUnmasked(
                    new global::Straddle.Models.Charges.ChargeListUnmaskedParams { ID = "smoke" },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "listUnmasked: all params")]
    public global::System.Threading.Tasks.Task ListUnmaskedAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "charges.listUnmasked:all",
            "listUnmasked",
            "/v1/charges/{id}/unmask",
            static async (client, cancellationToken) =>
            {
                _ = await client.Charges.ListUnmasked(
                    new global::Straddle.Models.Charges.ChargeListUnmaskedParams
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

    [global::Xunit.Fact(DisplayName = "refund: required params")]
    public global::System.Threading.Tasks.Task RefundRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "charges.refund:required",
            "refund",
            "/v1/charges/{id}/refund",
            static async (client, cancellationToken) =>
            {
                _ = await client.Charges.Refund(
                    new global::Straddle.Models.Charges.ChargeRefundParams { ID = "smoke" },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "refund: all params")]
    public global::System.Threading.Tasks.Task RefundAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "charges.refund:all",
            "refund",
            "/v1/charges/{id}/refund",
            static async (client, cancellationToken) =>
            {
                _ = await client.Charges.Refund(
                    new global::Straddle.Models.Charges.ChargeRefundParams
                    {
                        ID = "smoke",
                        Amount = 5000,
                        CorrelationID = "smoke",
                        Description = null,
                        ExternalID = null,
                        IdempotencyKey = "smoke",
                        Metadata = null,
                        PaymentDate = null,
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
            "charges.release:required",
            "release",
            "/v1/charges/{id}/release",
            static async (client, cancellationToken) =>
            {
                _ = await client.Charges.Release(
                    new global::Straddle.Models.Charges.ChargeReleaseParams { ID = "smoke" },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "release: all params")]
    public global::System.Threading.Tasks.Task ReleaseAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "charges.release:all",
            "release",
            "/v1/charges/{id}/release",
            static async (client, cancellationToken) =>
            {
                _ = await client.Charges.Release(
                    new global::Straddle.Models.Charges.ChargeReleaseParams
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
            "charges.resubmit:required",
            "resubmit",
            "/v1/charges/{id}/resubmit",
            static async (client, cancellationToken) =>
            {
                _ = await client.Charges.Resubmit(
                    new global::Straddle.Models.Charges.ChargeResubmitParams { ID = "smoke" },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "resubmit: all params")]
    public global::System.Threading.Tasks.Task ResubmitAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "charges.resubmit:all",
            "resubmit",
            "/v1/charges/{id}/resubmit",
            static async (client, cancellationToken) =>
            {
                _ = await client.Charges.Resubmit(
                    new global::Straddle.Models.Charges.ChargeResubmitParams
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
            "charges.uploadAuthorizationProof:required",
            "uploadAuthorizationProof",
            "/v1/charges/{id}/authorization",
            static async (client, cancellationToken) =>
            {
                _ = await client.Charges.UploadAuthorizationProof(
                    new global::Straddle.Models.Charges.ChargeUploadAuthorizationProofParams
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
            "charges.uploadAuthorizationProof:all",
            "uploadAuthorizationProof",
            "/v1/charges/{id}/authorization",
            static async (client, cancellationToken) =>
            {
                _ = await client.Charges.UploadAuthorizationProof(
                    new global::Straddle.Models.Charges.ChargeUploadAuthorizationProofParams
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
