namespace RS.IntegratedResumeEnvironment.Components.Platform;

/// <summary>
/// Opens web addresses outside the app.
/// </summary>
public interface ILinkOpener
{
    /// <summary>
    /// Opens the address.
    /// </summary>
    /// <param name="url">The address.</param>
    /// <returns>The task.</returns>
    Task OpenAsync(Uri url);
}
