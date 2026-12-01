namespace Straddle.Tests.Services;

/// <summary>
/// Smoke tests for <c>client.Representatives</c>. They skip unless <c>TEST_API_BASE_URL</c> is set; see
/// <c>SmokeSupport.cs</c> for how to run them.
/// </summary>
[global::Xunit.Trait("Category", "ScalarSmoke")]
public sealed class RepresentativeServiceTest
{
    [global::Xunit.Fact(DisplayName = "create: required params")]
    public global::System.Threading.Tasks.Task CreateRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "representatives.create:required",
            "create",
            "/v1/representatives",
            static async (client, cancellationToken) =>
            {
                _ = await client.Representatives.Create(
                    new global::Straddle.Models.Representatives.RepresentativeCreateParams
                    {
                        AccountID = "smoke",
                        Dob = "1980-01-01",
                        Email = "ron.swanson@pawnee.com",
                        FirstName = "smoke",
                        LastName = "smoke",
                        MobileNumber = "+12128675309",
                        Relationship =
                            new global::Straddle.Models.Representatives.RepresentativeRelationship
                            {
                                Control = true,
                                Owner = true,
                                Primary = true,
                            },
                        SsnLast4 = "1234",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "create: all params")]
    public global::System.Threading.Tasks.Task CreateAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "representatives.create:all",
            "create",
            "/v1/representatives",
            static async (client, cancellationToken) =>
            {
                _ = await client.Representatives.Create(
                    new global::Straddle.Models.Representatives.RepresentativeCreateParams
                    {
                        AccountID = "smoke",
                        Dob = "1980-01-01",
                        Email = "ron.swanson@pawnee.com",
                        FirstName = "smoke",
                        LastName = "smoke",
                        MobileNumber = "+12128675309",
                        Relationship =
                            new global::Straddle.Models.Representatives.RepresentativeRelationship
                            {
                                Control = true,
                                Owner = true,
                                Primary = true,
                            },
                        SsnLast4 = "1234",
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
            "representatives.retrieve:required",
            "retrieve",
            "/v1/representatives/{representative_id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.Representatives.Retrieve(
                    new global::Straddle.Models.Representatives.RepresentativeRetrieveParams
                    {
                        RepresentativeID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "retrieve: all params")]
    public global::System.Threading.Tasks.Task RetrieveAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "representatives.retrieve:all",
            "retrieve",
            "/v1/representatives/{representative_id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.Representatives.Retrieve(
                    new global::Straddle.Models.Representatives.RepresentativeRetrieveParams
                    {
                        RepresentativeID = "smoke",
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
            "representatives.update:required",
            "update",
            "/v1/representatives/{representative_id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.Representatives.Update(
                    new global::Straddle.Models.Representatives.RepresentativeUpdateParams
                    {
                        Dob = "1980-01-01",
                        Email = "ron.swanson@pawnee.com",
                        FirstName = "Ron",
                        LastName = "Swanson",
                        MobileNumber = "+12128675309",
                        Relationship =
                            new global::Straddle.Models.Representatives.RepresentativeRelationship
                            {
                                Control = true,
                                Owner = true,
                                Primary = true,
                            },
                        RepresentativeID = "smoke",
                        SsnLast4 = "1234",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "update: all params")]
    public global::System.Threading.Tasks.Task UpdateAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "representatives.update:all",
            "update",
            "/v1/representatives/{representative_id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.Representatives.Update(
                    new global::Straddle.Models.Representatives.RepresentativeUpdateParams
                    {
                        Dob = "1980-01-01",
                        Email = "ron.swanson@pawnee.com",
                        FirstName = "Ron",
                        LastName = "Swanson",
                        MobileNumber = "+12128675309",
                        Relationship =
                            new global::Straddle.Models.Representatives.RepresentativeRelationship
                            {
                                Control = true,
                                Owner = true,
                                Primary = true,
                            },
                        RepresentativeID = "smoke",
                        SsnLast4 = "1234",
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
            "representatives.list:required",
            "list",
            "/v1/representatives",
            static async (client, cancellationToken) =>
            {
                _ = await client.Representatives.List(
                    new global::Straddle.Models.Representatives.RepresentativeListParams(),
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "list: all params")]
    public global::System.Threading.Tasks.Task ListAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "representatives.list:all",
            "list",
            "/v1/representatives",
            static async (client, cancellationToken) =>
            {
                _ = await client.Representatives.List(
                    new global::Straddle.Models.Representatives.RepresentativeListParams
                    {
                        AccountID = "smoke",
                        CorrelationID = "smoke",
                        Level = global::Straddle.Models.Representatives.Level.Account,
                        OrganizationID = "smoke",
                        PageNumber = 1,
                        PageSize = 1,
                        PlatformID = "smoke",
                        RequestID = "smoke",
                        SortBy = "smoke",
                        SortOrder = global::Straddle.Models.Representatives.SortOrder.Asc,
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "listUnmasked: required params")]
    public global::System.Threading.Tasks.Task ListUnmaskedRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "representatives.listUnmasked:required",
            "listUnmasked",
            "/v1/representatives/{representative_id}/unmask",
            static async (client, cancellationToken) =>
            {
                _ = await client.Representatives.ListUnmasked(
                    new global::Straddle.Models.Representatives.RepresentativeListUnmaskedParams
                    {
                        RepresentativeID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "listUnmasked: all params")]
    public global::System.Threading.Tasks.Task ListUnmaskedAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "representatives.listUnmasked:all",
            "listUnmasked",
            "/v1/representatives/{representative_id}/unmask",
            static async (client, cancellationToken) =>
            {
                _ = await client.Representatives.ListUnmasked(
                    new global::Straddle.Models.Representatives.RepresentativeListUnmaskedParams
                    {
                        RepresentativeID = "smoke",
                        CorrelationID = "smoke",
                        RequestID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );
}
