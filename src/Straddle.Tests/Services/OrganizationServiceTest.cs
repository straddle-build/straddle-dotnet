namespace Straddle.Tests.Services;

/// <summary>
/// Smoke tests for <c>client.Organizations</c>. They skip unless <c>TEST_API_BASE_URL</c> is set; see
/// <c>SmokeSupport.cs</c> for how to run them.
/// </summary>
[global::Xunit.Trait("Category", "ScalarSmoke")]
public sealed class OrganizationServiceTest
{
    [global::Xunit.Fact(DisplayName = "create: required params")]
    public global::System.Threading.Tasks.Task CreateRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "organizations.create:required",
            "create",
            "/v1/organizations",
            static async (client, cancellationToken) =>
            {
                _ = await client.Organizations.Create(
                    new global::Straddle.Models.Organizations.OrganizationCreateParams
                    {
                        Name = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "create: all params")]
    public global::System.Threading.Tasks.Task CreateAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "organizations.create:all",
            "create",
            "/v1/organizations",
            static async (client, cancellationToken) =>
            {
                _ = await client.Organizations.Create(
                    new global::Straddle.Models.Organizations.OrganizationCreateParams
                    {
                        Name = "smoke",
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
            "organizations.retrieve:required",
            "retrieve",
            "/v1/organizations/{organization_id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.Organizations.Retrieve(
                    new global::Straddle.Models.Organizations.OrganizationRetrieveParams
                    {
                        OrganizationID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "retrieve: all params")]
    public global::System.Threading.Tasks.Task RetrieveAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "organizations.retrieve:all",
            "retrieve",
            "/v1/organizations/{organization_id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.Organizations.Retrieve(
                    new global::Straddle.Models.Organizations.OrganizationRetrieveParams
                    {
                        OrganizationID = "smoke",
                        CorrelationID = "smoke",
                        RequestID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "list: required params")]
    public global::System.Threading.Tasks.Task ListRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "organizations.list:required",
            "list",
            "/v1/organizations",
            static async (client, cancellationToken) =>
            {
                _ = await client.Organizations.List(
                    new global::Straddle.Models.Organizations.OrganizationListParams(),
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "list: all params")]
    public global::System.Threading.Tasks.Task ListAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "organizations.list:all",
            "list",
            "/v1/organizations",
            static async (client, cancellationToken) =>
            {
                _ = await client.Organizations.List(
                    new global::Straddle.Models.Organizations.OrganizationListParams
                    {
                        CorrelationID = "smoke",
                        ExternalID = "smoke",
                        Name = "smoke",
                        PageNumber = 1,
                        PageSize = 1,
                        RequestID = "smoke",
                        SortBy = "smoke",
                        SortOrder = global::Straddle.Models.Organizations.SortOrder.Asc,
                    },
                    cancellationToken: cancellationToken
                );
            }
        );
}
