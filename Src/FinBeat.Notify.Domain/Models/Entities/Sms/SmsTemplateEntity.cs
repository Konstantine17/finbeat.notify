namespace FinBeat.Notify.Domain.Models.Entities.Sms;

using Base;

public class SmsTemplateEntity : TemplateEntityBase
{
    public string? From { get; set; }
}

public class SmsTemplateHistoryEntity : TemplateHistoryEntityBase
{
    public string? From { get; set; }
}
