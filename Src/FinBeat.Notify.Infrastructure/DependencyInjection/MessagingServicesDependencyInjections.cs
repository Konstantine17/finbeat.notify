using System.Reflection;
using JasperFx.CodeGeneration;
using JasperFx.Resources;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Utilities.Kafka.ConnectionStringParser;
using Utilities.Text.Json;
using Wolverine;
using Wolverine.EntityFrameworkCore;
using Wolverine.Kafka;
using Wolverine.Postgresql;
using Wolverine.RabbitMQ;

namespace FinBeat.Notify.Infrastructure.DependencyInjection;

using Events;
internal static class MessagingServicesDependencyInjections
{
    private const string KafkaConnectionString = "KafkaMessaging";
    private const string RabbitMqConnectionString = "RabbitMqMessaging";
    public static IServiceCollection AddMessaging(this IServiceCollection services, IConfiguration configuration, Assembly? assembly)
    {
        services.AddWolverine(opts =>
        {
            opts.ApplicationAssembly = assembly;

            if (!string.IsNullOrEmpty(configuration.GetConnectionString(KafkaConnectionString)))
            {
                opts.UseAndConfigureKafka(configuration.GetConnectionString(KafkaConnectionString)!)
                    .ConfigureConsumers(x => x.GroupId = assembly.GetName().Name);
                //opts.PublishAllMessages().ToKafkaTopics();
                opts.PublishMessage<EmailMessageEvent>().ToKafkaTopic(EventTopics.EmailMessageTopic);
                opts.PublishMessage<SmsMessageEvent>().ToKafkaTopic(EventTopics.SmsMessageTopic);
                opts.PublishMessage<PushMessageEvent>().ToKafkaTopic(EventTopics.PushMessageTopic);

                opts.ListenToKafkaTopic(EventTopics.StatusResultTopic);
            }
            else if (!string.IsNullOrEmpty(configuration.GetConnectionString(RabbitMqConnectionString)))
            {
                opts.UseRabbitMq(configuration.GetConnectionString(RabbitMqConnectionString)!).AutoProvision();
                opts.PublishMessage<EmailMessageEvent>().ToRabbitQueue(EventTopics.EmailMessageTopic);
                opts.PublishMessage<SmsMessageEvent>().ToRabbitQueue(EventTopics.SmsMessageTopic);
                opts.PublishMessage<PushMessageEvent>().ToRabbitQueue(EventTopics.PushMessageTopic);

                opts.ListenToRabbitQueue(EventTopics.StatusResultTopic);
            }
            else
            {
#if !WOLVERINE_CODEGEN
                throw new InvalidOperationException("No messaging connection string configured for Kafka or RabbitMQ.");
#endif
            }

            opts.PersistMessagesWithPostgresql(configuration.GetConnectionString("NotifyDb")!, "wolverine");
            opts.UseEntityFrameworkCoreTransactions();

            // Enrolling all local queues into the
            // durable inbox/outbox processing
            opts.Policies.UseDurableLocalQueues();

            // This will direct Wolverine to try to ensure that all
            // referenced Kafka topics exist at application start up
            // time
            opts.Services.AddResourceSetupOnStartup();

            opts.CodeGeneration.TypeLoadMode = TypeLoadMode.Static;
            
            opts.UseSystemTextJsonForSerialization(c =>
            {
                c.Converters.Add(new ActivityContextConverter());
            });
        });

        return services;
    }
}
