var builder = DistributedApplication.CreateBuilder(args);

#pragma warning disable ASPIREPROXYENDPOINTS001
var messageBus = builder.AddKafka("KafkaMessaging", 9092)
        .WithKafkaUI(ui => ui.WithHostPort(9100))
        .WithDataVolume(isReadOnly: false)
        .WithEndpointProxySupport(false)
        .WithLifetime(ContainerLifetime.Persistent)
    ;
#pragma warning restore ASPIREPROXYENDPOINTS001

builder.AddProjects(messageBus);

builder.Build().Run();
