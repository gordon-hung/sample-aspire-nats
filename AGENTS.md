# AGENTS.md

Instructions for AI coding agents (Codex, Claude Code, GitHub Copilot, Cursor and similar tools) working in **sample-aspire-nats**.

## Read the README first

Before changing anything, read the project documentation:

- [README.md](README.md) - English
- [README.zh-TW.md](README.zh-TW.md) - Traditional Chinese (繁體中文)

The README explains what this sample demonstrates, how it is organised and how to run it. Treat it as the source of truth for the intent of the project.

**Keep both README files in sync.** When a change affects behaviour, configuration, setup steps or project structure described in the README, update `README.md` and `README.zh-TW.md` in the same change.

## Repository facts

- GitHub: `gordon-hung/sample-aspire-nats`
- Solution: `SampleAspireNats.sln`
- Target framework: .NET 11 (`net11.0`), defined once in `Directory.Build.props` together with `ImplicitUsings` and `Nullable`. Do not add `<TargetFramework>` to individual project files.
- Projects:
  - `SampleAspireNats.AppHost/SampleAspireNats.AppHost.csproj` (Aspire app host)
  - `SampleAspireNats.ClientApp.UnitTest/SampleAspireNats.ClientApp.UnitTest.csproj` (tests)
  - `SampleAspireNats.ClientApp/SampleAspireNats.ClientApp.csproj` (web)
  - `SampleAspireNats.ServiceApp.UnitTest/SampleAspireNats.ServiceApp.UnitTest.csproj` (tests)
  - `SampleAspireNats.ServiceApp/SampleAspireNats.ServiceApp.csproj` (web)
  - `SampleAspireNats.ServiceDefaults/SampleAspireNats.ServiceDefaults.csproj` (library)

## Build and test

```bash
dotnet restore
dotnet build
dotnet test
```

Tests must stay isolated: never connect to a real NATS server, OpenTelemetry collector or any other external service. Replace clients with substitutes or in-memory implementations, and start the app through `IsolatedAppFactory`. Keep line coverage at 80% or above, and make sure `dotnet build` succeeds without new warnings.

CI runs on GitHub Actions: `.github/workflows/build.yml`, `.github/workflows/coverage.yml`, `.github/workflows/osv-scanner.yml`, `.github/workflows/sonarcloud.yml`. The OSV-Scanner workflow generates `packages.lock.json` during the run so that transitive packages are scanned; do not commit that file. Keep the `dotnet-version` in every workflow in line with the target framework.

## Conventions

- Follow the existing code style and `.editorconfig`. Match the surrounding code before introducing new patterns.
- Async methods end with `Async`; interfaces start with `I`; prefer constructor or `[FromServices]` injection.
- Tests use xUnit + NSubstitute. Do not introduce other test or mocking frameworks (NUnit, MSTest, Moq, FakeItEasy). Add or update tests together with behaviour changes. Unit tests must not need external services (databases, brokers, the Internet).
- Values in `appsettings*.json` are local development samples. Never commit real secrets, tokens or connection strings.
- Commit messages follow Conventional Commits (`feat:`, `fix:`, `refactor:`, `docs:`, `chore:`, `ci:`).

## Project notes

- The Aspire app host uses `Microsoft.NET.Sdk` with the `Aspire.Hosting.AppHost` and `Aspire.Hosting.Dotnet` packages (Aspire 17). Add services with `AddDotnetProject("name", "../Project/Project.csproj")`; do not use the obsolete `Aspire.AppHost.Sdk` or `AddProject<Projects.X>()`. No `dotnet workload install aspire` is needed.
- MediatR stays on 12.5.0, the last Apache-2.0 release. Do not upgrade to 13+ (commercial licence).
- Unit tests must not need a running database or container; fake client interfaces with NSubstitute.
- Handlers and repository implementations are `internal`; test projects see them through `InternalsVisibleTo` (plus `DynamicProxyGenAssembly2` for NSubstitute).
- The code uses the NATS.Net v2 API (`NATS.Client.Core`, `INatsConnection`) that `Aspire.NATS.Net` provides. The legacy `NATS.Client` v1 package was unused and has been removed; do not add it back.
- Subscriber background services derive from `NatsSubscriberBackgroundService`, which subscribes and logs. Override `HandleAsync` when a subscriber does more, as `NatsReplyBackgroundService` does.
- Subscriber background services are tested by substituting `INatsConnection.SubscribeAsync` with an in-memory `IAsyncEnumerable<NatsMsg<ReadOnlyMemory<byte>>>`.
