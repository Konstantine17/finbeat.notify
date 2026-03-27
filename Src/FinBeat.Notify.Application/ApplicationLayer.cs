using System.Reflection;

namespace FinBeat.Notify.Application;

public static class ApplicationLayer
{
    public static Assembly Assembly => typeof(ApplicationLayer).Assembly;
    public static string Name => Assembly.GetName().FullName;
}
