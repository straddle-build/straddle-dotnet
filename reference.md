# Straddle Api C# Reference

## Accounts

### Create

```csharp
Task<AccountResponse> Create(AccountCreateParams parameters, CancellationToken cancellationToken = default)
```

- HTTP: `POST /v1/accounts`
- Summary: Create an account

### Retrieve

```csharp
Task<AccountResponse> Retrieve(AccountRetrieveParams parameters, CancellationToken cancellationToken = default)
Task<AccountResponse> Retrieve(string accountID, AccountRetrieveParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/accounts/{account_id}`
- Summary: Get an account

### Update

```csharp
Task<AccountResponse> Update(AccountUpdateParams parameters, CancellationToken cancellationToken = default)
Task<AccountResponse> Update(string accountID, AccountUpdateParams parameters, CancellationToken cancellationToken = default)
```

- HTTP: `PUT /v1/accounts/{account_id}`
- Summary: Update an account

### List

```csharp
Task<AccountList> List(AccountListParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/accounts`
- Summary: List accounts

### Onboard

```csharp
Task<AccountResponse> Onboard(AccountOnboardParams parameters, CancellationToken cancellationToken = default)
Task<AccountResponse> Onboard(string accountID, AccountOnboardParams parameters, CancellationToken cancellationToken = default)
```

- HTTP: `POST /v1/accounts/{account_id}/onboard`
- Summary: Onboard an account

### SimulateOnboarding

```csharp
Task<AccountResponse> SimulateOnboarding(AccountSimulateOnboardingParams parameters, CancellationToken cancellationToken = default)
Task<AccountResponse> SimulateOnboarding(string accountID, AccountSimulateOnboardingParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `POST /v1/accounts/{account_id}/simulate`
- Summary: Simulate status transitions for a sandbox account

## CapabilityRequests

### Create

```csharp
Task<CapabilityRequestList> Create(CapabilityRequestCreateParams parameters, CancellationToken cancellationToken = default)
Task<CapabilityRequestList> Create(string accountID, CapabilityRequestCreateParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `POST /v1/accounts/{account_id}/capability_requests`
- Summary: Create capability requests

### List

```csharp
Task<CapabilityRequestList> List(CapabilityRequestListParams parameters, CancellationToken cancellationToken = default)
Task<CapabilityRequestList> List(string accountID, CapabilityRequestListParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/accounts/{account_id}/capability_requests`
- Summary: List capability requests

## LinkedBankAccounts

### Create

```csharp
Task<LinkedBankAccountResponse> Create(LinkedBankAccountCreateParams parameters, CancellationToken cancellationToken = default)
```

- HTTP: `POST /v1/linked_bank_accounts`
- Summary: Create a linked bank account

### Retrieve

```csharp
Task<LinkedBankAccountResponse> Retrieve(LinkedBankAccountRetrieveParams parameters, CancellationToken cancellationToken = default)
Task<LinkedBankAccountResponse> Retrieve(string linkedBankAccountID, LinkedBankAccountRetrieveParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/linked_bank_accounts/{linked_bank_account_id}`
- Summary: Get a linked bank account

### Update

```csharp
Task<LinkedBankAccountResponse> Update(LinkedBankAccountUpdateParams parameters, CancellationToken cancellationToken = default)
Task<LinkedBankAccountResponse> Update(string linkedBankAccountID, LinkedBankAccountUpdateParams parameters, CancellationToken cancellationToken = default)
```

- HTTP: `PUT /v1/linked_bank_accounts/{linked_bank_account_id}`
- Summary: Update a linked bank account

### List

```csharp
Task<LinkedBankAccountList> List(LinkedBankAccountListParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/linked_bank_accounts`
- Summary: List linked bank accounts

### Cancel

```csharp
Task<LinkedBankAccountResponse> Cancel(LinkedBankAccountCancelParams parameters, CancellationToken cancellationToken = default)
Task<LinkedBankAccountResponse> Cancel(string linkedBankAccountID, LinkedBankAccountCancelParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `PATCH /v1/linked_bank_accounts/{linked_bank_account_id}/cancel`
- Summary: Cancel a linked bank account

### ListUnmasked

```csharp
Task<UnmaskedLinkedBankAccountResponse> ListUnmasked(LinkedBankAccountListUnmaskedParams parameters, CancellationToken cancellationToken = default)
Task<UnmaskedLinkedBankAccountResponse> ListUnmasked(string linkedBankAccountID, LinkedBankAccountListUnmaskedParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/linked_bank_accounts/{linked_bank_account_id}/unmask`
- Summary: Get an unmasked linked bank account

## Organizations

### Create

```csharp
Task<OrganizationResponse> Create(OrganizationCreateParams parameters, CancellationToken cancellationToken = default)
```

- HTTP: `POST /v1/organizations`
- Summary: Create an organization

### Retrieve

```csharp
Task<OrganizationResponse> Retrieve(OrganizationRetrieveParams parameters, CancellationToken cancellationToken = default)
Task<OrganizationResponse> Retrieve(string organizationID, OrganizationRetrieveParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/organizations/{organization_id}`
- Summary: Get an organization

### List

```csharp
Task<OrganizationList> List(OrganizationListParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/organizations`
- Summary: List organizations

## Representatives

### Create

```csharp
Task<RepresentativeResponse> Create(RepresentativeCreateParams parameters, CancellationToken cancellationToken = default)
```

- HTTP: `POST /v1/representatives`
- Summary: Create a representative

### Retrieve

```csharp
Task<RepresentativeResponse> Retrieve(RepresentativeRetrieveParams parameters, CancellationToken cancellationToken = default)
Task<RepresentativeResponse> Retrieve(string representativeID, RepresentativeRetrieveParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/representatives/{representative_id}`
- Summary: Get a representative

### Update

```csharp
Task<RepresentativeResponse> Update(RepresentativeUpdateParams parameters, CancellationToken cancellationToken = default)
Task<RepresentativeResponse> Update(string representativeID, RepresentativeUpdateParams parameters, CancellationToken cancellationToken = default)
```

- HTTP: `PUT /v1/representatives/{representative_id}`
- Summary: Update a representative

### List

```csharp
Task<RepresentativeList> List(RepresentativeListParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/representatives`
- Summary: List representatives

### ListUnmasked

```csharp
Task<UnmaskedRepresentativeResponse> ListUnmasked(RepresentativeListUnmaskedParams parameters, CancellationToken cancellationToken = default)
Task<UnmaskedRepresentativeResponse> ListUnmasked(string representativeID, RepresentativeListUnmaskedParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/representatives/{representative_id}/unmask`
- Summary: Get an unmasked representative

## Bridge

### CreateBankAccountPaykey

```csharp
Task<PaykeyResponse> CreateBankAccountPaykey(BridgeCreateBankAccountPaykeyParams parameters, CancellationToken cancellationToken = default)
```

- HTTP: `POST /v1/bridge/bank_account`
- Summary: Create a paykey from bank account details

### CreatePlaidPaykey

```csharp
Task<PaykeyResponse> CreatePlaidPaykey(BridgeCreatePlaidPaykeyParams parameters, CancellationToken cancellationToken = default)
```

- HTTP: `POST /v1/bridge/plaid`
- Summary: Create a paykey from a Plaid token

### CreateQuilttPaykey

```csharp
Task<RevealedPaykeyResponse> CreateQuilttPaykey(BridgeCreateQuilttPaykeyParams parameters, CancellationToken cancellationToken = default)
```

- HTTP: `POST /v1/bridge/quiltt`
- Summary: Create a paykey from a Quiltt token

### CreateToken

```csharp
Task<BridgeTokenResponse> CreateToken(BridgeCreateTokenParams parameters, CancellationToken cancellationToken = default)
```

- HTTP: `POST /v1/bridge/initialize`
- Summary: Create a Bridge widget session token

## Customers

### Create

```csharp
Task<CustomerResponse> Create(CustomerCreateParams parameters, CancellationToken cancellationToken = default)
```

- HTTP: `POST /v1/customers`
- Summary: Create a customer

### Retrieve

```csharp
Task<CustomerResponse> Retrieve(CustomerRetrieveParams parameters, CancellationToken cancellationToken = default)
Task<CustomerResponse> Retrieve(string id, CustomerRetrieveParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/customers/{id}`
- Summary: Get a customer

### Update

```csharp
Task<CustomerResponse> Update(CustomerUpdateParams parameters, CancellationToken cancellationToken = default)
Task<CustomerResponse> Update(string id, CustomerUpdateParams parameters, CancellationToken cancellationToken = default)
```

- HTTP: `PUT /v1/customers/{id}`
- Summary: Update a customer

### List

```csharp
Task<CustomerSummaryList> List(CustomerListParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/customers`
- Summary: List customers

### Delete

```csharp
Task<CustomerResponse> Delete(CustomerDeleteParams parameters, CancellationToken cancellationToken = default)
Task<CustomerResponse> Delete(string id, CustomerDeleteParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `DELETE /v1/customers/{id}`
- Summary: Delete a customer

### ListUnmasked

```csharp
Task<UnmaskedCustomerResponse> ListUnmasked(CustomerListUnmaskedParams parameters, CancellationToken cancellationToken = default)
Task<UnmaskedCustomerResponse> ListUnmasked(string id, CustomerListUnmaskedParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/customers/{id}/unmasked`
- Summary: Get an unmasked customer

### RefreshReview

```csharp
Task<CustomerResponse> RefreshReview(CustomerRefreshReviewParams parameters, CancellationToken cancellationToken = default)
Task<CustomerResponse> RefreshReview(string id, CustomerRefreshReviewParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `PUT /v1/customers/{id}/refresh_review`
- Summary: Refresh a customer review

## Customers.Review

### List

```csharp
Task<CustomerReviewResponse> List(ReviewListParams parameters, CancellationToken cancellationToken = default)
Task<CustomerReviewResponse> List(string id, ReviewListParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/customers/{id}/review`
- Summary: Get a customer review

### SetVerificationDecision

```csharp
Task<CustomerResponse> SetVerificationDecision(ReviewSetVerificationDecisionParams parameters, CancellationToken cancellationToken = default)
Task<CustomerResponse> SetVerificationDecision(string id, ReviewSetVerificationDecisionParams parameters, CancellationToken cancellationToken = default)
```

- HTTP: `PATCH /v1/customers/{id}/review`
- Summary: Set a customer verification decision

## Paykeys

### Retrieve

```csharp
Task<PaykeyResponse> Retrieve(PaykeyRetrieveParams parameters, CancellationToken cancellationToken = default)
Task<PaykeyResponse> Retrieve(string id, PaykeyRetrieveParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/paykeys/{id}`
- Summary: Get a paykey

### List

```csharp
Task<PaykeySummaryList> List(PaykeyListParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/paykeys`
- Summary: List paykeys

### Cancel

```csharp
Task<PaykeyResponse> Cancel(PaykeyCancelParams parameters, CancellationToken cancellationToken = default)
Task<PaykeyResponse> Cancel(string id, PaykeyCancelParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `PUT /v1/paykeys/{id}/cancel`
- Summary: Cancel a paykey

### ListUnmasked

```csharp
Task<UnmaskedPaykeyResponse> ListUnmasked(PaykeyListUnmaskedParams parameters, CancellationToken cancellationToken = default)
Task<UnmaskedPaykeyResponse> ListUnmasked(string id, PaykeyListUnmaskedParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/paykeys/{id}/unmasked`
- Summary: Get an unmasked paykey

### RefreshBalance

```csharp
Task<PaykeyResponse> RefreshBalance(PaykeyRefreshBalanceParams parameters, CancellationToken cancellationToken = default)
Task<PaykeyResponse> RefreshBalance(string id, PaykeyRefreshBalanceParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `PUT /v1/paykeys/{id}/refresh_balance`
- Summary: Refresh a paykey balance

### RefreshReview

```csharp
Task<PaykeyResponse> RefreshReview(PaykeyRefreshReviewParams parameters, CancellationToken cancellationToken = default)
Task<PaykeyResponse> RefreshReview(string id, PaykeyRefreshReviewParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `PUT /v1/paykeys/{id}/refresh_review`
- Summary: Refresh a paykey review

### Reveal

```csharp
Task<RevealedPaykeyResponse> Reveal(PaykeyRevealParams parameters, CancellationToken cancellationToken = default)
Task<RevealedPaykeyResponse> Reveal(string id, PaykeyRevealParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/paykeys/{id}/reveal`
- Summary: Reveal a paykey token

### Unblock

```csharp
Task<PaykeyResponse> Unblock(PaykeyUnblockParams parameters, CancellationToken cancellationToken = default)
Task<PaykeyResponse> Unblock(string id, PaykeyUnblockParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `PATCH /v1/paykeys/{id}/unblock`
- Summary: Unblock a paykey

## Paykeys.Review

### List

```csharp
Task<PaykeyReviewResponse> List(ReviewListParams parameters, CancellationToken cancellationToken = default)
Task<PaykeyReviewResponse> List(string id, ReviewListParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/paykeys/{id}/review`
- Summary: Get a paykey review

### SetVerificationDecision

```csharp
Task<PaykeyResponse> SetVerificationDecision(ReviewSetVerificationDecisionParams parameters, CancellationToken cancellationToken = default)
Task<PaykeyResponse> SetVerificationDecision(string id, ReviewSetVerificationDecisionParams parameters, CancellationToken cancellationToken = default)
```

- HTTP: `PATCH /v1/paykeys/{id}/review`
- Summary: Set a paykey verification decision

## Charges

### Create

```csharp
Task<ChargeResponse> Create(ChargeCreateParams parameters, CancellationToken cancellationToken = default)
```

- HTTP: `POST /v1/charges`
- Summary: Create a charge

### Retrieve

```csharp
Task<ChargeResponse> Retrieve(ChargeRetrieveParams parameters, CancellationToken cancellationToken = default)
Task<ChargeResponse> Retrieve(string id, ChargeRetrieveParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/charges/{id}`
- Summary: Get a charge

### Update

```csharp
Task<ChargeResponse> Update(ChargeUpdateParams parameters, CancellationToken cancellationToken = default)
Task<ChargeResponse> Update(string id, ChargeUpdateParams parameters, CancellationToken cancellationToken = default)
```

- HTTP: `PUT /v1/charges/{id}`
- Summary: Update a charge

### Cancel

```csharp
Task<ChargeResponse> Cancel(ChargeCancelParams parameters, CancellationToken cancellationToken = default)
Task<ChargeResponse> Cancel(string id, ChargeCancelParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `PUT /v1/charges/{id}/cancel`
- Summary: Cancel a charge

### Hold

```csharp
Task<ChargeResponse> Hold(ChargeHoldParams parameters, CancellationToken cancellationToken = default)
Task<ChargeResponse> Hold(string id, ChargeHoldParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `PUT /v1/charges/{id}/hold`
- Summary: Hold a charge

### ListUnmasked

```csharp
Task<UnmaskedChargeResponse> ListUnmasked(ChargeListUnmaskedParams parameters, CancellationToken cancellationToken = default)
Task<UnmaskedChargeResponse> ListUnmasked(string id, ChargeListUnmaskedParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/charges/{id}/unmask`
- Summary: Get an unmasked charge

### Refund

```csharp
Task<PayoutResponse> Refund(ChargeRefundParams parameters, CancellationToken cancellationToken = default)
Task<PayoutResponse> Refund(string id, ChargeRefundParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `POST /v1/charges/{id}/refund`
- Summary: Refund a paid charge

### Release

```csharp
Task<ChargeResponse> Release(ChargeReleaseParams parameters, CancellationToken cancellationToken = default)
Task<ChargeResponse> Release(string id, ChargeReleaseParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `PUT /v1/charges/{id}/release`
- Summary: Release a charge

### Resubmit

```csharp
Task<ChargeResponse> Resubmit(ChargeResubmitParams parameters, CancellationToken cancellationToken = default)
Task<ChargeResponse> Resubmit(string id, ChargeResubmitParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `POST /v1/charges/{id}/resubmit`
- Summary: Resubmit a charge

### UploadAuthorizationProof

```csharp
Task<ChargeResponse> UploadAuthorizationProof(ChargeUploadAuthorizationProofParams parameters, CancellationToken cancellationToken = default)
Task<ChargeResponse> UploadAuthorizationProof(string id, ChargeUploadAuthorizationProofParams parameters, CancellationToken cancellationToken = default)
```

- HTTP: `POST /v1/charges/{id}/authorization`
- Summary: Upload a proof-of-authorization document for a charge

## FundingEvents

### Retrieve

```csharp
Task<FundingEventResponse> Retrieve(FundingEventRetrieveParams parameters, CancellationToken cancellationToken = default)
Task<FundingEventResponse> Retrieve(string id, FundingEventRetrieveParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/funding_events/{id}`
- Summary: Get a funding event

### List

```csharp
Task<FundingEventSummaryList> List(FundingEventListParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/funding_events`
- Summary: List funding events

### ListPayments

```csharp
Task<FundingEventPaymentList> ListPayments(FundingEventListPaymentsParams parameters, CancellationToken cancellationToken = default)
Task<FundingEventPaymentList> ListPayments(string id, FundingEventListPaymentsParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/funding_event_payments/{id}`
- Summary: List funding event payments

### Simulate

```csharp
Task<FundingEventSimulation> Simulate(FundingEventSimulateParams parameters, CancellationToken cancellationToken = default)
```

- HTTP: `POST /v1/funding_events/simulate`
- Summary: Simulate a funding event

## Payments

### List

```csharp
Task<PaymentSummaryList> List(PaymentListParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/payments`
- Summary: List payments

## Payouts

### Create

```csharp
Task<PayoutResponse> Create(PayoutCreateParams parameters, CancellationToken cancellationToken = default)
```

- HTTP: `POST /v1/payouts`
- Summary: Create a payout

### Retrieve

```csharp
Task<PayoutResponse> Retrieve(PayoutRetrieveParams parameters, CancellationToken cancellationToken = default)
Task<PayoutResponse> Retrieve(string id, PayoutRetrieveParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/payouts/{id}`
- Summary: Get a payout

### Update

```csharp
Task<PayoutResponse> Update(PayoutUpdateParams parameters, CancellationToken cancellationToken = default)
Task<PayoutResponse> Update(string id, PayoutUpdateParams parameters, CancellationToken cancellationToken = default)
```

- HTTP: `PUT /v1/payouts/{id}`
- Summary: Update a payout

### Cancel

```csharp
Task<PayoutResponse> Cancel(PayoutCancelParams parameters, CancellationToken cancellationToken = default)
Task<PayoutResponse> Cancel(string id, PayoutCancelParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `PUT /v1/payouts/{id}/cancel`
- Summary: Cancel a payout

### Hold

```csharp
Task<PayoutResponse> Hold(PayoutHoldParams parameters, CancellationToken cancellationToken = default)
Task<PayoutResponse> Hold(string id, PayoutHoldParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `PUT /v1/payouts/{id}/hold`
- Summary: Hold a payout

### ListUnmasked

```csharp
Task<UnmaskedPayoutResponse> ListUnmasked(PayoutListUnmaskedParams parameters, CancellationToken cancellationToken = default)
Task<UnmaskedPayoutResponse> ListUnmasked(string id, PayoutListUnmaskedParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/payouts/{id}/unmask`
- Summary: Get an unmasked payout

### Release

```csharp
Task<PayoutResponse> Release(PayoutReleaseParams parameters, CancellationToken cancellationToken = default)
Task<PayoutResponse> Release(string id, PayoutReleaseParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `PUT /v1/payouts/{id}/release`
- Summary: Release a payout

### Resubmit

```csharp
Task<PayoutResponse> Resubmit(PayoutResubmitParams parameters, CancellationToken cancellationToken = default)
Task<PayoutResponse> Resubmit(string id, PayoutResubmitParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `POST /v1/payouts/{id}/resubmit`
- Summary: Resubmit a payout

### UploadAuthorizationProof

```csharp
Task<PayoutResponse> UploadAuthorizationProof(PayoutUploadAuthorizationProofParams parameters, CancellationToken cancellationToken = default)
Task<PayoutResponse> UploadAuthorizationProof(string id, PayoutUploadAuthorizationProofParams parameters, CancellationToken cancellationToken = default)
```

- HTTP: `POST /v1/payouts/{id}/authorization`
- Summary: Upload a proof-of-authorization document for a payout

## AccountSettings

### Retrieve

```csharp
Task<AccountSettingsResponse> Retrieve(AccountSettingRetrieveParams parameters, CancellationToken cancellationToken = default)
Task<AccountSettingsResponse> Retrieve(string accountID, AccountSettingRetrieveParams? parameters = null, CancellationToken cancellationToken = default)
```

- HTTP: `GET /v1/account_settings/{account_id}`
- Summary: Get account settings
