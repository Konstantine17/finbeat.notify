// ReSharper disable once CheckNamespace

using Dutchskull.Aspire.PolyRepo;

namespace Aspire.Hosting;

public static class DistributedApplicationExtensions
{
    public static void AddProjects<TMessageBus>(
        this IDistributedApplicationBuilder builder,
        IResourceBuilder<TMessageBus> messageBus
    ) where TMessageBus : Resource, IResourceWithConnectionString
    {
        var postgres = builder
                .AddPostgres("pgsql")
                .WithPgAdmin(x => x.WithLifetime(ContainerLifetime.Persistent))
                .WithDataVolume()
                .WithLifetime(ContainerLifetime.Persistent)
            ;

        var db = postgres.AddDatabase("NotifyDb");

        /*var keycloak = builder
                .AddKeycloakContainer("keycloak")
                .WithDataVolume()
                //.WithImport("./KeycloakConfiguration/Test-realm.json")
                //.WithImport("./KeycloakConfiguration/Test-users-0.json")
                .WithImport("./KeycloakConfiguration/")
                .WithLifetime(ContainerLifetime.Persistent)*/
            //;

        //var realm = keycloak.AddRealm("Test");

        var migrationService = builder
                .AddProject<Projects.FinBeat_Notify_Persistence_MigrationService>("migration-service")
                .WithReference(db).WaitFor(db)
            ;

        //var keycloakAudience = builder.AddParameter("KeycloakAudience", false);
        //var keycloakVerifyTokenAudience = builder.AddParameter("KeycloakVerifyTokenAudience", false);

        // Wolverine code generation for the API service
        var wolverineApiCodegen = builder
                .AddProject<Projects.FinBeat_Notify_Presentation_Api>("api-service-codegen", launchProfileName: null)
                .WithArgs("codegen", "write")
                .WaitForCompletion(migrationService, exitCode: 0) // waiting for migration service to complete
                //.WithReference(keycloak).WithReference(realm).WaitFor(keycloak)
                //.WithEnvironment("Keycloak__Audience", keycloakAudience)
                //.WithEnvironment("Keycloak__VerifyTokenAudience", keycloakVerifyTokenAudience)
                .WithReference(messageBus).WaitFor(messageBus)
                .WithReference(db).WaitFor(db)
            ;

        var apiService = builder
                .AddProject<Projects.FinBeat_Notify_Presentation_Api>("api-service")
                .WithExternalHttpEndpoints()
                .WithHttpHealthCheck("/health")
                .WaitForCompletion(wolverineApiCodegen, exitCode: 0) // waiting for code generation to complete
                //.WithReference(keycloak).WithReference(realm).WaitFor(keycloak)
                //.WithEnvironment("Keycloak__Audience", keycloakAudience)
                //.WithEnvironment("Keycloak__VerifyTokenAudience", keycloakVerifyTokenAudience)
                .WithReference(messageBus).WaitFor(messageBus)
                .WithReference(db).WaitFor(db)
            ;
        
        var wolverineEtlService = builder
                .AddProject<Projects.FinBeat_Notify_Infrastructure_Messaging_ETL>("etl-service-codegen", launchProfileName: null)
                .WithArgs("codegen", "write")
                .WaitForCompletion(migrationService, exitCode: 0) // waiting for migration service to 
                .WithReference(messageBus).WaitFor(messageBus)
                .WithReference(db).WaitFor(db)
            ;
        
        var etlService = builder
                .AddProject<Projects.FinBeat_Notify_Infrastructure_Messaging_ETL>("etl-service")
                .WithReference(messageBus).WaitFor(messageBus)
                .WithReference(db).WaitFor(db)
                .WaitForCompletion(wolverineEtlService, exitCode: 0) // waiting for code generation to complete
                .WithEnvironment("EtlConfiguration__EmailEnabled", "true")
                .WithEnvironment("EtlConfiguration__EmailChannelId", "3")
                .WithEnvironment("EtlConfiguration__EmailIntervalInSeconds", "10")
                .WithEnvironment("EtlConfiguration__EmailBatchSize", "100")
                .WithEnvironment("EtlConfiguration__SmsEnabled", "false")
                .WithEnvironment("EtlConfiguration__SmsChannelId", "4")
                .WithEnvironment("EtlConfiguration__SmsIntervalInSeconds", "10")
                .WithEnvironment("EtlConfiguration__SmsBatchSize", "100")
                .WithEnvironment("EtlConfiguration__PushEnabled", "false")
                .WithEnvironment("ConnectionStrings__EtlSqlServer", builder.Configuration["ConnectionStrings:EtlSqlServer"])
            ;

        AddConsumerProjects(builder, messageBus, db, apiService);
        //AddDashboardProject(builder, apiService, keycloak, realm);
    }

    private static void AddConsumerProjects<TMessageBus>(IDistributedApplicationBuilder builder,
        IResourceBuilder<TMessageBus> messageBus,
        IResourceBuilder<PostgresDatabaseResource> db,
        IResourceBuilder<ProjectResource> apiService
    ) where TMessageBus : Resource, IResourceWithConnectionString
    {
        var repository = builder.AddRepository(
            "consumers-repo",
            "https://gl-1.2pp.dev/external-services/notify/finbeat.notify.consumers",
            c => c.WithDefaultBranch("master")
                .WithTargetPath("../../External/Consumers")
                .WithGitConfig(git => git.WithAuthentication(
                        username: builder.Configuration["Git:Username"]!,
                        password: builder.Configuration["Git:Token"]!
                    )
                )
        );
        var wolverineEmailCodegen = builder
                .AddProjectFromRepository(
                    "email-consumer-codegen",
                    repository,
                    "src/FinBeat.Notify.Consumer.Email/FinBeat.Notify.Consumer.Email.csproj"
                )
                .WithArgs("codegen", "write")
                .WithReference(messageBus).WaitFor(messageBus)
                .WithReference(db).WaitFor(db)
            ;
        var emailConsumer = builder
                .AddProjectFromRepository(
                    "email-consumer",
                    repository,
                    "src/FinBeat.Notify.Consumer.Email/FinBeat.Notify.Consumer.Email.csproj"
                )
                .WaitForCompletion(wolverineEmailCodegen) // waiting for code generation to complete
                .WithReference(messageBus).WaitFor(messageBus)
                .WithReference(db).WaitFor(db)
                .WaitFor(apiService)
            ;

        var wolverineSmsCodegen = builder
            .AddProjectFromRepository(
                "sms-consumer-codegen",
                repository,
                "src/FinBeat.Notify.Consumer.Sms/FinBeat.Notify.Consumer.Sms.csproj"
            )
            .WithArgs("codegen", "write")
            .WithReference(messageBus).WaitFor(messageBus)
            .WithReference(db).WaitFor(db);
        var smsConsumer = builder
            .AddProjectFromRepository(
                "sms-consumer",
                repository,
                "src/FinBeat.Notify.Consumer.Sms/FinBeat.Notify.Consumer.Sms.csproj"
            )
            .WaitForCompletion(wolverineSmsCodegen) // waiting for code generation to complete
            .WithReference(messageBus).WaitFor(messageBus)
            .WithReference(db).WaitFor(db)
            .WaitFor(apiService);
    }
}
