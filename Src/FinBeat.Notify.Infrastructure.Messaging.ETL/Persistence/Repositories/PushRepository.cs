namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Persistence.Repositories;

using Contexts;
using Domain.Database;
using Domain.Models.Entities.Push;

internal sealed class PushRepository(EtlContext ctx) :
    MessageRepositoryBase<PushEntity, PushTemplateParametersEntity, PushStatusEntity>(ctx),
    IPushRepository;
