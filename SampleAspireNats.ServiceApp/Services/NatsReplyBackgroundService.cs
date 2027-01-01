using System.Text.Json;
using NATS.Client.Core;

namespace SampleAspireNats.ServiceApp.Services;

/// <summary>
/// Answers every request with the received data and a new token (request/reply).
/// </summary>
public class NatsReplyBackgroundService(
	ILogger<NatsReplyBackgroundService> logger,
	INatsConnection connection,
	string subject,
	string group) : NatsSubscriberBackgroundService(logger, connection, subject, group)
{
	protected override async ValueTask HandleAsync(NatsMsg<ReadOnlyMemory<byte>> msg, CancellationToken cancellationToken)
	{
		var data = new
		{
			LogAt = DateTimeOffset.UtcNow.ToString("O"),
			RequestSubject = msg.Subject,
			RequestMessage = System.Text.Encoding.UTF8.GetString(msg.Data.Span),
			ReceiveSubject = Subject,
			ReceiveGroup = Group,
			ReceiveToken = Guid.NewGuid()
		};
		Logger.LogInformation("{logInformation}", JsonSerializer.Serialize(data));
		await msg.ReplyAsync(JsonSerializer.SerializeToUtf8Bytes(data), cancellationToken: cancellationToken).ConfigureAwait(false);
	}
}
