using System.Reflection;

namespace FinBeat.Notify.Presentation.Api;

public static class PresentationLayer
{
    public static Assembly Assembly => typeof(PresentationLayer).Assembly;
    public static string Name => "FinBeat.Notify.Presentation.Api";
}
