namespace RS.IntegratedResumeEnvironment.Components.Platform;

/// <summary>
/// Hands a saved file to the device.
/// </summary>
public interface IFileSharer
{
    /// <summary>
    /// Offers the file to other apps.
    /// </summary>
    /// <param name="path">The full path of the file.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>The task.</returns>
    Task ShareAsync(string path, CancellationToken ct);
}
