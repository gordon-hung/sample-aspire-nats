using NATS.Client.Core;

namespace SampleAspireNats.ServiceApp.Services;

/// <summary>
/// Receives the messages of every subject that matches a wildcard.
/// </summary>
public class NatsBroadcastBackgroundService(
	ILogger<NatsBroadcastBackgroundService> logger,
	INatsConnection connection,
	string subject,
	string group) : NatsSubscriberBackgroundService(logger, connection, subject, group);
