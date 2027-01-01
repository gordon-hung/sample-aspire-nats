using NATS.Client.Core;

namespace SampleAspireNats.ServiceApp.Services;

/// <summary>
/// Shares the messages of a subject with the other members of queue group B.
/// </summary>
public class NatsGroupBBackgroundService(
	ILogger<NatsGroupBBackgroundService> logger,
	INatsConnection connection,
	string subject,
	string group) : NatsSubscriberBackgroundService(logger, connection, subject, group);
