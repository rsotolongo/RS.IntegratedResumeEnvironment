namespace RS.IntegratedResumeEnvironment.Tui.Hosting;

/// <summary>
/// The steps of selecting text by dragging.
/// </summary>
public enum SelectPhase
{
    /// <summary>
    /// The selection starts here.
    /// </summary>
    Start = 0,

    /// <summary>
    /// The selection reaches here.
    /// </summary>
    Move = 1,

    /// <summary>
    /// The finger was lifted: the selection is copied.
    /// </summary>
    End = 2,
}
