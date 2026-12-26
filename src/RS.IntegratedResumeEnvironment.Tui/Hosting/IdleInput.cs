using Terminal.Gui.Drivers;

namespace RS.IntegratedResumeEnvironment.Tui.Hosting;

// Keys and touches are raised on the application directly, so there is nothing to read.
internal sealed class IdleInput : InputImpl<char>
{
    public override bool Peek()
    {
        return false;
    }

    public override IEnumerable<char> Read()
    {
        return [];
    }
}
