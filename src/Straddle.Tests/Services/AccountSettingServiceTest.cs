namespace Straddle.Tests.Services;

/// <summary>
/// Smoke tests for <c>client.AccountSettings</c>. They skip unless <c>TEST_API_BASE_URL</c> is set; see
/// <c>SmokeSupport.cs</c> for how to run them.
/// </summary>
[global::Xunit.Trait("Category", "ScalarSmoke")]
public sealed class AccountSettingServiceTest
{
    [global::Xunit.Fact(DisplayName = "retrieve: required params")]
    public global::System.Threading.Tasks.Task RetrieveRequiredParams() =>
        global::Straddle.Tests.SmokeSupport.Run(
            "accountSettings.retrieve:required",
            "retrieve",
            "/v1/account_settings/{account_id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.AccountSettings.Retrieve(
                    new global::Straddle.Models.AccountSettings.AccountSettingRetrieveParams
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
            "accountSettings.retrieve:all",
            "retrieve",
            "/v1/account_settings/{account_id}",
            static async (client, cancellationToken) =>
            {
                _ = await client.AccountSettings.Retrieve(
                    new global::Straddle.Models.AccountSettings.AccountSettingRetrieveParams
                    {
                        AccountID = "smoke",
                        CorrelationID = "smoke",
                        RequestID = "smoke",
                    },
                    cancellationToken: cancellationToken
                );
            }
        );
}
