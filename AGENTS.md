# AGENTS

## Formatting and linting

After each implementation, run these commands from the solution root:

- `dotnet format`
- `dotnet format --verify-no-changes`
- `dotnet build --no-incremental`

If `dotnet format` is not available, ensure that the .NET 10 SDK is installed and selected, then run the commands above.

After changes in either the `Dynatrace.Api.Client` project or any associated test project, run the solution-wide build command above so both library code and tests are checked.

If the formatting checks or build report errors, fix them before considering the implementation complete.
