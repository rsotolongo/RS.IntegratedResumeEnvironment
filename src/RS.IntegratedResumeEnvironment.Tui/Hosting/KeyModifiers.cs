namespace RS.IntegratedResumeEnvironment.Tui.Hosting;

/// <summary>
/// The modifier keys held with a key.
/// </summary>
[Flags]
public enum KeyModifiers
{
    /// <summary>
    /// No modifier.
    /// </summary>
    None = 0,

    /// <summary>
    /// Shift.
    /// </summary>
    Shift = 1,

    /// <summary>
    /// Control.
    /// </summary>
    Control = 2,

    /// <summary>
    /// Alt.
    /// </summary>
    Alt = 4,
}
