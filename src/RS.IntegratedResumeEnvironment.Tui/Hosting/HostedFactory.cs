using System.Collections.Concurrent;
using Terminal.Gui.Drivers;
using Terminal.Gui.Time;

namespace RS.IntegratedResumeEnvironment.Tui.Hosting;

internal sealed class HostedFactory(HostedOutput output) : ComponentFactoryImpl<char>
{
    public override string GetDriverName()
    {
        return "hosted";
    }

    public override IInput<char> CreateInput()
    {
        return new IdleInput();
    }

    public override IOutput CreateOutput()
    {
        return output;
    }

    public override IInputProcessor CreateInputProcessor(ConcurrentQueue<char> inputBuffer, ITimeProvider? timeProvider = null)
    {
        return new AnsiInputProcessor(inputBuffer, timeProvider);
    }
}
