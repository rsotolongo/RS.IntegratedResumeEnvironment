using Android.Views.InputMethods;
using RS.IntegratedResumeEnvironment.Tui.Hosting;

namespace RS.IntegratedResumeEnvironment.Android;

// What the on-screen keyboard writes goes straight to the terminal.
internal sealed class TypingConnection(global::Android.Views.View view, HostedTerminal terminal) : BaseInputConnection(view, fullEditor: false)
{
    public override bool CommitText(Java.Lang.ICharSequence? text, int newCursorPosition)
    {
        terminal.Type(text?.ToString() ?? string.Empty);
        return true;
    }

    public override bool DeleteSurroundingText(int beforeLength, int afterLength)
    {
        terminal.Press(TerminalKey.Backspace);
        return true;
    }
}
