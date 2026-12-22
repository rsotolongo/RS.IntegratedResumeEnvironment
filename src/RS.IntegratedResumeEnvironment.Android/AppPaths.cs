namespace RS.IntegratedResumeEnvironment.Android;

internal static class AppPaths
{
    public static string Data => Path.Combine(FileSystem.AppDataDirectory, "data");

    public static string Logs => Path.Combine(FileSystem.AppDataDirectory, "logs", "integrated-resume-environment-.log");

    public static string Exports => Path.Combine(FileSystem.CacheDirectory, "exports");
}
