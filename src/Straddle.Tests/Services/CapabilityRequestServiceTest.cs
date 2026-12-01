namespace Straddle.Tests.Services;

/// <summary>
/// Smoke tests for <c>client.CapabilityRequests</c>. They skip unless <c>TEST_API_BASE_URL</c> is set; see
/// <c>SmokeSupport.cs</c> for how to run them.
/// </summary>
[global::Xunit.Trait("Category", "ScalarSmoke")]
public sealed class CapabilityRequestServiceTest
{
    [global::Xunit.Fact(DisplayName = "create: required params")]
    public global::System.Threading.Tasks.Task CreateRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "capabilityRequests.create:required",
            "create",
            "/v1/accounts/{account_id}/capability_requests",
            static async (client, cancellationToken) =>
            {
                _ = await client.CapabilityRequests.Create(
                    new global::Straddle.Models.CapabilityRequests.CapabilityRequestCreateParams
                    {
                        AccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "create: all params")]
    public global::System.Threading.Tasks.Task CreateAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "capabilityRequests.create:all",
            "create",
            "/v1/accounts/{account_id}/capability_requests",
            static async (client, cancellationToken) =>
            {
                _ = await client.CapabilityRequests.Create(
                    new global::Straddle.Models.CapabilityRequests.CapabilityRequestCreateParams
                    {
                        AccountID = "smoke",
                        Businesses = new global::Straddle.Models.CapabilityRequests.Businesses
                        {
                            Enable = true,
                        },
                        Charges =
                            new global::Straddle.Models.CapabilityRequests.CapabilityRequestCreateParamsCharges
                            {
                                DailyAmount = 1,
                                Enable = true,
                                MaxAmount = 1,
                                MonthlyAmount = 1,
                                MonthlyCount = 1,
                            },
                        CorrelationID = "smoke",
                        IdempotencyKey = "smoke",
                        Individuals = new global::Straddle.Models.CapabilityRequests.Individuals
                        {
                            Enable = true,
                        },
                        Internet = new global::Straddle.Models.CapabilityRequests.Internet
                        {
                            Enable = true,
                        },
                        Payouts =
                            new global::Straddle.Models.CapabilityRequests.CapabilityRequestCreateParamsPayouts
                            {
                                DailyAmount = 1,
                                Enable = true,
                                MaxAmount = 1,
                                MonthlyAmount = 1,
                                MonthlyCount = 1,
                            },
                        RequestID = "smoke",
                        SignedAgreement =
                            new global::Straddle.Models.CapabilityRequests.SignedAgreement
                            {
                                Enable = true,
                            },
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "list: required params")]
    public global::System.Threading.Tasks.Task ListRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "capabilityRequests.list:required",
            "list",
            "/v1/accounts/{account_id}/capability_requests",
            static async (client, cancellationToken) =>
            {
                _ = await client.CapabilityRequests.List(
                    new global::Straddle.Models.CapabilityRequests.CapabilityRequestListParams
                    {
                        AccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "list: all params")]
    public global::System.Threading.Tasks.Task ListAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "capabilityRequests.list:all",
            "list",
            "/v1/accounts/{account_id}/capability_requests",
            static async (client, cancellationToken) =>
            {
                _ = await client.CapabilityRequests.List(
                    new global::Straddle.Models.CapabilityRequests.CapabilityRequestListParams
                    {
                        AccountID = "smoke",
                        Category = global::Straddle.Models.CapabilityRequests.Category.PaymentType,
                        CorrelationID = "smoke",
                        PageNumber = 1,
                        PageSize = 1,
                        RequestID = "smoke",
                        SortBy = "smoke",
                        SortOrder = global::Straddle.Models.CapabilityRequests.SortOrder.Asc,
                        Status = global::Straddle.Models.CapabilityRequests.Status.Active,
                        Type = global::Straddle.Models.CapabilityRequests.Type.Charges,
                    },
                    cancellationToken: cancellationToken
                );
            }
        );
}
