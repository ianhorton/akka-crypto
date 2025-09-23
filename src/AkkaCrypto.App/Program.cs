using Akka.Hosting;
using AkkaCrypto.App;
using Microsoft.Extensions.Hosting;

var hostBuilder = new HostBuilder();

hostBuilder.ConfigureServices((context, services) =>
{
    services.AddAkka("CryptoSystem", (builder, servicePovider) =>
    {
        builder.ConfigureLoggers(logConfig => { logConfig.AddLoggerFactory(); });

        builder.WithActors((system, registry, resolver) =>
        {
			var startup = system.ActorOf(Props.Create<ApplicationStartupActor>(), "startup");
			startup.Tell(new ApplicationStartupActor.StartApplication());
		});

    });
});

var host = hostBuilder.Build();

await host.RunAsync();

