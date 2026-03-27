var builder = DistributedApplication.CreateBuilder(args);

var messageBus = builder
        .AddRabbitMQ("RabbitMqMessaging")
        .WithManagementPlugin()
        .WithDataVolume(isReadOnly: false)
        .WithLifetime(ContainerLifetime.Persistent)
    ;

builder.AddProjects(messageBus);

builder.Build().Run();
