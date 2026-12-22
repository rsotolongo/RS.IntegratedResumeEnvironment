namespace RS.IntegratedResumeEnvironment.Components.Platform;

/// <summary>
/// Copies the data shipped with the app to storage the data sources can read.
/// </summary>
public static class BundledData
{
    private const string _marker = ".version";

    private static readonly string[] Files =
    [
        "contentResponse.json",
        "profileResponse.en.json",
        "profileResponse.es.json",
        "repositoriesResponse.json",
        "terminalCommands.json",
    ];

    /// <summary>
    /// Copies the files unless this version already did.
    /// </summary>
    /// <param name="openAsset">Opens a shipped file by its name.</param>
    /// <param name="directory">The target directory.</param>
    /// <param name="version">The version of the app.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>The task.</returns>
    public static Task InstallAsync(Func<string, Task<Stream>> openAsset, string directory, string version, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(openAsset);
        return CopyUnlessCurrentAsync(openAsset, directory, version, ct);
    }

    private static async Task CopyUnlessCurrentAsync(Func<string, Task<Stream>> openAsset, string directory, string version, CancellationToken ct)
    {
        string marker = Path.Combine(directory, _marker);
        if (File.Exists(marker) && string.Equals(await File.ReadAllTextAsync(marker, ct).ConfigureAwait(false), version, StringComparison.Ordinal))
        {
            return;
        }

        Directory.CreateDirectory(directory);
        foreach (string file in Files)
        {
            await CopyAsync(openAsset, file, directory, ct).ConfigureAwait(false);
        }

        // Written last, so that an interrupted copy is repeated.
        await File.WriteAllTextAsync(marker, version, ct).ConfigureAwait(false);
    }

    private static async Task CopyAsync(Func<string, Task<Stream>> openAsset, string file, string directory, CancellationToken ct)
    {
        Stream source = await openAsset("data/" + file).ConfigureAwait(false);
        await using (source.ConfigureAwait(false))
        {
            FileStream target = File.Create(Path.Combine(directory, file));
            await using (target.ConfigureAwait(false))
            {
                await source.CopyToAsync(target, ct).ConfigureAwait(false);
            }
        }
    }
}
