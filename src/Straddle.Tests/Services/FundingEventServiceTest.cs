namespace Straddle.Tests.Services;

/// <summary>
/// Smoke tests for <c>client.FundingEvents</c>. They skip unless <c>TEST_API_BASE_URL</c> is set; see
/// <c>SmokeSupport.cs</c> for how to run them.
/// </summary>
[global::Xunit.Trait("Category", "ScalarSmoke")]
public sealed class FundingEventServiceTest
{
    [global::Xunit.Fact(DisplayName = "retrieve: required params")]
    public global::System.Threading.Tasks.Task RetrieveRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "fundingEvents.retrieve:required",
            "retrieve",
            "/v1/funding_events/{id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.FundingEvents.Retrieve(
                    new global::Straddle.Models.FundingEvents.FundingEventRetrieveParams
                    {
                        ID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "retrieve: all params")]
    public global::System.Threading.Tasks.Task RetrieveAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "fundingEvents.retrieve:all",
            "retrieve",
            "/v1/funding_events/{id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.FundingEvents.Retrieve(
                    new global::Straddle.Models.FundingEvents.FundingEventRetrieveParams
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
            "fundingEvents.list:required",
            "list",
            "/v1/funding_events",
            static async (client, cancellationToken) =>
            {
                _ = await client.FundingEvents.List(
                    new global::Straddle.Models.FundingEvents.FundingEventListParams(),
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "list: all params")]
    public global::System.Threading.Tasks.Task ListAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "fundingEvents.list:all",
            "list",
            "/v1/funding_events",
            static async (client, cancellationToken) =>
            {
                _ = await client.FundingEvents.List(
                    new global::Straddle.Models.FundingEvents.FundingEventListParams
                    {
                        CorrelationID = "smoke",
                        CreatedFrom = null,
                        CreatedTo = null,
                        Direction = global::Straddle.Models.FundingEvents.TransferDirection.Deposit,
                        EventType = global::Straddle
                            .Models
                            .FundingEvents
                            .FundingEventType
                            .ChargeDeposit,
                        PageNumber = 1,
                        PageSize = 1,
                        RequestID = "smoke",
                        SearchText = null,
                        SortBy = global::Straddle.Models.FundingEvents.SortBy.TransferDate,
                        SortOrder = global::Straddle.Models.Accounts.AccountSortOrder.Asc,
                        Status = null,
                        StatusReason = null,
                        StatusSource = null,
                        StraddleAccountID = "smoke",
                        TraceID = null,
                        TraceNumber = null,
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "listPayments: required params")]
    public global::System.Threading.Tasks.Task ListPaymentsRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "fundingEvents.listPayments:required",
            "listPayments",
            "/v1/funding_event_payments/{id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.FundingEvents.ListPayments(
                    new global::Straddle.Models.FundingEvents.FundingEventListPaymentsParams
                    {
                        ID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "listPayments: all params")]
    public global::System.Threading.Tasks.Task ListPaymentsAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "fundingEvents.listPayments:all",
            "listPayments",
            "/v1/funding_event_payments/{id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.FundingEvents.ListPayments(
                    new global::Straddle.Models.FundingEvents.FundingEventListPaymentsParams
                    {
                        ID = "smoke",
                        CorrelationID = "smoke",
                        DefaultPageSize = 1,
                        DefaultSort = global::Straddle.Models.FundingEvents.DefaultSort.CreatedAt,
                        DefaultSortOrder = global::Straddle.Models.Accounts.AccountSortOrder.Asc,
                        IncludeMetadata = true,
                        PageNumber = 1,
                        PageSize = 1,
                        RequestID = "smoke",
                        SortBy = global::Straddle
                            .Models
                            .FundingEvents
                            .FundingEventListPaymentsParamsSortBy
                            .CreatedAt,
                        SortOrder = global::Straddle.Models.Accounts.AccountSortOrder.Asc,
                        StraddleAccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "simulate: required params")]
    public global::System.Threading.Tasks.Task SimulateRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "fundingEvents.simulate:required",
            "simulate",
            "/v1/funding_events/simulate",
            static async (client, cancellationToken) =>
            {
                _ = await client.FundingEvents.Simulate(
                    new global::Straddle.Models.FundingEvents.FundingEventSimulateParams
                    {
                        FundingEventJobType = global::Straddle
                            .Models
                            .FundingEvents
                            .FundingEventJobType
                            .Charges,
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "simulate: all params")]
    public global::System.Threading.Tasks.Task SimulateAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "fundingEvents.simulate:all",
            "simulate",
            "/v1/funding_events/simulate",
            static async (client, cancellationToken) =>
            {
                _ = await client.FundingEvents.Simulate(
                    new global::Straddle.Models.FundingEvents.FundingEventSimulateParams
                    {
                        FundingEventJobType = global::Straddle
                            .Models
                            .FundingEvents
                            .FundingEventJobType
                            .Charges,
                        CorrelationID = "smoke",
                        IdempotencyKey = "smoke",
                        RequestID = "smoke",
                        SandboxOutcome = global::Straddle
                            .Models
                            .Charges
                            .SimulatedPaymentOutcome
                            .Standard,
                        StraddleAccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );
}
