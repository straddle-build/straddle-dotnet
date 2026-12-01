# Changelog

## [1.1.1](https://github.com/straddle-build/straddle-dotnet/compare/v1.1.0...v1.1.1) (2026-12-01)


### Chores

* **api:** update generated SDK content ([31198ad](https://github.com/straddle-build/straddle-dotnet/commit/31198ad1736da090199ed2b6732f96f99d54f9ab))


### Documentation

* hand README.md ownership to Scalar readme.sections config ([9d5370b](https://github.com/straddle-build/straddle-dotnet/commit/9d5370b4cf22a0fbd751a2b9ce98006a48490078))

## [1.1.0](https://github.com/straddle-build/straddle-dotnet/compare/v1.0.4...v1.1.0) (2026-12-01)


### ⚠ BREAKING CHANGES

* **api:** 8 breaking changes to the SDK surface.
    - request-shape `CapabilityRequestCreateParams.charges.daily_amount` — shape kinds differ (primitive vs primitive) (breaking: changed in a way existing callers can observe)
    - request-shape `CapabilityRequestCreateParams.charges.max_amount` — shape kinds differ (primitive vs primitive) (breaking: changed in a way existing callers can observe)
    - request-shape `CapabilityRequestCreateParams.charges.monthly_amount` — shape kinds differ (primitive vs primitive) (breaking: changed in a way existing callers can observe)
    - request-shape `CapabilityRequestCreateParams.payouts.daily_amount` — shape kinds differ (primitive vs primitive) (breaking: changed in a way existing callers can observe)
    - request-shape `CapabilityRequestCreateParams.payouts.max_amount` — shape kinds differ (primitive vs primitive) (breaking: changed in a way existing callers can observe)
    - request-shape `CapabilityRequestCreateParams.payouts.monthly_amount` — shape kinds differ (primitive vs primitive) (breaking: changed in a way existing callers can observe)
    - types-classes `AccountSettings:AccountSettingsAccountSettings` — record only in before (breaking: removed; AccountSettingAccountSettings appeared in its place, likely a rename)
    - types-classes `Accounts:AccountType2` — enum only in before (breaking: removed; TypeModel appeared in its place, likely a rename)

### Features

* **api:** update SDK surface (10 changes) ([9f0a0bd](https://github.com/straddle-build/straddle-dotnet/commit/9f0a0bd33d0efffe361ba8043a9949ea3971df1c))


### Chores

* release 1.1.0 ([61c37d1](https://github.com/straddle-build/straddle-dotnet/commit/61c37d10e9ebf43cce82663da2efd8cbfffd1e74))
* temporarily align conflicting files for Scalar 0.47.0 / API 1.0.6 regeneration ([b31ef09](https://github.com/straddle-build/straddle-dotnet/commit/b31ef09fcdb4429242b2ceb975db6d7d907c3075))


### Documentation

* refresh .NET SDK quickstart and usage guide ([#5](https://github.com/straddle-build/straddle-dotnet/issues/5)) ([5157026](https://github.com/straddle-build/straddle-dotnet/commit/515702655f94e758fb573e4bf1f9c1082c1f83bf))
* restore .NET README quickstart after 1.0.6 sync ([47b4ce4](https://github.com/straddle-build/straddle-dotnet/commit/47b4ce489a7eefaf0294db12c19685a10bbca944))

## [1.0.4](https://github.com/straddle-build/straddle-dotnet/compare/v1.0.0...v1.0.4) (2026-09-13)


### ⚠ BREAKING CHANGES

* **api:** 16 breaking changes to the SDK surface.
    - Response content type of `bridge.createBankAccountPaykey` changed from `text/plain` to `application/json`.
    - `400` error response of `bridge.createBankAccountPaykey` changed from `error_response` to `error_response`.
    - Response content type of `customers.create` changed from `text/plain` to `application/json`.
    - `400` error response of `customers.create` changed from `error_response` to `error_response`.
    - Response content type of `charges.create` changed from `text/plain` to `application/json`.
    - `400` error response of `charges.create` changed from `error_response` to `error_response`.
    - Response content type of `payouts.create` changed from `text/plain` to `application/json`.
    - `400` error response of `payouts.create` changed from `error_response` to `error_response`.
    - Property `payout.created_at` is now required.
    - Property `payout.created_at` type changed from `string<date-time> | null` to `string<date-time>`.
    - Property `payout.updated_at` is now required.
    - Property `payout.updated_at` type changed from `string<date-time> | null` to `string<date-time>`.
    - Property `unmasked_payout.created_at` is now required.
    - Property `unmasked_payout.created_at` type changed from `string<date-time> | null` to `string<date-time>`.
    - Property `unmasked_payout.updated_at` is now required.
    - Property `unmasked_payout.updated_at` type changed from `string<date-time> | null` to `string<date-time>`.
* **api:** 4 breaking changes to the SDK surface.
    - Property `embed_error_response.data` type changed from `unknown | null` to `unknown`.
    - Schema `customer_address` shape changed.
    - Schema `unmasked_compliance_profile` shape changed.
    - Schema `compliance_profile` shape changed.

### Features

* **api:** update property embed_error_response.data (+3 more changes) ([05596e3](https://github.com/straddle-build/straddle-dotnet/commit/05596e379e282ac44d6d4ebc483b7a8e003fbea1))
* **api:** update SDK surface (17 changes) ([35d8752](https://github.com/straddle-build/straddle-dotnet/commit/35d87521180deeb3536b1061e7f7654cf0334806))


### Chores

* release 1.0.3 ([2758547](https://github.com/straddle-build/straddle-dotnet/commit/275854789428ed18d9129ba6618e417907a8dcf1))
* release 1.0.3 ([a77e324](https://github.com/straddle-build/straddle-dotnet/commit/a77e3243ce275bc0234b324ba56875697b3a906b))
* release 1.0.4 ([d5b5f2a](https://github.com/straddle-build/straddle-dotnet/commit/d5b5f2ab397c9e52ed520ea61c5960c05cb9599f))
* release 1.0.4 ([25b03e0](https://github.com/straddle-build/straddle-dotnet/commit/25b03e094fed9ac55cd98f51cc2b2f6d685597ec))

## [1.0.0](https://github.com/straddle-build/straddle-dotnet/compare/v0.1.0...v1.0.0) (2026-09-03)


### Features

* **api:** initial SDK generation ([ccbcc3b](https://github.com/straddle-build/straddle-dotnet/commit/ccbcc3bde4d7c4646aff1db73ce51e4c28ca6689))


### Chores

* **api:** update generated SDK content ([40587fa](https://github.com/straddle-build/straddle-dotnet/commit/40587fa64edaa37b03c43a2a55e2c48274418914))
* **api:** update generated SDK content ([886ec71](https://github.com/straddle-build/straddle-dotnet/commit/886ec719167a9afea35eca16996ec9863b0eee64))
* release 1.0.0 ([aee65be](https://github.com/straddle-build/straddle-dotnet/commit/aee65be2485ed63da65690898fe8a92c23518cfb))
* release 1.0.0 ([06177b3](https://github.com/straddle-build/straddle-dotnet/commit/06177b318addfdab0248e7b358d024a4d23c970d))
