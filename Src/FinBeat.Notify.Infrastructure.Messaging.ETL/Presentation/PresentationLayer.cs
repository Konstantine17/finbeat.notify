using System.Reflection;

namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Presentation;

public static class PresentationLayer
{
    public static Assembly Assembly => typeof(PresentationLayer).Assembly;
    public static string Name => "FinBeat.Notify.ETL";
}
