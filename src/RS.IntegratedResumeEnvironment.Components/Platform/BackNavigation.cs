namespace RS.IntegratedResumeEnvironment.Components.Platform;

/// <summary>
/// The stack of things the back button closes.
/// </summary>
public sealed class BackNavigation
{
    private readonly List<Action> _open = [];

    /// <summary>
    /// Registers something that back closes.
    /// </summary>
    /// <param name="close">Closes it.</param>
    public void Push(Action close)
    {
        _open.Add(close);
    }

    /// <summary>
    /// Forgets something that was closed some other way.
    /// </summary>
    /// <param name="close">The action given to <see cref="Push"/>.</param>
    public void Remove(Action close)
    {
        _ = _open.Remove(close);
    }

    /// <summary>
    /// Closes the newest open thing.
    /// </summary>
    /// <returns>False when nothing was open.</returns>
    public bool TryGoBack()
    {
        bool any = _open.Count > 0;
        if (any)
        {
            Action close = _open[^1];
            _open.RemoveAt(_open.Count - 1);
            close();
        }

        return any;
    }
}
