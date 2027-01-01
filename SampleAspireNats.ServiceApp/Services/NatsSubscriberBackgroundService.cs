using System.Text.Json;
using NATS.Client.Core;

namespace SampleAspireNats.ServiceApp.Services;

/// <summary>
/// Subscribes to a subject, optionally in a queue group, and logs every message it receives.
/// </summary>
public abstract class NatsSubscriberBackgroundService(
	ILogger logger,
	INatsConnection connection,
	string subject,
	string group) : BackgroundService
{
	protected ILogger Logger { get; } = logger;

	protected string Subject { get; } = subject;

	protected string Group { get; } = group;

	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		await foreach (var msg in connection.SubscribeAsync<ReadOnlyMemory<byte>>(subject: Subject, string.IsNullOrEmpty(Group) ? null : Group, cancellationToken: stoppingToken).ConfigureAwait(false))
		{
			await HandleAsync(msg, stoppingToken).ConfigureAwait(false);
		}
	}

	protected virtual ValueTask HandleAsync(NatsMsg<ReadOnlyMemory<byte>> msg, CancellationToken cancellationToken)
	{
		var data = new
		{
			LogAt = DateTimeOffset.UtcNow.ToString("O"),
			RequestSubject = msg.Subject,
			RequestMessage = System.Text.Encoding.UTF8.GetString(msg.Data.Span),
			ReceiveSubject = Subject,
			ReceiveGroup = Group
		};
		Logger.LogInformation("{logInformation}", JsonSerializer.Serialize(data));

		return ValueTask.CompletedTask;
	}
}
