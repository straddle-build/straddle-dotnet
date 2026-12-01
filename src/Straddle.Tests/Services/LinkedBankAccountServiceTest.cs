namespace Straddle.Tests.Services;

/// <summary>
/// Smoke tests for <c>client.LinkedBankAccounts</c>. They skip unless <c>TEST_API_BASE_URL</c> is set; see
/// <c>SmokeSupport.cs</c> for how to run them.
/// </summary>
[global::Xunit.Trait("Category", "ScalarSmoke")]
public sealed class LinkedBankAccountServiceTest
{
    [global::Xunit.Fact(DisplayName = "create: required params")]
    public global::System.Threading.Tasks.Task CreateRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "linkedBankAccounts.create:required",
            "create",
            "/v1/linked_bank_accounts",
            static async (client, cancellationToken) =>
            {
                _ = await client.LinkedBankAccounts.Create(
                    new global::Straddle.Models.LinkedBankAccounts.LinkedBankAccountCreateParams
                    {
                        BankAccount = new global::Straddle.Models.LinkedBankAccounts.BankAccount
                        {
                            AccountHolder = "smoke",
                            AccountNumber = "smoke",
                            RoutingNumber = "smoke",
                        },
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "create: all params")]
    public global::System.Threading.Tasks.Task CreateAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "linkedBankAccounts.create:all",
            "create",
            "/v1/linked_bank_accounts",
            static async (client, cancellationToken) =>
            {
                _ = await client.LinkedBankAccounts.Create(
                    new global::Straddle.Models.LinkedBankAccounts.LinkedBankAccountCreateParams
                    {
                        BankAccount = new global::Straddle.Models.LinkedBankAccounts.BankAccount
                        {
                            AccountHolder = "smoke",
                            AccountNumber = "smoke",
                            RoutingNumber = "smoke",
                        },
                        AccountID = null,
                        CorrelationID = "smoke",
                        Description = null,
                        IdempotencyKey = "smoke",
                        Metadata = null,
                        PlatformID = null,
                        Purposes = null,
                        RequestID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "retrieve: required params")]
    public global::System.Threading.Tasks.Task RetrieveRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "linkedBankAccounts.retrieve:required",
            "retrieve",
            "/v1/linked_bank_accounts/{linked_bank_account_id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.LinkedBankAccounts.Retrieve(
                    new global::Straddle.Models.LinkedBankAccounts.LinkedBankAccountRetrieveParams
                    {
                        LinkedBankAccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "retrieve: all params")]
    public global::System.Threading.Tasks.Task RetrieveAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "linkedBankAccounts.retrieve:all",
            "retrieve",
            "/v1/linked_bank_accounts/{linked_bank_account_id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.LinkedBankAccounts.Retrieve(
                    new global::Straddle.Models.LinkedBankAccounts.LinkedBankAccountRetrieveParams
                    {
                        LinkedBankAccountID = "smoke",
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
            "linkedBankAccounts.update:required",
            "update",
            "/v1/linked_bank_accounts/{linked_bank_account_id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.LinkedBankAccounts.Update(
                    new global::Straddle.Models.LinkedBankAccounts.LinkedBankAccountUpdateParams
                    {
                        BankAccount =
                            new global::Straddle.Models.LinkedBankAccounts.LinkedBankAccountUpdateParamsBankAccount
                            {
                                AccountHolder = "smoke",
                                AccountNumber = "smoke",
                                RoutingNumber = "smoke",
                            },
                        LinkedBankAccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "update: all params")]
    public global::System.Threading.Tasks.Task UpdateAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "linkedBankAccounts.update:all",
            "update",
            "/v1/linked_bank_accounts/{linked_bank_account_id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.LinkedBankAccounts.Update(
                    new global::Straddle.Models.LinkedBankAccounts.LinkedBankAccountUpdateParams
                    {
                        BankAccount =
                            new global::Straddle.Models.LinkedBankAccounts.LinkedBankAccountUpdateParamsBankAccount
                            {
                                AccountHolder = "smoke",
                                AccountNumber = "smoke",
                                RoutingNumber = "smoke",
                            },
                        LinkedBankAccountID = "smoke",
                        CorrelationID = "smoke",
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
            "linkedBankAccounts.list:required",
            "list",
            "/v1/linked_bank_accounts",
            static async (client, cancellationToken) =>
            {
                _ = await client.LinkedBankAccounts.List(
                    new global::Straddle.Models.LinkedBankAccounts.LinkedBankAccountListParams(),
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "list: all params")]
    public global::System.Threading.Tasks.Task ListAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "linkedBankAccounts.list:all",
            "list",
            "/v1/linked_bank_accounts",
            static async (client, cancellationToken) =>
            {
                _ = await client.LinkedBankAccounts.List(
                    new global::Straddle.Models.LinkedBankAccounts.LinkedBankAccountListParams
                    {
                        AccountID = "smoke",
                        CorrelationID = "smoke",
                        Level = global::Straddle.Models.LinkedBankAccounts.Level.Account,
                        PageNumber = 1,
                        PageSize = 1,
                        Purpose = global::Straddle
                            .Models
                            .LinkedBankAccounts
                            .LinkedBankAccountListParamsPurpose
                            .Charges,
                        RequestID = "smoke",
                        SortBy = "smoke",
                        SortOrder = global::Straddle.Models.LinkedBankAccounts.SortOrder.Asc,
                        Status = global::Straddle.Models.LinkedBankAccounts.Status.Created,
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "cancel: required params")]
    public global::System.Threading.Tasks.Task CancelRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "linkedBankAccounts.cancel:required",
            "cancel",
            "/v1/linked_bank_accounts/{linked_bank_account_id}/cancel",
            static async (client, cancellationToken) =>
            {
                _ = await client.LinkedBankAccounts.Cancel(
                    new global::Straddle.Models.LinkedBankAccounts.LinkedBankAccountCancelParams
                    {
                        LinkedBankAccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "cancel: all params")]
    public global::System.Threading.Tasks.Task CancelAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "linkedBankAccounts.cancel:all",
            "cancel",
            "/v1/linked_bank_accounts/{linked_bank_account_id}/cancel",
            static async (client, cancellationToken) =>
            {
                _ = await client.LinkedBankAccounts.Cancel(
                    new global::Straddle.Models.LinkedBankAccounts.LinkedBankAccountCancelParams
                    {
                        LinkedBankAccountID = "smoke",
                        CorrelationID = "smoke",
                        IdempotencyKey = "smoke",
                        RequestID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "listUnmasked: required params")]
    public global::System.Threading.Tasks.Task ListUnmaskedRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "linkedBankAccounts.listUnmasked:required",
            "listUnmasked",
            "/v1/linked_bank_accounts/{linked_bank_account_id}/unmask",
            static async (client, cancellationToken) =>
            {
                _ = await client.LinkedBankAccounts.ListUnmasked(
                    new global::Straddle.Models.LinkedBankAccounts.LinkedBankAccountListUnmaskedParams
                    {
                        LinkedBankAccountID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "listUnmasked: all params")]
    public global::System.Threading.Tasks.Task ListUnmaskedAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "linkedBankAccounts.listUnmasked:all",
            "listUnmasked",
            "/v1/linked_bank_accounts/{linked_bank_account_id}/unmask",
            static async (client, cancellationToken) =>
            {
                _ = await client.LinkedBankAccounts.ListUnmasked(
                    new global::Straddle.Models.LinkedBankAccounts.LinkedBankAccountListUnmaskedParams
                    {
                        LinkedBankAccountID = "smoke",
                        CorrelationID = "smoke",
                        RequestID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );
}
