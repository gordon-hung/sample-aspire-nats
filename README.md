# sample-aspire-nats

[![Build & Test](https://github.com/gordon-hung/sample-aspire-nats/actions/workflows/build.yml/badge.svg)](https://github.com/gordon-hung/sample-aspire-nats/actions/workflows/build.yml) [![Ask DeepWiki](https://img.shields.io/badge/Ask-DeepWiki-blue)](https://deepwiki.com/gordon-hung/sample-aspire-nats) [![codecov](https://codecov.io/gh/gordon-hung/sample-aspire-nats/graph/badge.svg)](https://codecov.io/gh/gordon-hung/sample-aspire-nats) [![Quality gate status](https://sonarcloud.io/api/project_badges/measure?project=gordon-hung_sample-aspire-nats&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=gordon-hung_sample-aspire-nats) [![OSV-Scanner](https://github.com/gordon-hung/sample-aspire-nats/actions/workflows/osv-scanner.yml/badge.svg)](https://github.com/gordon-hung/sample-aspire-nats/actions/workflows/osv-scanner.yml)

**English** | [繁體中文](README.zh-TW.md)

A .NET Aspire sample that shows the main **NATS** messaging patterns with the Aspire NATS client integration (`Aspire.NATS.Net`, built on NATS.Net v2). The integration registers an `INatsConnection` and wires up health checks, logging and telemetry. The Aspire app host starts a NATS server container and two services: a client that publishes and a service that subscribes.

## Tech stack

- .NET 11 / ASP.NET Core Web API
- Aspire 17 (`Aspire.Hosting.Nats`, `Aspire.NATS.Net`)
- NATS.Net 2 (`NATS.Client.Core`)
- xUnit and NSubstitute

## Messaging patterns

| Client endpoint | Subject | Subscribers in `ServiceApp` | Pattern |
|---|---|---|---|
| `POST /publish` | `aspire.nats.sample.publish` | `NatsBackgroundService`, `NatsBroadcastBackgroundService` | Publish/subscribe (fan-out) |
| `POST /group` | `aspire.nats.sample.group` | `NatsGroupABackgroundService` (queue group `…group.a`), `NatsGroupBBackgroundService` (queue group `…group.b`) | Queue groups (load balancing within each group) |
| `POST /request` | `aspire.nats.sample.reply` | `NatsReplyBackgroundService` | Request/reply |
| — | `aspire.nats.sample.*` | `NatsBroadcastBackgroundService` | Wildcard subscription |

Every subscriber logs the received message as JSON; the reply service also sends it back with a new `ReceiveToken`.

## Project structure

| Project | Responsibility |
|---|---|
| `SampleAspireNats.AppHost` | Aspire app host. Adds the `Nats` server and both services with `AddDotnetProject`. |
| `SampleAspireNats.ServiceDefaults` | Shared Aspire defaults: OpenTelemetry, health checks, service discovery and resilience. Also holds the shared `InfoControllerBase`. |
| `SampleAspireNats.ClientApp` | Web API that publishes and sends requests through `INatsConnection`. |
| `SampleAspireNats.ServiceApp` | Hosts the subscriber background services. They share the subscription loop in `NatsSubscriberBackgroundService`. |
| `SampleAspireNats.ClientApp.UnitTest` / `ServiceApp.UnitTest` | Unit tests with a substituted `INatsConnection`. No NATS server is needed. |

## Getting started

Prerequisites: [.NET 11 SDK](https://dotnet.microsoft.com/download) and a container runtime such as Docker Desktop.

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project SampleAspireNats.AppHost
```

Then call the client with `SampleAspireNats.ClientApp/SampleAspireNats.ClientApp.http` or `/swagger`, and watch the `ServiceApp` logs in the Aspire dashboard.

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
