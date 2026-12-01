namespace Straddle.Tests.Services.Paykeys;

/// <summary>
/// Smoke tests for <c>client.Paykeys.Review</c>. They skip unless <c>TEST_API_BASE_URL</c> is set; see
/// <c>SmokeSupport.cs</c> for how to run them.
/// </summary>
[global::Xunit.Trait("Category", "ScalarSmoke")]
public sealed class ReviewServiceTest
{
    [global::Xunit.Fact(DisplayName = "list: required params")]
    public global::System.Threading.Tasks.Task ListRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "paykeys.review.list:required",
            "list",
            "/v1/paykeys/{id}/review",
            static async (client, cancellationToken) =>
            {
                _ = await client.Paykeys.Review.List(
                    new global::Straddle.Models.Paykeys.Review.ReviewListParams { ID = "smoke" },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "list: all params")]
    public global::System.Threading.Tasks.Task ListAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "paykeys.review.list:all",
            "list",
            "/v1/paykeys/{id}/review",
            static async (client, cancellationToken) =>
            {
                _ = await client.Paykeys.Review.List(
                    new global::Straddle.Models.Paykeys.Review.ReviewListParams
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
            "paykeys.review.setVerificationDecision:required",
            "setVerificationDecision",
            "/v1/paykeys/{id}/review",
            static async (client, cancellationToken) =>
            {
                _ = await client.Paykeys.Review.SetVerificationDecision(
                    new global::Straddle.Models.Paykeys.Review.ReviewSetVerificationDecisionParams
                    {
                        ID = "smoke",
                        Status = global::Straddle.Models.Paykeys.Review.Status.Active,
                    },
                    cancellationToken: cancellationToken
                );
            }
        );

    [global::Xunit.Fact(DisplayName = "setVerificationDecision: all params")]
    public global::System.Threading.Tasks.Task SetVerificationDecisionAllParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "paykeys.review.setVerificationDecision:all",
            "setVerificationDecision",
            "/v1/paykeys/{id}/review",
            static async (client, cancellationToken) =>
            {
                _ = await client.Paykeys.Review.SetVerificationDecision(
                    new global::Straddle.Models.Paykeys.Review.ReviewSetVerificationDecisionParams
                    {
                        ID = "smoke",
                        Status = global::Straddle.Models.Paykeys.Review.Status.Active,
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
