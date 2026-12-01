namespace Straddle.Tests.Services;

/// <summary>
/// Smoke tests for <c>client.Paykeys</c>. They skip unless <c>TEST_API_BASE_URL</c> is set; see
/// <c>SmokeSupport.cs</c> for how to run them.
/// </summary>
[global::Xunit.Trait("Category", "ScalarSmoke")]
public sealed class PaykeyServiceTest
{
    [global::Xunit.Fact(DisplayName = "retrieve: required params")]
    public global::System.Threading.Tasks.Task RetrieveRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "paykeys.retrieve:required",
            "retrieve",
            "/v1/paykeys/{id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.Paykeys.Retrieve(
                    new global::Straddle.Models.Paykeys.PaykeyRetrieveParams { ID = "smoke" },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "retrieve: all params")]
    public global::System.Threading.Tasks.Task RetrieveAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "paykeys.retrieve:all",
            "retrieve",
            "/v1/paykeys/{id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.Paykeys.Retrieve(
                    new global::Straddle.Models.Paykeys.PaykeyRetrieveParams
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

    [global::Xunit.Fact(DisplayName = "list: required params")]
    public global::System.Threading.Tasks.Task ListRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "paykeys.list:required",
            "list",
            "/v1/paykeys",
            static async (client, cancellationToken) =>
            {
                _ = await client.Paykeys.List(
                    new global::Straddle.Models.Paykeys.PaykeyListParams(),
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "list: all params")]
    public global::System.Threading.Tasks.Task ListAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "paykeys.list:all",
            "list",
            "/v1/paykeys",
            static async (client, cancellationToken) =>
            {
                _ = await client.Paykeys.List(
                    new global::Straddle.Models.Paykeys.PaykeyListParams
                    {
                        CorrelationID = "smoke",
                        CreatedFrom = global::System.DateTimeOffset.UnixEpoch,
                        CreatedTo = global::System.DateTimeOffset.UnixEpoch,
                        CustomerID = "smoke",
                        PageNumber = 1,
                        PageSize = 1,
                        RequestID = "smoke",
                        SearchText = "smoke",
                        SortBy = global::Straddle.Models.Paykeys.SortBy.InstitutionName,
                        SortOrder = global::Straddle.Models.Accounts.AccountSortOrder.Asc,
                        Source =
                            new global::System.Collections.Generic.List<global::Straddle.Core.ApiEnum<
                                string,
                                global::Straddle.Models.Bridge.PaykeySource
                            >>
                            {
                                global::Straddle.Models.Bridge.PaykeySource.BankAccount,
                            },
                        Status =
                            new global::System.Collections.Generic.List<global::Straddle.Core.ApiEnum<
                                string,
                                global::Straddle.Models.Bridge.PaykeyStatus
                            >>
                            {
                                global::Straddle.Models.Bridge.PaykeyStatus.Pending,
                            },
                        StraddleAccountID = "smoke",
                        UnblockEligible = true,
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "cancel: required params")]
    public global::System.Threading.Tasks.Task CancelRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "paykeys.cancel:required",
            "cancel",
            "/v1/paykeys/{id}/cancel",
            static async (client, cancellationToken) =>
            {
                _ = await client.Paykeys.Cancel(
                    new global::Straddle.Models.Paykeys.PaykeyCancelParams { ID = "smoke" },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "cancel: all params")]
    public global::System.Threading.Tasks.Task CancelAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "paykeys.cancel:all",
            "cancel",
            "/v1/paykeys/{id}/cancel",
            static async (client, cancellationToken) =>
            {
                _ = await client.Paykeys.Cancel(
                    new global::Straddle.Models.Paykeys.PaykeyCancelParams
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
            "paykeys.listUnmasked:required",
            "listUnmasked",
            "/v1/paykeys/{id}/unmasked",
            static async (client, cancellationToken) =>
            {
                _ = await client.Paykeys.ListUnmasked(
                    new global::Straddle.Models.Paykeys.PaykeyListUnmaskedParams { ID = "smoke" },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "listUnmasked: all params")]
    public global::System.Threading.Tasks.Task ListUnmaskedAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "paykeys.listUnmasked:all",
            "listUnmasked",
            "/v1/paykeys/{id}/unmasked",
            static async (client, cancellationToken) =>
            {
                _ = await client.Paykeys.ListUnmasked(
                    new global::Straddle.Models.Paykeys.PaykeyListUnmaskedParams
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

    [global::Xunit.Fact(DisplayName = "refreshBalance: required params")]
    public global::System.Threading.Tasks.Task RefreshBalanceRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "paykeys.refreshBalance:required",
            "refreshBalance",
            "/v1/paykeys/{id}/refresh_balance",
            static async (client, cancellationToken) =>
            {
                _ = await client.Paykeys.RefreshBalance(
                    new global::Straddle.Models.Paykeys.PaykeyRefreshBalanceParams { ID = "smoke" },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "refreshBalance: all params")]
    public global::System.Threading.Tasks.Task RefreshBalanceAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "paykeys.refreshBalance:all",
            "refreshBalance",
            "/v1/paykeys/{id}/refresh_balance",
            static async (client, cancellationToken) =>
            {
                _ = await client.Paykeys.RefreshBalance(
                    new global::Straddle.Models.Paykeys.PaykeyRefreshBalanceParams
                    {
                        ID = "smoke",
                        CorrelationID = "smoke",
                        IdempotencyKey = "smoke",
                        RequestID = "smoke",
                        StraddleAccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "refreshReview: required params")]
    public global::System.Threading.Tasks.Task RefreshReviewRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "paykeys.refreshReview:required",
            "refreshReview",
            "/v1/paykeys/{id}/refresh_review",
            static async (client, cancellationToken) =>
            {
                _ = await client.Paykeys.RefreshReview(
                    new global::Straddle.Models.Paykeys.PaykeyRefreshReviewParams { ID = "smoke" },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "refreshReview: all params")]
    public global::System.Threading.Tasks.Task RefreshReviewAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "paykeys.refreshReview:all",
            "refreshReview",
            "/v1/paykeys/{id}/refresh_review",
            static async (client, cancellationToken) =>
            {
                _ = await client.Paykeys.RefreshReview(
                    new global::Straddle.Models.Paykeys.PaykeyRefreshReviewParams
                    {
                        ID = "smoke",
                        CorrelationID = "smoke",
                        IdempotencyKey = "smoke",
                        RequestID = "smoke",
                        StraddleAccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "reveal: required params")]
    public global::System.Threading.Tasks.Task RevealRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "paykeys.reveal:required",
            "reveal",
            "/v1/paykeys/{id}/reveal",
            static async (client, cancellationToken) =>
            {
                _ = await client.Paykeys.Reveal(
                    new global::Straddle.Models.Paykeys.PaykeyRevealParams { ID = "smoke" },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "reveal: all params")]
    public global::System.Threading.Tasks.Task RevealAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "paykeys.reveal:all",
            "reveal",
            "/v1/paykeys/{id}/reveal",
            static async (client, cancellationToken) =>
            {
                _ = await client.Paykeys.Reveal(
                    new global::Straddle.Models.Paykeys.PaykeyRevealParams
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

    [global::Xunit.Fact(DisplayName = "unblock: required params")]
    public global::System.Threading.Tasks.Task UnblockRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "paykeys.unblock:required",
            "unblock",
            "/v1/paykeys/{id}/unblock",
            static async (client, cancellationToken) =>
            {
                _ = await client.Paykeys.Unblock(
                    new global::Straddle.Models.Paykeys.PaykeyUnblockParams { ID = "smoke" },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "unblock: all params")]
    public global::System.Threading.Tasks.Task UnblockAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "paykeys.unblock:all",
            "unblock",
            "/v1/paykeys/{id}/unblock",
            static async (client, cancellationToken) =>
            {
                _ = await client.Paykeys.Unblock(
                    new global::Straddle.Models.Paykeys.PaykeyUnblockParams
                    {
                        ID = "smoke",
                        CorrelationID = "smoke",
                        IdempotencyKey = "smoke",
                        Message = null,
                        RequestID = "smoke",
                        StraddleAccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );
}
