using JasperFx;
using FinBeat.Notify.Application.DependencyInjection;
using FinBeat.Notify.Infrastructure.DependencyInjection;
using FinBeat.Notify.Persistence.DependencyInjection;
using FinBeat.Notify.Infrastructure.Messaging.ETL.Application.DependencyInjections;
using FinBeat.Notify.Infrastructure.Messaging.ETL.Persistence.DependencyInjection;
using FinBeat.Notify.Infrastructure.Messaging.ETL.Presentation;
using FinBeat.Notify.Infrastructure.Messaging.ETL.Presentation.BackgroundServices;
using FinBeat.Notify.Infrastructure.Messaging.ETL.Presentation.DependencyInjections;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<EtlConfiguration>(builder.Configuration.GetSection(EtlConfiguration.SectionName));

builder.Services.ConfigureEtlApplicationLayerServices(builder.Configuration);
builder.Services.ConfigureApplicationLayerServices(builder.Configuration);
builder.Services.ConfigureInfrastructureLayerServices(builder.Configuration, typeof(Program).Assembly);
builder.Services.ConfigurePersistenceLayerServices(builder.Configuration, builder.Environment);
builder.Services.ConfigureEtlPersistenceLayerSqlServerServices(builder.Configuration, builder.Environment);

builder.ConfigureLoggingAndTracing(PresentationLayer.Name);

// checking if email enabled in config
var etlConfig = builder.Configuration.GetSection(EtlConfiguration.SectionName).Get<EtlConfiguration>();
if (etlConfig?.EmailEnabled == true)
    builder.Services.AddHostedService<EmailExtractService>();
if (etlConfig?.SmsEnabled == true)
    builder.Services.AddHostedService<SmsExtractService>();
/*if (etlConfig?.PushEnabled == true)
    builder.Services.AddHostedService<PushExtractService>();*/

var host =  builder.Build();

await host.RunJasperFxCommands(args);
