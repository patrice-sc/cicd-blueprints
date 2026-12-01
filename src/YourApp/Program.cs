using System.Reflection;

var informationalVersion = Assembly.GetEntryAssembly()?
    .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
    .InformationalVersion ?? "unknown";

Console.WriteLine($"Informational version: {informationalVersion}");
