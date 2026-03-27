using System.Reflection;

namespace FinBeat.Notify.Infrastructure;

public static class InfrastructureLayer
{
    public static Assembly Assembly => typeof(InfrastructureLayer).Assembly;
    public static string Name => Assembly.GetName().FullName;
}
