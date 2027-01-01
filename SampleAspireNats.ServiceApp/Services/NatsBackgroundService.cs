using NATS.Client.Core;

namespace SampleAspireNats.ServiceApp.Services;

/// <summary>
/// Receives every message of one subject (publish/subscribe).
/// </summary>
public class NatsBackgroundService(
	ILogger<NatsBackgroundService> logger,
	INatsConnection connection,
	string subject,
	string group) : NatsSubscriberBackgroundService(logger, connection, subject, group);
