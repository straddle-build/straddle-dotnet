namespace Straddle.Tests.Services;

/// <summary>
/// Smoke tests for <c>client.Payments</c>. They skip unless <c>TEST_API_BASE_URL</c> is set; see
/// <c>SmokeSupport.cs</c> for how to run them.
/// </summary>
[global::Xunit.Trait("Category", "ScalarSmoke")]
public sealed class PaymentServiceTest
{
    [global::Xunit.Fact(DisplayName = "list: required params")]
    public global::System.Threading.Tasks.Task ListRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "payments.list:required",
            "list",
            "/v1/payments",
            static async (client, cancellationToken) =>
            {
                _ = await client.Payments.List(
                    new global::Straddle.Models.Payments.PaymentListParams(),
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "list: all params")]
    public global::System.Threading.Tasks.Task ListAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "payments.list:all",
            "list",
            "/v1/payments",
            static async (client, cancellationToken) =>
            {
                _ = await client.Payments.List(
                    new global::Straddle.Models.Payments.PaymentListParams
                    {
                        CorrelationID = "smoke",
                        CustomerID = "smoke",
                        DefaultPageSize = 1,
                        DefaultSort = global::Straddle.Models.Payments.DefaultSort.CreatedAt,
                        DefaultSortOrder = global::Straddle.Models.Accounts.AccountSortOrder.Asc,
                        ExternalID = "smoke",
                        FundingID = "smoke",
                        HasRefund = true,
                        HasResubmit = true,
                        IncludeMetadata = true,
                        IsRefund = true,
                        IsResubmit = true,
                        MaxAmount = 1,
                        MaxCreatedAt = global::System.DateTimeOffset.UnixEpoch,
                        MaxEffectiveAt = global::System.DateTimeOffset.UnixEpoch,
                        MaxPaymentDate = "smoke",
                        MaxUpdatedAt = global::System.DateTimeOffset.UnixEpoch,
                        MinAmount = 1,
                        MinCreatedAt = global::System.DateTimeOffset.UnixEpoch,
                        MinEffectiveAt = global::System.DateTimeOffset.UnixEpoch,
                        MinPaymentDate = "smoke",
                        MinUpdatedAt = global::System.DateTimeOffset.UnixEpoch,
                        PageNumber = 1,
                        PageSize = 1,
                        Paykey = "smoke",
                        PaykeyID = "smoke",
                        PaymentID = "smoke",
                        PaymentStatus =
                            new global::System.Collections.Generic.List<global::Straddle.Core.ApiEnum<
                                string,
                                global::Straddle.Models.Charges.PaymentStatus
                            >>
                            {
                                global::Straddle.Models.Charges.PaymentStatus.Created,
                            },
                        PaymentType =
                            new global::System.Collections.Generic.List<global::Straddle.Core.ApiEnum<
                                string,
                                global::Straddle.Models.Charges.PaymentType
                            >>
                            {
                                global::Straddle.Models.Charges.PaymentType.Charge,
                            },
                        RequestID = "smoke",
                        SearchText = "smoke",
                        SortBy = global::Straddle.Models.Payments.SortBy.CreatedAt,
                        SortOrder = global::Straddle.Models.Accounts.AccountSortOrder.Asc,
                        StatusReason =
                            new global::System.Collections.Generic.List<global::Straddle.Core.ApiEnum<
                                string,
                                global::Straddle.Models.Bridge.PaymentStatusReason
                            >>
                            {
                                global::Straddle
                                    .Models
                                    .Bridge
                                    .PaymentStatusReason
                                    .InsufficientFunds,
                            },
                        StatusSource =
                            new global::System.Collections.Generic.List<global::Straddle.Core.ApiEnum<
                                string,
                                global::Straddle.Models.Bridge.PaymentStatusSource
                            >>
                            {
                                global::Straddle.Models.Bridge.PaymentStatusSource.Watchtower,
                            },
                        StraddleAccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );
}
