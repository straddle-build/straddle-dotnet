## Setting up the environment

To set up the repository, run:

```sh
$ dotnet restore
$ dotnet build
```

This will install required dependencies and build the SDK.

## Modifying/Adding code

Most of this SDK is generated. Commit your customizations on the `scalar-next` branch, directly
or through pull requests: the Scalar platform merges each regeneration into that branch, so
changes committed there are kept rather than overwritten, and a regeneration that conflicts with
them arrives as a pull request from `scalar-merge-conflict` for you to resolve. Never commit to
`scalar-generated`, which holds the pristine generator output. `VERSIONING.md` describes the
whole branch and release flow. The generator will never modify the contents of the `examples/`
directory.

## Using the repository from source

To use a local version of this library from source in another project, add it using a directory reference:

```sh
$ dotnet add reference /path/to/sdk/src/Straddle
```

## Formatting and linting

```sh
$ dotnet tool restore
$ dotnet csharpier format .
```

## Running tests

```sh
$ dotnet test
```

The smoke tests (`src/Straddle.Tests/Services/` and the client-level class beside them) call
every operation once. They skip unless `TEST_API_BASE_URL` names a server, so a plain `dotnet test`
never calls the real API. To run them against a mock or staging server:

```sh
$ TEST_API_BASE_URL=http://localhost:4010 dotnet test --filter Category=ScalarSmoke
```
