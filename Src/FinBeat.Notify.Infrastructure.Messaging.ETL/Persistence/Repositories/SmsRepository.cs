namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Persistence.Repositories;

using Contexts;
using Domain.Database;
using Domain.Models.Entities.Sms;

internal sealed class SmsRepository(EtlContext ctx) :
    MessageRepositoryBase<SmsEntity, SmsTemplateParametersEntity, SmsStatusEntity>(ctx),
    ISmsRepository;
