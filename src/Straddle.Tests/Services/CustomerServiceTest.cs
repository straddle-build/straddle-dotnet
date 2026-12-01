namespace Straddle.Tests.Services;

/// <summary>
/// Smoke tests for <c>client.Customers</c>. They skip unless <c>TEST_API_BASE_URL</c> is set; see
/// <c>SmokeSupport.cs</c> for how to run them.
/// </summary>
[global::Xunit.Trait("Category", "ScalarSmoke")]
public sealed class CustomerServiceTest
{
    [global::Xunit.Fact(DisplayName = "create: required params")]
    public global::System.Threading.Tasks.Task CreateRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "customers.create:required",
            "create",
            "/v1/customers",
            static async (client, cancellationToken) =>
            {
                _ = await client.Customers.Create(
                    new global::Straddle.Models.Customers.CustomerCreateParams
                    {
                        Device = new global::Straddle.Models.Customers.CustomerDevice
                        {
                            IPAddress = "192.168.1.1",
                        },
                        Email = "ron.swanson@pawnee.com",
                        Name = "Ron Swanson",
                        Phone = "+12128675309",
                        Type = global::Straddle.Models.Customers.CustomerType.Individual,
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "create: all params")]
    public global::System.Threading.Tasks.Task CreateAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "customers.create:all",
            "create",
            "/v1/customers",
            static async (client, cancellationToken) =>
            {
                _ = await client.Customers.Create(
                    new global::Straddle.Models.Customers.CustomerCreateParams
                    {
                        Device = new global::Straddle.Models.Customers.CustomerDevice
                        {
                            IPAddress = "192.168.1.1",
                        },
                        Email = "ron.swanson@pawnee.com",
                        Name = "Ron Swanson",
                        Phone = "+12128675309",
                        Type = global::Straddle.Models.Customers.CustomerType.Individual,
                        Address = null,
                        ComplianceProfile = null,
                        Config = new global::Straddle.Models.Customers.CustomerConfiguration(),
                        CorrelationID = "smoke",
                        ExternalID = "customer_123",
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
            "customers.retrieve:required",
            "retrieve",
            "/v1/customers/{id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.Customers.Retrieve(
                    new global::Straddle.Models.Customers.CustomerRetrieveParams { ID = "smoke" },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "retrieve: all params")]
    public global::System.Threading.Tasks.Task RetrieveAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "customers.retrieve:all",
            "retrieve",
            "/v1/customers/{id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.Customers.Retrieve(
                    new global::Straddle.Models.Customers.CustomerRetrieveParams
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
            "customers.update:required",
            "update",
            "/v1/customers/{id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.Customers.Update(
                    new global::Straddle.Models.Customers.CustomerUpdateParams
                    {
                        ID = "smoke",
                        Device = new global::Straddle.Models.Customers.CustomerDevice
                        {
                            IPAddress = "192.168.1.1",
                        },
                        Email = "smoke",
                        Name = "smoke",
                        Phone = "smoke",
                        Status = global::Straddle.Models.Customers.CustomerStatus.Verified,
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "update: all params")]
    public global::System.Threading.Tasks.Task UpdateAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "customers.update:all",
            "update",
            "/v1/customers/{id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.Customers.Update(
                    new global::Straddle.Models.Customers.CustomerUpdateParams
                    {
                        ID = "smoke",
                        Device = new global::Straddle.Models.Customers.CustomerDevice
                        {
                            IPAddress = "192.168.1.1",
                        },
                        Email = "smoke",
                        Name = "smoke",
                        Phone = "smoke",
                        Status = global::Straddle.Models.Customers.CustomerStatus.Verified,
                        Address = null,
                        ComplianceProfile = null,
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

    [global::Xunit.Fact(DisplayName = "list: required params")]
    public global::System.Threading.Tasks.Task ListRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "customers.list:required",
            "list",
            "/v1/customers",
            static async (client, cancellationToken) =>
            {
                _ = await client.Customers.List(
                    new global::Straddle.Models.Customers.CustomerListParams(),
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "list: all params")]
    public global::System.Threading.Tasks.Task ListAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "customers.list:all",
            "list",
            "/v1/customers",
            static async (client, cancellationToken) =>
            {
                _ = await client.Customers.List(
                    new global::Straddle.Models.Customers.CustomerListParams
                    {
                        CorrelationID = "smoke",
                        CreatedFrom = global::System.DateTimeOffset.UnixEpoch,
                        CreatedTo = global::System.DateTimeOffset.UnixEpoch,
                        Email = "smoke",
                        ExternalID = "smoke",
                        Name = "smoke",
                        PageNumber = 1,
                        PageSize = 1,
                        RequestID = "smoke",
                        SearchText = "smoke",
                        SortBy = global::Straddle.Models.Customers.SortBy.Name,
                        SortOrder = global::Straddle.Models.Accounts.AccountSortOrder.Asc,
                        Status =
                            new global::System.Collections.Generic.List<global::Straddle.Core.ApiEnum<
                                string,
                                global::Straddle.Models.Customers.CustomerStatus
                            >>
                            {
                                global::Straddle.Models.Customers.CustomerStatus.Pending,
                            },
                        StraddleAccountID = "smoke",
                        Types =
                            new global::System.Collections.Generic.List<global::Straddle.Core.ApiEnum<
                                string,
                                global::Straddle.Models.Customers.CustomerType
                            >>
                            {
                                global::Straddle.Models.Customers.CustomerType.Individual,
                            },
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "delete: required params")]
    public global::System.Threading.Tasks.Task DeleteRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "customers.delete:required",
            "delete",
            "/v1/customers/{id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.Customers.Delete(
                    new global::Straddle.Models.Customers.CustomerDeleteParams { ID = "smoke" },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "delete: all params")]
    public global::System.Threading.Tasks.Task DeleteAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "customers.delete:all",
            "delete",
            "/v1/customers/{id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.Customers.Delete(
                    new global::Straddle.Models.Customers.CustomerDeleteParams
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

    [global::Xunit.Fact(DisplayName = "listUnmasked: required params")]
    public global::System.Threading.Tasks.Task ListUnmaskedRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "customers.listUnmasked:required",
            "listUnmasked",
            "/v1/customers/{id}/unmasked",
            static async (client, cancellationToken) =>
            {
                _ = await client.Customers.ListUnmasked(
                    new global::Straddle.Models.Customers.CustomerListUnmaskedParams
                    {
                        ID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "listUnmasked: all params")]
    public global::System.Threading.Tasks.Task ListUnmaskedAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "customers.listUnmasked:all",
            "listUnmasked",
            "/v1/customers/{id}/unmasked",
            static async (client, cancellationToken) =>
            {
                _ = await client.Customers.ListUnmasked(
                    new global::Straddle.Models.Customers.CustomerListUnmaskedParams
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

    [global::Xunit.Fact(DisplayName = "refreshReview: required params")]
    public global::System.Threading.Tasks.Task RefreshReviewRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "customers.refreshReview:required",
            "refreshReview",
            "/v1/customers/{id}/refresh_review",
            static async (client, cancellationToken) =>
            {
                _ = await client.Customers.RefreshReview(
                    new global::Straddle.Models.Customers.CustomerRefreshReviewParams
                    {
                        ID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "refreshReview: all params")]
    public global::System.Threading.Tasks.Task RefreshReviewAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "customers.refreshReview:all",
            "refreshReview",
            "/v1/customers/{id}/refresh_review",
            static async (client, cancellationToken) =>
            {
                _ = await client.Customers.RefreshReview(
                    new global::Straddle.Models.Customers.CustomerRefreshReviewParams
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
}
