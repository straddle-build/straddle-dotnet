# Straddle C# API

Complete reference of every operation, grouped by resource. See [the README](./README.md) for usage and configuration.

## Contents

- [`Accounts`](#accounts)
  - [Get an account](#get-an-account)
  - [Update an account](#update-an-account)
  - [Create an account](#create-an-account)
  - [List accounts](#list-accounts)
  - [Onboard an account](#onboard-an-account)
  - [Simulate status transitions for a sandbox account](#simulate-status-transitions-for-a-sandbox-account)
- [`CapabilityRequests`](#capabilityrequests)
  - [Create capability requests](#create-capability-requests)
  - [List capability requests](#list-capability-requests)
- [`LinkedBankAccounts`](#linkedbankaccounts)
  - [Create a linked bank account](#create-a-linked-bank-account)
  - [List linked bank accounts](#list-linked-bank-accounts)
  - [Update a linked bank account](#update-a-linked-bank-account)
  - [Get a linked bank account](#get-a-linked-bank-account)
  - [Get an unmasked linked bank account](#get-an-unmasked-linked-bank-account)
  - [Cancel a linked bank account](#cancel-a-linked-bank-account)
- [`Organizations`](#organizations)
  - [Create an organization](#create-an-organization)
  - [List organizations](#list-organizations)
  - [Get an organization](#get-an-organization)
- [`Representatives`](#representatives)
  - [Create a representative](#create-a-representative)
  - [List representatives](#list-representatives)
  - [Update a representative](#update-a-representative)
  - [Get a representative](#get-a-representative)
  - [Get an unmasked representative](#get-an-unmasked-representative)
- [`Bridge`](#bridge)
  - [Create a paykey from bank account details](#create-a-paykey-from-bank-account-details)
  - [Create a paykey from a Plaid token](#create-a-paykey-from-a-plaid-token)
  - [Create a Bridge widget session token](#create-a-bridge-widget-session-token)
  - [Create a paykey from a Quiltt token](#create-a-paykey-from-a-quiltt-token)
- [`Customers`](#customers)
  - [Get a customer](#get-a-customer)
  - [Update a customer](#update-a-customer)
  - [Delete a customer](#delete-a-customer)
  - [List customers](#list-customers)
  - [Create a customer](#create-a-customer)
  - [Get an unmasked customer](#get-an-unmasked-customer)
  - [Refresh a customer review](#refresh-a-customer-review)
  - [`Customers Review`](#customers-review)
    - [Get a customer review](#get-a-customer-review)
    - [Set a customer verification decision](#set-a-customer-verification-decision)
- [`Paykeys`](#paykeys)
  - [Get a paykey](#get-a-paykey)
  - [Get an unmasked paykey](#get-an-unmasked-paykey)
  - [List paykeys](#list-paykeys)
  - [Reveal a paykey token](#reveal-a-paykey-token)
  - [Cancel a paykey](#cancel-a-paykey)
  - [Refresh a paykey review](#refresh-a-paykey-review)
  - [Refresh a paykey balance](#refresh-a-paykey-balance)
  - [Unblock a paykey](#unblock-a-paykey)
  - [`Paykeys Review`](#paykeys-review)
    - [Set a paykey verification decision](#set-a-paykey-verification-decision)
    - [Get a paykey review](#get-a-paykey-review)
- [`Charges`](#charges)
  - [Get a charge](#get-a-charge)
  - [Update a charge](#update-a-charge)
  - [Create a charge](#create-a-charge)
  - [Hold a charge](#hold-a-charge)
  - [Release a charge](#release-a-charge)
  - [Cancel a charge](#cancel-a-charge)
  - [Get an unmasked charge](#get-an-unmasked-charge)
  - [Resubmit a charge](#resubmit-a-charge)
  - [Refund a paid charge](#refund-a-paid-charge)
  - [Upload a proof-of-authorization document for a charge](#upload-a-proof-of-authorization-document-for-a-charge)
- [`FundingEvents`](#fundingevents)
  - [List funding events](#list-funding-events)
  - [Get a funding event](#get-a-funding-event)
  - [Simulate a funding event](#simulate-a-funding-event)
  - [List funding event payments](#list-funding-event-payments)
- [`Payments`](#payments)
  - [List payments](#list-payments)
- [`Payouts`](#payouts)
  - [Get a payout](#get-a-payout)
  - [Update a payout](#update-a-payout)
  - [Create a payout](#create-a-payout)
  - [Hold a payout](#hold-a-payout)
  - [Release a payout](#release-a-payout)
  - [Cancel a payout](#cancel-a-payout)
  - [Get an unmasked payout](#get-an-unmasked-payout)
  - [Resubmit a payout](#resubmit-a-payout)
  - [Upload a proof-of-authorization document for a payout](#upload-a-proof-of-authorization-document-for-a-payout)
- [`AccountSettings`](#accountsettings)
  - [Get account settings](#get-account-settings)

## Setup

```csharp
using Straddle;

// Configured using the BEARER environment variable
var client = new StraddleApiClient();
```

## `Accounts`

Accounts represent businesses that use Straddle through a platform.

### Get an account

Returns the account with the specified `account_id`. Includes the account's status, business profile, capabilities, settings, and access level.

| Direction | Type |
| --- | --- |
| Request | [`AccountRetrieveParams`](./src/Straddle/Models/Accounts/AccountRetrieveParams.cs) |
| Response | [`AccountResponse`](./src/Straddle/Models/Accounts/AccountResponse.cs) |

```csharp
var result = await client.Accounts.Retrieve(
    new global::Straddle.Models.Accounts.AccountRetrieveParams
    {
        AccountID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### Update an account

Updates an account's business profile, metadata, and external ID, then returns the account.

| Direction | Type |
| --- | --- |
| Request | [`AccountUpdateParams`](./src/Straddle/Models/Accounts/AccountUpdateParams.cs) |
| Response | [`AccountResponse`](./src/Straddle/Models/Accounts/AccountResponse.cs) |

```csharp
var result = await client.Accounts.Update(
    new global::Straddle.Models.Accounts.AccountUpdateParams
    {
        AccountID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
        BusinessProfile = new global::Straddle.Models.Accounts.AccountBusinessProfile { Name = "name", Website = "https://example.com" },
    }
);
```

### Create an account

Creates a business account in the specified organization and returns the account.

| Direction | Type |
| --- | --- |
| Request | [`AccountCreateParams`](./src/Straddle/Models/Accounts/AccountCreateParams.cs) |
| Response | [`AccountResponse`](./src/Straddle/Models/Accounts/AccountResponse.cs) |

```csharp
var result = await client.Accounts.Create(
    new global::Straddle.Models.Accounts.AccountCreateParams
    {
        AccessLevel = global::Straddle.Models.Accounts.AccessLevel.Standard,
        AccountType = global::Straddle.Models.Accounts.AccountType.Business,
        BusinessProfile = new global::Straddle.Models.Accounts.AccountBusinessProfile { Name = "name", Website = "https://example.com" },
        OrganizationID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### List accounts

Returns a paginated list of accounts for your platform. Filter the list by status, type, external ID, or text search.

| Direction | Type |
| --- | --- |
| Request | [`AccountListParams`](./src/Straddle/Models/Accounts/AccountListParams.cs) |
| Response | [`AccountList`](./src/Straddle/Models/Accounts/AccountList.cs) |

```csharp
using Straddle.Models.Accounts;

var result = await client.Accounts.List(new AccountListParams());
```

### Onboard an account

Starts onboarding and records the account's acceptance of Straddle's Terms of Service. The account must have at least one representative and one linked bank account. This operation also moves all associated representatives and linked bank accounts to `onboarding`.

| Direction | Type |
| --- | --- |
| Request | [`AccountOnboardParams`](./src/Straddle/Models/Accounts/AccountOnboardParams.cs) |
| Response | [`AccountResponse`](./src/Straddle/Models/Accounts/AccountResponse.cs) |

```csharp
var result = await client.Accounts.Onboard(
    new global::Straddle.Models.Accounts.AccountOnboardParams
    {
        AccountID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
        TermsOfService = new global::Straddle.Models.Accounts.TermsOfService { AcceptedDate = System.DateTimeOffset.Parse("2024-01-01T00:00:00.000Z"), AgreementType = global::Straddle.Models.Accounts.AgreementType.Embedded, AgreementUrl = "agreement_url" },
    }
);
```

### Simulate status transitions for a sandbox account

Simulates an account status transition to `onboarding` or `active` in the sandbox and returns the account.

| Direction | Type |
| --- | --- |
| Request | [`AccountSimulateOnboardingParams`](./src/Straddle/Models/Accounts/AccountSimulateOnboardingParams.cs) |
| Response | [`AccountResponse`](./src/Straddle/Models/Accounts/AccountResponse.cs) |

```csharp
var result = await client.Accounts.SimulateOnboarding(
    new global::Straddle.Models.Accounts.AccountSimulateOnboardingParams
    {
        AccountID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

## `CapabilityRequests`

Capability requests change the payment, customer, and consent types available to an account.

### Create capability requests

Creates one or more capability requests for an account and returns the resulting requests.

| Direction | Type |
| --- | --- |
| Request | [`CapabilityRequestCreateParams`](./src/Straddle/Models/CapabilityRequests/CapabilityRequestCreateParams.cs) |
| Response | [`CapabilityRequestList`](./src/Straddle/Models/CapabilityRequests/CapabilityRequestList.cs) |

```csharp
var result = await client.CapabilityRequests.Create(
    new global::Straddle.Models.CapabilityRequests.CapabilityRequestCreateParams
    {
        AccountID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### List capability requests

Returns a paginated list of capability requests for an account. Filter the list by capability type, category, or status.

| Direction | Type |
| --- | --- |
| Request | [`CapabilityRequestListParams`](./src/Straddle/Models/CapabilityRequests/CapabilityRequestListParams.cs) |
| Response | [`CapabilityRequestList`](./src/Straddle/Models/CapabilityRequests/CapabilityRequestList.cs) |

```csharp
var result = await client.CapabilityRequests.List(
    new global::Straddle.Models.CapabilityRequests.CapabilityRequestListParams
    {
        AccountID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

## `LinkedBankAccounts`

Linked bank accounts connect external bank accounts to an account or platform for charges, payouts, or billing.

### Create a linked bank account

Creates a linked bank account for an account or platform, assigns its payment purposes, and returns the linked bank account.

| Direction | Type |
| --- | --- |
| Request | [`LinkedBankAccountCreateParams`](./src/Straddle/Models/LinkedBankAccounts/LinkedBankAccountCreateParams.cs) |
| Response | [`LinkedBankAccountResponse`](./src/Straddle/Models/LinkedBankAccounts/LinkedBankAccountResponse.cs) |

```csharp
var result = await client.LinkedBankAccounts.Create(
    new global::Straddle.Models.LinkedBankAccounts.LinkedBankAccountCreateParams
    {
        BankAccount = new global::Straddle.Models.LinkedBankAccounts.BankAccount { AccountHolder = "account_holder", AccountNumber = "account_number", RoutingNumber = "routing_number" },
    }
);
```

### List linked bank accounts

Returns a paginated list of linked bank accounts. Filter the list by account, scope, purpose, or status.

| Direction | Type |
| --- | --- |
| Request | [`LinkedBankAccountListParams`](./src/Straddle/Models/LinkedBankAccounts/LinkedBankAccountListParams.cs) |
| Response | [`LinkedBankAccountList`](./src/Straddle/Models/LinkedBankAccounts/LinkedBankAccountList.cs) |

```csharp
using Straddle.Models.LinkedBankAccounts;

var result = await client.LinkedBankAccounts.List(new LinkedBankAccountListParams());
```

### Update a linked bank account

Updates bank account details and metadata, then returns the linked bank account. The linked bank account must have status `created`, or status `onboarding` with `status_detail.reason` set to `stuck`.

| Direction | Type |
| --- | --- |
| Request | [`LinkedBankAccountUpdateParams`](./src/Straddle/Models/LinkedBankAccounts/LinkedBankAccountUpdateParams.cs) |
| Response | [`LinkedBankAccountResponse`](./src/Straddle/Models/LinkedBankAccounts/LinkedBankAccountResponse.cs) |

```csharp
var result = await client.LinkedBankAccounts.Update(
    new global::Straddle.Models.LinkedBankAccounts.LinkedBankAccountUpdateParams
    {
        BankAccount = new global::Straddle.Models.LinkedBankAccounts.LinkedBankAccountUpdateParamsBankAccount { AccountHolder = "account_holder", AccountNumber = "account_number", RoutingNumber = "routing_number" },
        LinkedBankAccountID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### Get a linked bank account

Returns the linked bank account with the specified ID. The response masks the account number.

| Direction | Type |
| --- | --- |
| Request | [`LinkedBankAccountRetrieveParams`](./src/Straddle/Models/LinkedBankAccounts/LinkedBankAccountRetrieveParams.cs) |
| Response | [`LinkedBankAccountResponse`](./src/Straddle/Models/LinkedBankAccounts/LinkedBankAccountResponse.cs) |

```csharp
var result = await client.LinkedBankAccounts.Retrieve(
    new global::Straddle.Models.LinkedBankAccounts.LinkedBankAccountRetrieveParams
    {
        LinkedBankAccountID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### Get an unmasked linked bank account

Returns the linked bank account with the specified ID without masking its account number. This endpoint is available only when Straddle enables data unmasking for the account.

| Direction | Type |
| --- | --- |
| Request | [`LinkedBankAccountListUnmaskedParams`](./src/Straddle/Models/LinkedBankAccounts/LinkedBankAccountListUnmaskedParams.cs) |
| Response | [`UnmaskedLinkedBankAccountResponse`](./src/Straddle/Models/LinkedBankAccounts/UnmaskedLinkedBankAccountResponse.cs) |

```csharp
var result = await client.LinkedBankAccounts.ListUnmasked(
    new global::Straddle.Models.LinkedBankAccounts.LinkedBankAccountListUnmaskedParams
    {
        LinkedBankAccountID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### Cancel a linked bank account

Cancels a linked bank account and returns it with status `canceled`. The linked bank account must have status `created`.

| Direction | Type |
| --- | --- |
| Request | [`LinkedBankAccountCancelParams`](./src/Straddle/Models/LinkedBankAccounts/LinkedBankAccountCancelParams.cs) |
| Response | [`LinkedBankAccountResponse`](./src/Straddle/Models/LinkedBankAccounts/LinkedBankAccountResponse.cs) |

```csharp
var result = await client.LinkedBankAccounts.Cancel(
    new global::Straddle.Models.LinkedBankAccounts.LinkedBankAccountCancelParams
    {
        LinkedBankAccountID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

## `Organizations`

Organizations group related Straddle accounts.

### Create an organization

Creates an organization for your platform and returns it. Organizations group related accounts and users.

| Direction | Type |
| --- | --- |
| Request | [`OrganizationCreateParams`](./src/Straddle/Models/Organizations/OrganizationCreateParams.cs) |
| Response | [`OrganizationResponse`](./src/Straddle/Models/Organizations/OrganizationResponse.cs) |

```csharp
var result = await client.Organizations.Create(new global::Straddle.Models.Organizations.OrganizationCreateParams { Name = "name" });
```

### List organizations

Returns a paginated list of organizations for your platform. Filter the list by name or external ID.

| Direction | Type |
| --- | --- |
| Request | [`OrganizationListParams`](./src/Straddle/Models/Organizations/OrganizationListParams.cs) |
| Response | [`OrganizationList`](./src/Straddle/Models/Organizations/OrganizationList.cs) |

```csharp
using Straddle.Models.Organizations;

var result = await client.Organizations.List(new OrganizationListParams());
```

### Get an organization

Returns the organization with the specified `organization_id`. Includes the organization's name, `external_id`, metadata, and timestamps.

| Direction | Type |
| --- | --- |
| Request | [`OrganizationRetrieveParams`](./src/Straddle/Models/Organizations/OrganizationRetrieveParams.cs) |
| Response | [`OrganizationResponse`](./src/Straddle/Models/Organizations/OrganizationResponse.cs) |

```csharp
var result = await client.Organizations.Retrieve(
    new global::Straddle.Models.Organizations.OrganizationRetrieveParams
    {
        OrganizationID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

## `Representatives`

Representatives are people associated with a business account for ownership, control, or authorization purposes.

### Create a representative

Creates a representative for an account and returns the representative. Relationship fields identify primary representatives, control persons, and owners.

| Direction | Type |
| --- | --- |
| Request | [`RepresentativeCreateParams`](./src/Straddle/Models/Representatives/RepresentativeCreateParams.cs) |
| Response | [`RepresentativeResponse`](./src/Straddle/Models/Representatives/RepresentativeResponse.cs) |

```csharp
var result = await client.Representatives.Create(
    new global::Straddle.Models.Representatives.RepresentativeCreateParams
    {
        AccountID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
        Dob = "1980-01-01",
        Email = "ron.swanson@pawnee.com",
        FirstName = "first_name",
        LastName = "last_name",
        MobileNumber = "+12128675309",
        Relationship = new global::Straddle.Models.Representatives.RepresentativeRelationship { Control = true, Owner = true, Primary = true },
        SsnLast4 = "1234",
    }
);
```

### List representatives

Returns a paginated list of representatives. Filter the list by account, organization, platform, or scope.

| Direction | Type |
| --- | --- |
| Request | [`RepresentativeListParams`](./src/Straddle/Models/Representatives/RepresentativeListParams.cs) |
| Response | [`RepresentativeList`](./src/Straddle/Models/Representatives/RepresentativeList.cs) |

```csharp
using Straddle.Models.Representatives;

var result = await client.Representatives.List(new RepresentativeListParams());
```

### Update a representative

Updates a representative's personal, contact, relationship, external ID, and metadata fields, then returns the representative.

| Direction | Type |
| --- | --- |
| Request | [`RepresentativeUpdateParams`](./src/Straddle/Models/Representatives/RepresentativeUpdateParams.cs) |
| Response | [`RepresentativeResponse`](./src/Straddle/Models/Representatives/RepresentativeResponse.cs) |

```csharp
var result = await client.Representatives.Update(
    new global::Straddle.Models.Representatives.RepresentativeUpdateParams
    {
        Dob = "1980-01-01",
        Email = "ron.swanson@pawnee.com",
        FirstName = "Ron",
        LastName = "Swanson",
        MobileNumber = "+12128675309",
        Relationship = new global::Straddle.Models.Representatives.RepresentativeRelationship { Control = true, Owner = true, Primary = true },
        RepresentativeID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
        SsnLast4 = "1234",
    }
);
```

### Get a representative

Returns the representative with the specified `representative_id`. Includes personal details, verification status, and ownership or control relationship flags.

| Direction | Type |
| --- | --- |
| Request | [`RepresentativeRetrieveParams`](./src/Straddle/Models/Representatives/RepresentativeRetrieveParams.cs) |
| Response | [`RepresentativeResponse`](./src/Straddle/Models/Representatives/RepresentativeResponse.cs) |

```csharp
var result = await client.Representatives.Retrieve(
    new global::Straddle.Models.Representatives.RepresentativeRetrieveParams
    {
        RepresentativeID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### Get an unmasked representative

Returns the representative with the specified ID without masking sensitive fields. This endpoint requires an administrator role.

| Direction | Type |
| --- | --- |
| Request | [`RepresentativeListUnmaskedParams`](./src/Straddle/Models/Representatives/RepresentativeListUnmaskedParams.cs) |
| Response | [`UnmaskedRepresentativeResponse`](./src/Straddle/Models/Representatives/UnmaskedRepresentativeResponse.cs) |

```csharp
var result = await client.Representatives.ListUnmasked(
    new global::Straddle.Models.Representatives.RepresentativeListUnmaskedParams
    {
        RepresentativeID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

## `Bridge`

Bridge connects customer bank accounts and creates paykeys from supported provider tokens or bank account details.

### Create a paykey from bank account details

Creates a paykey directly from a customer's `routing_number`, `account_number`, and `account_type`. Returns the new paykey with its status and bank details.

| Direction | Type |
| --- | --- |
| Request | [`BridgeCreateBankAccountPaykeyParams`](./src/Straddle/Models/Bridge/BridgeCreateBankAccountPaykeyParams.cs) |
| Response | [`PaykeyResponse`](./src/Straddle/Models/Bridge/PaykeyResponse.cs) |

```csharp
var result = await client.Bridge.CreateBankAccountPaykey(
    new global::Straddle.Models.Bridge.BridgeCreateBankAccountPaykeyParams
    {
        AccountNumber = "account_number",
        AccountType = global::Straddle.Models.Bridge.AccountType.Checking,
        CustomerID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
        RoutingNumber = "routing_number",
    }
);
```

### Create a paykey from a Plaid token

Creates a paykey from a customer's `plaid_token`. Returns the created paykey with its status, institution name, and bank details.

| Direction | Type |
| --- | --- |
| Request | [`BridgeCreatePlaidPaykeyParams`](./src/Straddle/Models/Bridge/BridgeCreatePlaidPaykeyParams.cs) |
| Response | [`PaykeyResponse`](./src/Straddle/Models/Bridge/PaykeyResponse.cs) |

```csharp
var result = await client.Bridge.CreatePlaidPaykey(
    new global::Straddle.Models.Bridge.BridgeCreatePlaidPaykeyParams
    {
        CustomerID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
        PlaidToken = "plaid_token",
    }
);
```

### Create a Bridge widget session token

Creates a `bridge_token` for a customer to initialize the Bridge widget. Use this token to connect bank accounts and create paykeys.

| Direction | Type |
| --- | --- |
| Request | [`BridgeCreateTokenParams`](./src/Straddle/Models/Bridge/BridgeCreateTokenParams.cs) |
| Response | [`BridgeTokenResponse`](./src/Straddle/Models/Bridge/BridgeTokenResponse.cs) |

```csharp
var result = await client.Bridge.CreateToken(
    new global::Straddle.Models.Bridge.BridgeCreateTokenParams
    {
        CustomerID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### Create a paykey from a Quiltt token

Creates a paykey from a customer's `quiltt_token`. Returns the created paykey with its unmasked `paykey` value, status, and bank details.

| Direction | Type |
| --- | --- |
| Request | [`BridgeCreateQuilttPaykeyParams`](./src/Straddle/Models/Bridge/BridgeCreateQuilttPaykeyParams.cs) |
| Response | [`RevealedPaykeyResponse`](./src/Straddle/Models/Bridge/RevealedPaykeyResponse.cs) |

```csharp
var result = await client.Bridge.CreateQuilttPaykey(
    new global::Straddle.Models.Bridge.BridgeCreateQuilttPaykeyParams
    {
        CustomerID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
        QuilttToken = "quiltt_token",
    }
);
```

## `Customers`

Customers are individuals or businesses that send or receive payments through your integration.

### Get a customer

Returns a customer by its unique `id`. Includes the customer's profile, verification status, compliance profile, and metadata.

| Direction | Type |
| --- | --- |
| Request | [`CustomerRetrieveParams`](./src/Straddle/Models/Customers/CustomerRetrieveParams.cs) |
| Response | [`CustomerResponse`](./src/Straddle/Models/Customers/CustomerResponse.cs) |

```csharp
var result = await client.Customers.Retrieve(
    new global::Straddle.Models.Customers.CustomerRetrieveParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### Update a customer

Updates an existing customer's profile, status, compliance profile, and metadata. Returns the updated customer record.

| Direction | Type |
| --- | --- |
| Request | [`CustomerUpdateParams`](./src/Straddle/Models/Customers/CustomerUpdateParams.cs) |
| Response | [`CustomerResponse`](./src/Straddle/Models/Customers/CustomerResponse.cs) |

```csharp
var result = await client.Customers.Update(
    new global::Straddle.Models.Customers.CustomerUpdateParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
        Device = new global::Straddle.Models.Customers.CustomerDevice { IPAddress = "192.168.1.1" },
        Email = "user@example.com",
        Name = "name",
        Phone = "phone",
        Status = global::Straddle.Models.Customers.CustomerStatus.Verified,
    }
);
```

### Delete a customer

Permanently deletes a customer record. The deletion cannot be undone. Use this endpoint only to meet regulatory or privacy requirements.

| Direction | Type |
| --- | --- |
| Request | [`CustomerDeleteParams`](./src/Straddle/Models/Customers/CustomerDeleteParams.cs) |
| Response | [`CustomerResponse`](./src/Straddle/Models/Customers/CustomerResponse.cs) |

```csharp
var result = await client.Customers.Delete(
    new global::Straddle.Models.Customers.CustomerDeleteParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### List customers

Returns a paginated list of customers for the account. Optional query parameters filter, search, and sort the results.

| Direction | Type |
| --- | --- |
| Request | [`CustomerListParams`](./src/Straddle/Models/Customers/CustomerListParams.cs) |
| Response | [`CustomerSummaryList`](./src/Straddle/Models/Customers/CustomerSummaryList.cs) |

```csharp
using Straddle.Models.Customers;

var result = await client.Customers.List(new CustomerListParams());
```

### Create a customer

Creates a customer record and starts identity, fraud, and risk assessments. Returns the created customer with its status, profile details, compliance profile, and configuration.

| Direction | Type |
| --- | --- |
| Request | [`CustomerCreateParams`](./src/Straddle/Models/Customers/CustomerCreateParams.cs) |
| Response | [`CustomerResponse`](./src/Straddle/Models/Customers/CustomerResponse.cs) |

```csharp
var result = await client.Customers.Create(
    new global::Straddle.Models.Customers.CustomerCreateParams
    {
        Device = new global::Straddle.Models.Customers.CustomerDevice { IPAddress = "192.168.1.1" },
        Email = "ron.swanson@pawnee.com",
        Name = "Ron Swanson",
        Phone = "+12128675309",
        Type = global::Straddle.Models.Customers.CustomerType.Individual,
    }
);
```

### Get an unmasked customer

Returns unmasked details for a customer, including personally identifiable information. Straddle must enable this endpoint for your account. Use this endpoint only when unmasked data is necessary.

| Direction | Type |
| --- | --- |
| Request | [`CustomerListUnmaskedParams`](./src/Straddle/Models/Customers/CustomerListUnmaskedParams.cs) |
| Response | [`UnmaskedCustomerResponse`](./src/Straddle/Models/Customers/UnmaskedCustomerResponse.cs) |

```csharp
var result = await client.Customers.ListUnmasked(
    new global::Straddle.Models.Customers.CustomerListUnmaskedParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### Refresh a customer review

Starts a new identity review for a customer. The review runs asynchronously. Webhooks and the customer review endpoint return updated results.

| Direction | Type |
| --- | --- |
| Request | [`CustomerRefreshReviewParams`](./src/Straddle/Models/Customers/CustomerRefreshReviewParams.cs) |
| Response | [`CustomerResponse`](./src/Straddle/Models/Customers/CustomerResponse.cs) |

```csharp
var result = await client.Customers.RefreshReview(
    new global::Straddle.Models.Customers.CustomerRefreshReviewParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### `Customers Review`

Customers are individuals or businesses that send or receive payments through your integration.

#### Get a customer review

Returns the results of a customer's identity and fraud review. The response includes decisions, risk and correlation scores, reason codes, watchlist matches, and network alerts.

| Direction | Type |
| --- | --- |
| Request | [`ReviewListParams`](./src/Straddle/Models/Customers/Review/ReviewListParams.cs) |
| Response | [`CustomerReviewResponse`](./src/Straddle/Models/Customers/Review/CustomerReviewResponse.cs) |

```csharp
var result = await client.Customers.Review.List(
    new global::Straddle.Models.Customers.Review.ReviewListParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

#### Set a customer verification decision

Updates the verification decision for a customer. The customer's current `status` must be `review`.

| Direction | Type |
| --- | --- |
| Request | [`ReviewSetVerificationDecisionParams`](./src/Straddle/Models/Customers/Review/ReviewSetVerificationDecisionParams.cs) |
| Response | [`CustomerResponse`](./src/Straddle/Models/Customers/CustomerResponse.cs) |

```csharp
var result = await client.Customers.Review.SetVerificationDecision(
    new global::Straddle.Models.Customers.Review.ReviewSetVerificationDecisionParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
        Status = global::Straddle.Models.Customers.Review.Status.Verified,
    }
);
```

## `Paykeys`

A paykey links a verified customer to a bank account without exposing bank account details. Use a paykey to create charges and payouts.

### Get a paykey

Returns a paykey by `id`, including the masked paykey value and bank account details.

| Direction | Type |
| --- | --- |
| Request | [`PaykeyRetrieveParams`](./src/Straddle/Models/Paykeys/PaykeyRetrieveParams.cs) |
| Response | [`PaykeyResponse`](./src/Straddle/Models/Bridge/PaykeyResponse.cs) |

```csharp
var result = await client.Paykeys.Retrieve(
    new global::Straddle.Models.Paykeys.PaykeyRetrieveParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### Get an unmasked paykey

Returns a paykey by `id`, including the full paykey value and unmasked bank account details. Straddle must enable this endpoint for your account. Use this endpoint only when unmasked data is necessary.

| Direction | Type |
| --- | --- |
| Request | [`PaykeyListUnmaskedParams`](./src/Straddle/Models/Paykeys/PaykeyListUnmaskedParams.cs) |
| Response | [`UnmaskedPaykeyResponse`](./src/Straddle/Models/Paykeys/UnmaskedPaykeyResponse.cs) |

```csharp
var result = await client.Paykeys.ListUnmasked(
    new global::Straddle.Models.Paykeys.PaykeyListUnmaskedParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### List paykeys

Returns a paginated list of paykeys for the account. Optional query parameters filter, search, and sort the results.

| Direction | Type |
| --- | --- |
| Request | [`PaykeyListParams`](./src/Straddle/Models/Paykeys/PaykeyListParams.cs) |
| Response | [`PaykeySummaryList`](./src/Straddle/Models/Paykeys/PaykeySummaryList.cs) |

```csharp
using Straddle.Models.Paykeys;

var result = await client.Paykeys.List(new PaykeyListParams());
```

### Reveal a paykey token

Returns a paykey by `id`, including the full paykey value and masked bank account details.

| Direction | Type |
| --- | --- |
| Request | [`PaykeyRevealParams`](./src/Straddle/Models/Paykeys/PaykeyRevealParams.cs) |
| Response | [`RevealedPaykeyResponse`](./src/Straddle/Models/Bridge/RevealedPaykeyResponse.cs) |

```csharp
var result = await client.Paykeys.Reveal(
    new global::Straddle.Models.Paykeys.PaykeyRevealParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### Cancel a paykey

Cancels a paykey by `id` so it cannot be used for new payments. Accepts an optional cancellation `reason` and returns the updated paykey.

| Direction | Type |
| --- | --- |
| Request | [`PaykeyCancelParams`](./src/Straddle/Models/Paykeys/PaykeyCancelParams.cs) |
| Response | [`PaykeyResponse`](./src/Straddle/Models/Bridge/PaykeyResponse.cs) |

```csharp
var result = await client.Paykeys.Cancel(
    new global::Straddle.Models.Paykeys.PaykeyCancelParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### Refresh a paykey review

Starts a new verification review for a paykey. The review runs asynchronously. Webhooks and the paykey review endpoint return updated results.

| Direction | Type |
| --- | --- |
| Request | [`PaykeyRefreshReviewParams`](./src/Straddle/Models/Paykeys/PaykeyRefreshReviewParams.cs) |
| Response | [`PaykeyResponse`](./src/Straddle/Models/Bridge/PaykeyResponse.cs) |

```csharp
var result = await client.Paykeys.RefreshReview(
    new global::Straddle.Models.Paykeys.PaykeyRefreshReviewParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### Refresh a paykey balance

Starts an asynchronous balance refresh for a paykey. The response returns the paykey before the refresh finishes.

| Direction | Type |
| --- | --- |
| Request | [`PaykeyRefreshBalanceParams`](./src/Straddle/Models/Paykeys/PaykeyRefreshBalanceParams.cs) |
| Response | [`PaykeyResponse`](./src/Straddle/Models/Bridge/PaykeyResponse.cs) |

```csharp
var result = await client.Paykeys.RefreshBalance(
    new global::Straddle.Models.Paykeys.PaykeyRefreshBalanceParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### Unblock a paykey

Unblocks a paykey that was blocked by an `R29` return. The paykey must not have been unblocked before.

| Direction | Type |
| --- | --- |
| Request | [`PaykeyUnblockParams`](./src/Straddle/Models/Paykeys/PaykeyUnblockParams.cs) |
| Response | [`PaykeyResponse`](./src/Straddle/Models/Bridge/PaykeyResponse.cs) |

```csharp
var result = await client.Paykeys.Unblock(
    new global::Straddle.Models.Paykeys.PaykeyUnblockParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### `Paykeys Review`

A paykey links a verified customer to a bank account without exposing bank account details. Use a paykey to create charges and payouts.

#### Set a paykey verification decision

Updates the verification decision for a paykey. The paykey's current `status` must be `review`.

| Direction | Type |
| --- | --- |
| Request | [`ReviewSetVerificationDecisionParams`](./src/Straddle/Models/Paykeys/Review/ReviewSetVerificationDecisionParams.cs) |
| Response | [`PaykeyResponse`](./src/Straddle/Models/Bridge/PaykeyResponse.cs) |

```csharp
var result = await client.Paykeys.Review.SetVerificationDecision(
    new global::Straddle.Models.Paykeys.Review.ReviewSetVerificationDecisionParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
        Status = global::Straddle.Models.Paykeys.Review.Status.Active,
    }
);
```

#### Get a paykey review

Returns a paykey verification review, including the decision, score breakdowns, and result codes.

| Direction | Type |
| --- | --- |
| Request | [`ReviewListParams`](./src/Straddle/Models/Paykeys/Review/ReviewListParams.cs) |
| Response | [`PaykeyReviewResponse`](./src/Straddle/Models/Paykeys/Review/PaykeyReviewResponse.cs) |

```csharp
var result = await client.Paykeys.Review.List(
    new global::Straddle.Models.Paykeys.Review.ReviewListParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

## `Charges`

Charges debit a customer's bank account through a paykey.

### Get a charge

Returns a charge by its unique `id`. Includes payment amount, status history, customer and paykey details, funding IDs, and trace IDs.

| Direction | Type |
| --- | --- |
| Request | [`ChargeRetrieveParams`](./src/Straddle/Models/Charges/ChargeRetrieveParams.cs) |
| Response | [`ChargeResponse`](./src/Straddle/Models/Charges/ChargeResponse.cs) |

```csharp
var result = await client.Charges.Retrieve(
    new global::Straddle.Models.Charges.ChargeRetrieveParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### Update a charge

Updates the description, amount, `payment_date`, or metadata. The charge must have a status of `created` or `on_hold`.

| Direction | Type |
| --- | --- |
| Request | [`ChargeUpdateParams`](./src/Straddle/Models/Charges/ChargeUpdateParams.cs) |
| Response | [`ChargeResponse`](./src/Straddle/Models/Charges/ChargeResponse.cs) |

```csharp
var result = await client.Charges.Update(
    new global::Straddle.Models.Charges.ChargeUpdateParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
        Amount = 10000,
        Description = "Monthly subscription fee",
        PaymentDate = "2024-01-01",
    }
);
```

### Create a charge

Creates a charge against a customer's paykey. Straddle submits the charge for processing on `payment_date` unless the charge is on hold.

| Direction | Type |
| --- | --- |
| Request | [`ChargeCreateParams`](./src/Straddle/Models/Charges/ChargeCreateParams.cs) |
| Response | [`ChargeResponse`](./src/Straddle/Models/Charges/ChargeResponse.cs) |

```csharp
var result = await client.Charges.Create(
    new global::Straddle.Models.Charges.ChargeCreateParams
    {
        Amount = 10000,
        Config = new global::Straddle.Models.Charges.ChargeConfiguration { BalanceCheck = global::Straddle.Models.Charges.BalanceCheckMode.Enabled },
        ConsentType = global::Straddle.Models.Charges.ConsentType.Internet,
        Currency = "USD",
        Description = "Monthly subscription fee",
        Device = new global::Straddle.Models.Charges.PaymentDevice { IPAddress = "192.168.1.1" },
        ExternalID = "external_id",
        Paykey = "paykey",
        PaymentDate = "2024-01-01",
    }
);
```

### Hold a charge

Places a charge on hold to prevent submission for processing. The charge must have a status of `created` or `scheduled`.

| Direction | Type |
| --- | --- |
| Request | [`ChargeHoldParams`](./src/Straddle/Models/Charges/ChargeHoldParams.cs) |
| Response | [`ChargeResponse`](./src/Straddle/Models/Charges/ChargeResponse.cs) |

```csharp
var result = await client.Charges.Hold(new global::Straddle.Models.Charges.ChargeHoldParams { ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7" });
```

### Release a charge

Releases a charge from `on_hold` and returns it to `created` for submission on `payment_date`.

| Direction | Type |
| --- | --- |
| Request | [`ChargeReleaseParams`](./src/Straddle/Models/Charges/ChargeReleaseParams.cs) |
| Response | [`ChargeResponse`](./src/Straddle/Models/Charges/ChargeResponse.cs) |

```csharp
var result = await client.Charges.Release(
    new global::Straddle.Models.Charges.ChargeReleaseParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### Cancel a charge

Cancels a charge. The charge must have a status of `created`, `scheduled`, or `on_hold`.

| Direction | Type |
| --- | --- |
| Request | [`ChargeCancelParams`](./src/Straddle/Models/Charges/ChargeCancelParams.cs) |
| Response | [`ChargeResponse`](./src/Straddle/Models/Charges/ChargeResponse.cs) |

```csharp
var result = await client.Charges.Cancel(
    new global::Straddle.Models.Charges.ChargeCancelParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### Get an unmasked charge

Returns a charge by `id` with sensitive fields unmasked, including the full `paykey` value. Includes payment status history, funding IDs, and trace IDs.

| Direction | Type |
| --- | --- |
| Request | [`ChargeListUnmaskedParams`](./src/Straddle/Models/Charges/ChargeListUnmaskedParams.cs) |
| Response | [`UnmaskedChargeResponse`](./src/Straddle/Models/Charges/UnmaskedChargeResponse.cs) |

```csharp
var result = await client.Charges.ListUnmasked(
    new global::Straddle.Models.Charges.ChargeListUnmaskedParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### Resubmit a charge

Creates a new charge from a failed, reversed, or cancelled charge. The request can override `description`, `external_id`, and `payment_date`. Other payment details come from the original charge.

| Direction | Type |
| --- | --- |
| Request | [`ChargeResubmitParams`](./src/Straddle/Models/Charges/ChargeResubmitParams.cs) |
| Response | [`ChargeResponse`](./src/Straddle/Models/Charges/ChargeResponse.cs) |

```csharp
var result = await client.Charges.Resubmit(
    new global::Straddle.Models.Charges.ChargeResubmitParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### Refund a paid charge

Creates a payout to return funds from a paid charge to the customer's bank account. The payout is linked to the charge through `related_payments`. A charge can be refunded once, either fully or partially.

| Direction | Type |
| --- | --- |
| Request | [`ChargeRefundParams`](./src/Straddle/Models/Charges/ChargeRefundParams.cs) |
| Response | [`PayoutResponse`](./src/Straddle/Models/Charges/PayoutResponse.cs) |

```csharp
var result = await client.Charges.Refund(
    new global::Straddle.Models.Charges.ChargeRefundParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### Upload a proof-of-authorization document for a charge

Uploads a proof-of-authorization document for a charge. A later upload adds another document and does not replace an existing one.

| Direction | Type |
| --- | --- |
| Request | [`ChargeUploadAuthorizationProofParams`](./src/Straddle/Models/Charges/ChargeUploadAuthorizationProofParams.cs) |
| Response | [`ChargeResponse`](./src/Straddle/Models/Charges/ChargeResponse.cs) |

```csharp
var result = await client.Charges.UploadAuthorizationProof(
    new global::Straddle.Models.Charges.ChargeUploadAuthorizationProofParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
        File = new System.IO.MemoryStream(System.Text.Encoding.UTF8.GetBytes("File")),
    }
);
```

## `FundingEvents`

Funding events group charge and payout activity into transfers between Straddle and your linked bank account.

### List funding events

Returns a paginated list of funding event summaries matching the specified filters. Supports filtering by direction, event type, status, trace ID, and creation dates.

| Direction | Type |
| --- | --- |
| Request | [`FundingEventListParams`](./src/Straddle/Models/FundingEvents/FundingEventListParams.cs) |
| Response | [`FundingEventSummaryList`](./src/Straddle/Models/FundingEvents/FundingEventSummaryList.cs) |

```csharp
using Straddle.Models.FundingEvents;

var result = await client.FundingEvents.List(new FundingEventListParams());
```

### Get a funding event

Returns a funding event by its unique identifier, including its current status, status history, and linked bank account details when available.

| Direction | Type |
| --- | --- |
| Request | [`FundingEventRetrieveParams`](./src/Straddle/Models/FundingEvents/FundingEventRetrieveParams.cs) |
| Response | [`FundingEventResponse`](./src/Straddle/Models/FundingEvents/FundingEventResponse.cs) |

```csharp
var result = await client.FundingEvents.Retrieve(
    new global::Straddle.Models.FundingEvents.FundingEventRetrieveParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### Simulate a funding event

Creates a funding event for unfunded charge or payout activity in the sandbox and returns its ID. This endpoint is unavailable in production.

| Direction | Type |
| --- | --- |
| Request | [`FundingEventSimulateParams`](./src/Straddle/Models/FundingEvents/FundingEventSimulateParams.cs) |
| Response | [`FundingEventSimulation`](./src/Straddle/Models/FundingEvents/FundingEventSimulation.cs) |

```csharp
var result = await client.FundingEvents.Simulate(
    new global::Straddle.Models.FundingEvents.FundingEventSimulateParams
    {
        FundingEventJobType = global::Straddle.Models.FundingEvents.FundingEventJobType.Charges,
    }
);
```

### List funding event payments

Returns a paginated list of payments included in the specified funding event `id`. Includes each payment's type, status, amounts, and trace IDs.

| Direction | Type |
| --- | --- |
| Request | [`FundingEventListPaymentsParams`](./src/Straddle/Models/FundingEvents/FundingEventListPaymentsParams.cs) |
| Response | [`FundingEventPaymentList`](./src/Straddle/Models/FundingEvents/FundingEventPaymentList.cs) |

```csharp
var result = await client.FundingEvents.ListPayments(
    new global::Straddle.Models.FundingEvents.FundingEventListPaymentsParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

## `Payments`

Payments provide a combined view of charges and payouts.

### List payments

Returns a paginated list of charges and payouts matching the specified filters. Supports filtering by payment type, status, customer, paykey, amount range, and dates.

| Direction | Type |
| --- | --- |
| Request | [`PaymentListParams`](./src/Straddle/Models/Payments/PaymentListParams.cs) |
| Response | [`PaymentSummaryList`](./src/Straddle/Models/Payments/PaymentSummaryList.cs) |

```csharp
using Straddle.Models.Payments;

var result = await client.Payments.List(new PaymentListParams());
```

## `Payouts`

Payouts send money to a customer's bank account through a paykey.

### Get a payout

Returns a payout by its unique `id`. Includes payment amount, status history, customer and paykey details, funding IDs, and trace IDs.

| Direction | Type |
| --- | --- |
| Request | [`PayoutRetrieveParams`](./src/Straddle/Models/Payouts/PayoutRetrieveParams.cs) |
| Response | [`PayoutResponse`](./src/Straddle/Models/Charges/PayoutResponse.cs) |

```csharp
var result = await client.Payouts.Retrieve(
    new global::Straddle.Models.Payouts.PayoutRetrieveParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### Update a payout

Updates the description, amount, `payment_date`, or metadata. The payout must have a status of `created` or `on_hold`.

| Direction | Type |
| --- | --- |
| Request | [`PayoutUpdateParams`](./src/Straddle/Models/Payouts/PayoutUpdateParams.cs) |
| Response | [`PayoutResponse`](./src/Straddle/Models/Charges/PayoutResponse.cs) |

```csharp
var result = await client.Payouts.Update(
    new global::Straddle.Models.Payouts.PayoutUpdateParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
        Amount = 10000,
        Description = "description",
        PaymentDate = "2024-01-01",
    }
);
```

### Create a payout

Creates a payout to a customer's bank account. Straddle submits the payout for processing on `payment_date` unless the payout is on hold.

| Direction | Type |
| --- | --- |
| Request | [`PayoutCreateParams`](./src/Straddle/Models/Payouts/PayoutCreateParams.cs) |
| Response | [`PayoutResponse`](./src/Straddle/Models/Charges/PayoutResponse.cs) |

```csharp
var result = await client.Payouts.Create(
    new global::Straddle.Models.Payouts.PayoutCreateParams
    {
        Amount = 10000,
        Currency = "USD",
        Description = "Vendor invoice payment",
        Device = new global::Straddle.Models.Charges.PaymentDevice { IPAddress = "192.168.1.1" },
        ExternalID = "external_id",
        Paykey = "paykey",
        PaymentDate = "2024-01-01",
    }
);
```

### Hold a payout

Places a payout on hold to prevent submission for processing. The payout must have a status of `created` or `scheduled`.

| Direction | Type |
| --- | --- |
| Request | [`PayoutHoldParams`](./src/Straddle/Models/Payouts/PayoutHoldParams.cs) |
| Response | [`PayoutResponse`](./src/Straddle/Models/Charges/PayoutResponse.cs) |

```csharp
var result = await client.Payouts.Hold(new global::Straddle.Models.Payouts.PayoutHoldParams { ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7" });
```

### Release a payout

Releases a payout from `on_hold` and returns it to `created` for submission on `payment_date`.

| Direction | Type |
| --- | --- |
| Request | [`PayoutReleaseParams`](./src/Straddle/Models/Payouts/PayoutReleaseParams.cs) |
| Response | [`PayoutResponse`](./src/Straddle/Models/Charges/PayoutResponse.cs) |

```csharp
var result = await client.Payouts.Release(
    new global::Straddle.Models.Payouts.PayoutReleaseParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### Cancel a payout

Cancels a payout. The payout must have a status of `created`, `scheduled`, or `on_hold`.

| Direction | Type |
| --- | --- |
| Request | [`PayoutCancelParams`](./src/Straddle/Models/Payouts/PayoutCancelParams.cs) |
| Response | [`PayoutResponse`](./src/Straddle/Models/Charges/PayoutResponse.cs) |

```csharp
var result = await client.Payouts.Cancel(
    new global::Straddle.Models.Payouts.PayoutCancelParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### Get an unmasked payout

Returns a payout by `id` with sensitive fields unmasked, including the full `paykey` value. Includes payment status history, funding IDs, and trace IDs.

| Direction | Type |
| --- | --- |
| Request | [`PayoutListUnmaskedParams`](./src/Straddle/Models/Payouts/PayoutListUnmaskedParams.cs) |
| Response | [`UnmaskedPayoutResponse`](./src/Straddle/Models/Payouts/UnmaskedPayoutResponse.cs) |

```csharp
var result = await client.Payouts.ListUnmasked(
    new global::Straddle.Models.Payouts.PayoutListUnmaskedParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### Resubmit a payout

Creates a new payout from a failed, reversed, or cancelled payout. The request can override `description`, `external_id`, and `payment_date`. Other payment details come from the original payout.

| Direction | Type |
| --- | --- |
| Request | [`PayoutResubmitParams`](./src/Straddle/Models/Payouts/PayoutResubmitParams.cs) |
| Response | [`PayoutResponse`](./src/Straddle/Models/Charges/PayoutResponse.cs) |

```csharp
var result = await client.Payouts.Resubmit(
    new global::Straddle.Models.Payouts.PayoutResubmitParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```

### Upload a proof-of-authorization document for a payout

Uploads a proof-of-authorization document for a payout. A later upload adds another document and does not replace an existing one.

| Direction | Type |
| --- | --- |
| Request | [`PayoutUploadAuthorizationProofParams`](./src/Straddle/Models/Payouts/PayoutUploadAuthorizationProofParams.cs) |
| Response | [`PayoutResponse`](./src/Straddle/Models/Charges/PayoutResponse.cs) |

```csharp
var result = await client.Payouts.UploadAuthorizationProof(
    new global::Straddle.Models.Payouts.PayoutUploadAuthorizationProofParams
    {
        ID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
        File = new System.IO.MemoryStream(System.Text.Encoding.UTF8.GetBytes("File")),
    }
);
```

## `AccountSettings`

Account settings define payment limits, capabilities, statement details, and policy controls for an account.

### Get account settings

Returns all effective settings for the account, including values inherited from its organization, platform, and system defaults.

| Direction | Type |
| --- | --- |
| Request | [`AccountSettingRetrieveParams`](./src/Straddle/Models/AccountSettings/AccountSettingRetrieveParams.cs) |
| Response | [`AccountSettingsResponse`](./src/Straddle/Models/AccountSettings/AccountSettingsResponse.cs) |

```csharp
var result = await client.AccountSettings.Retrieve(
    new global::Straddle.Models.AccountSettings.AccountSettingRetrieveParams
    {
        AccountID = "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    }
);
```
