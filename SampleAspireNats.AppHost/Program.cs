var builder = DistributedApplication.CreateBuilder(args);

var nats = builder.AddNats("Nats");
builder.AddDotnetProject("sample-aspire-nats-serviceapp", "../SampleAspireNats.ServiceApp/SampleAspireNats.ServiceApp.csproj")
	.WithReference(nats)
	.WaitFor(nats);

builder.AddDotnetProject("sample-aspire-nats-clientapp", "../SampleAspireNats.ClientApp/SampleAspireNats.ClientApp.csproj")
	.WithReference(nats)
	.WaitFor(nats);

await builder.Build().RunAsync().ConfigureAwait(false);
