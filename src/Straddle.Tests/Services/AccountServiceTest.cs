namespace Straddle.Tests.Services;

/// <summary>
/// Smoke tests for <c>client.Accounts</c>. They skip unless <c>TEST_API_BASE_URL</c> is set; see
/// <c>SmokeSupport.cs</c> for how to run them.
/// </summary>
[global::Xunit.Trait("Category", "ScalarSmoke")]
public sealed class AccountServiceTest
{
    [global::Xunit.Fact(DisplayName = "create: required params")]
    public global::System.Threading.Tasks.Task CreateRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "accounts.create:required",
            "create",
            "/v1/accounts",
            static async (client, cancellationToken) =>
            {
                _ = await client.Accounts.Create(
                    new global::Straddle.Models.Accounts.AccountCreateParams
                    {
                        AccessLevel = global::Straddle.Models.Accounts.AccessLevel.Standard,
                        AccountType = global::Straddle.Models.Accounts.AccountType.Business,
                        BusinessProfile =
                            new global::Straddle.Models.Accounts.AccountBusinessProfile
                            {
                                Name = "smoke",
                                Website = "smoke",
                            },
                        OrganizationID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "create: all params")]
    public global::System.Threading.Tasks.Task CreateAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "accounts.create:all",
            "create",
            "/v1/accounts",
            static async (client, cancellationToken) =>
            {
                _ = await client.Accounts.Create(
                    new global::Straddle.Models.Accounts.AccountCreateParams
                    {
                        AccessLevel = global::Straddle.Models.Accounts.AccessLevel.Standard,
                        AccountType = global::Straddle.Models.Accounts.AccountType.Business,
                        BusinessProfile =
                            new global::Straddle.Models.Accounts.AccountBusinessProfile
                            {
                                Name = "smoke",
                                Website = "smoke",
                            },
                        OrganizationID = "smoke",
                        CorrelationID = "smoke",
                        ExternalID = null,
                        IdempotencyKey = "smoke",
                        Metadata = null,
                        RequestID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "retrieve: required params")]
    public global::System.Threading.Tasks.Task RetrieveRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "accounts.retrieve:required",
            "retrieve",
            "/v1/accounts/{account_id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.Accounts.Retrieve(
                    new global::Straddle.Models.Accounts.AccountRetrieveParams
                    {
                        AccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "retrieve: all params")]
    public global::System.Threading.Tasks.Task RetrieveAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "accounts.retrieve:all",
            "retrieve",
            "/v1/accounts/{account_id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.Accounts.Retrieve(
                    new global::Straddle.Models.Accounts.AccountRetrieveParams
                    {
                        AccountID = "smoke",
                        CorrelationID = "smoke",
                        RequestID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "update: required params")]
    public global::System.Threading.Tasks.Task UpdateRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "accounts.update:required",
            "update",
            "/v1/accounts/{account_id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.Accounts.Update(
                    new global::Straddle.Models.Accounts.AccountUpdateParams
                    {
                        AccountID = "smoke",
                        BusinessProfile =
                            new global::Straddle.Models.Accounts.AccountBusinessProfile
                            {
                                Name = "smoke",
                                Website = "smoke",
                            },
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "update: all params")]
    public global::System.Threading.Tasks.Task UpdateAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "accounts.update:all",
            "update",
            "/v1/accounts/{account_id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.Accounts.Update(
                    new global::Straddle.Models.Accounts.AccountUpdateParams
                    {
                        AccountID = "smoke",
                        BusinessProfile =
                            new global::Straddle.Models.Accounts.AccountBusinessProfile
                            {
                                Name = "smoke",
                                Website = "smoke",
                            },
                        CorrelationID = "smoke",
                        ExternalID = null,
                        IdempotencyKey = "smoke",
                        Metadata = null,
                        RequestID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "list: required params")]
    public global::System.Threading.Tasks.Task ListRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "accounts.list:required",
            "list",
            "/v1/accounts",
            static async (client, cancellationToken) =>
            {
                _ = await client.Accounts.List(
                    new global::Straddle.Models.Accounts.AccountListParams(),
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "list: all params")]
    public global::System.Threading.Tasks.Task ListAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "accounts.list:all",
            "list",
            "/v1/accounts",
            static async (client, cancellationToken) =>
            {
                _ = await client.Accounts.List(
                    new global::Straddle.Models.Accounts.AccountListParams
                    {
                        CorrelationID = "smoke",
                        ExternalID = "smoke",
                        PageNumber = 1,
                        PageSize = 1,
                        RequestID = "smoke",
                        SearchText = "smoke",
                        SortBy = "smoke",
                        SortOrder = global::Straddle.Models.Accounts.SortOrder.Asc,
                        Status = global::Straddle.Models.Accounts.Status.Created,
                        Type = global::Straddle.Models.Accounts.Type.Business,
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "onboard: required params")]
    public global::System.Threading.Tasks.Task OnboardRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "accounts.onboard:required",
            "onboard",
            "/v1/accounts/{account_id}/onboard",
            static async (client, cancellationToken) =>
            {
                _ = await client.Accounts.Onboard(
                    new global::Straddle.Models.Accounts.AccountOnboardParams
                    {
                        AccountID = "smoke",
                        TermsOfService = new global::Straddle.Models.Accounts.TermsOfService
                        {
                            AcceptedDate = global::System.DateTimeOffset.UnixEpoch,
                            AgreementType = global::Straddle.Models.Accounts.AgreementType.Embedded,
                            AgreementUrl = null,
                        },
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "onboard: all params")]
    public global::System.Threading.Tasks.Task OnboardAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "accounts.onboard:all",
            "onboard",
            "/v1/accounts/{account_id}/onboard",
            static async (client, cancellationToken) =>
            {
                _ = await client.Accounts.Onboard(
                    new global::Straddle.Models.Accounts.AccountOnboardParams
                    {
                        AccountID = "smoke",
                        TermsOfService = new global::Straddle.Models.Accounts.TermsOfService
                        {
                            AcceptedDate = global::System.DateTimeOffset.UnixEpoch,
                            AgreementType = global::Straddle.Models.Accounts.AgreementType.Embedded,
                            AgreementUrl = null,
                        },
                        CorrelationID = "smoke",
                        IdempotencyKey = "smoke",
                        RequestID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "simulateOnboarding: required params")]
    public global::System.Threading.Tasks.Task SimulateOnboardingRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "accounts.simulateOnboarding:required",
            "simulateOnboarding",
            "/v1/accounts/{account_id}/simulate",
            static async (client, cancellationToken) =>
            {
                _ = await client.Accounts.SimulateOnboarding(
                    new global::Straddle.Models.Accounts.AccountSimulateOnboardingParams
                    {
                        AccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "simulateOnboarding: all params")]
    public global::System.Threading.Tasks.Task SimulateOnboardingAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "accounts.simulateOnboarding:all",
            "simulateOnboarding",
            "/v1/accounts/{account_id}/simulate",
            static async (client, cancellationToken) =>
            {
                _ = await client.Accounts.SimulateOnboarding(
                    new global::Straddle.Models.Accounts.AccountSimulateOnboardingParams
                    {
                        AccountID = "smoke",
                        CorrelationID = "smoke",
                        FinalStatus = global::Straddle.Models.Accounts.FinalStatus.Onboarding,
                        IdempotencyKey = "smoke",
                        RequestID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );
}
