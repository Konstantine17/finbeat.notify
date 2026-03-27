using JasperFx;
using FinBeat.Notify.Application.DependencyInjection;
using FinBeat.Notify.Infrastructure.DependencyInjection;
using FinBeat.Notify.Persistence.DependencyInjection;
using FinBeat.Notify.Presentation.Api;
using FinBeat.Notify.Presentation.Api.DependencyInjections;
using FinBeat.Notify.Presentation.Api.Endpoints;
using FinBeat.Notify.Presentation.Api.Controllers;

var builder = WebApplication.CreateBuilder(args);

builder.ConfigureLoggingAndTracing(PresentationLayer.Name);

builder.Services.ConfigureApplicationLayerServices(builder.Configuration);
builder.Services.ConfigureInfrastructureLayerServices(builder.Configuration, PresentationLayer.Assembly);
builder.Services.ConfigurePersistenceLayerServices(builder.Configuration, builder.Environment);
builder.Services.AddScoped<ITeamsEmailEventPublisher, TeamsEmailEventPublisher>();


builder.Services.AddPresentationLayerDependencyInjections(builder.Configuration);

var app = builder.Build();

app.ConfigureApplication(builder.Environment, builder.Configuration);

app.MapEndpoints(builder.Configuration, builder.Environment);
await app.RunJasperFxCommands(args);
