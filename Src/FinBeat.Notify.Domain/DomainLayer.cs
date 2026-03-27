using System.Reflection;

namespace FinBeat.Notify.Domain;

public static class DomainLayer
{
    public static Assembly Assembly => typeof(DomainLayer).Assembly;
    public static string Name => Assembly.GetName().FullName;
}
