namespace Straddle.Tests.Services.Customers;

/// <summary>
/// Smoke tests for <c>client.Customers.Review</c>. They skip unless <c>TEST_API_BASE_URL</c> is set; see
/// <c>SmokeSupport.cs</c> for how to run them.
/// </summary>
[global::Xunit.Trait("Category", "ScalarSmoke")]
public sealed class ReviewServiceTest
{
    [global::Xunit.Fact(DisplayName = "list: required params")]
    public global::System.Threading.Tasks.Task ListRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "customers.review.list:required",
            "list",
            "/v1/customers/{id}/review",
            static async (client, cancellationToken) =>
            {
                _ = await client.Customers.Review.List(
                    new global::Straddle.Models.Customers.Review.ReviewListParams { ID = "smoke" },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "list: all params")]
    public global::System.Threading.Tasks.Task ListAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "customers.review.list:all",
            "list",
            "/v1/customers/{id}/review",
            static async (client, cancellationToken) =>
            {
                _ = await client.Customers.Review.List(
                    new global::Straddle.Models.Customers.Review.ReviewListParams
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

    [global::Xunit.Fact(DisplayName = "setVerificationDecision: required params")]
    public global::System.Threading.Tasks.Task SetVerificationDecisionRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "customers.review.setVerificationDecision:required",
            "setVerificationDecision",
            "/v1/customers/{id}/review",
            static async (client, cancellationToken) =>
            {
                _ = await client.Customers.Review.SetVerificationDecision(
                    new global::Straddle.Models.Customers.Review.ReviewSetVerificationDecisionParams
                    {
                        ID = "smoke",
                        Status = global::Straddle.Models.Customers.Review.Status.Verified,
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "setVerificationDecision: all params")]
    public global::System.Threading.Tasks.Task SetVerificationDecisionAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "customers.review.setVerificationDecision:all",
            "setVerificationDecision",
            "/v1/customers/{id}/review",
            static async (client, cancellationToken) =>
            {
                _ = await client.Customers.Review.SetVerificationDecision(
                    new global::Straddle.Models.Customers.Review.ReviewSetVerificationDecisionParams
                    {
                        ID = "smoke",
                        Status = global::Straddle.Models.Customers.Review.Status.Verified,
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
