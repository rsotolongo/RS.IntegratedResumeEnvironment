using Android.Views;
using RS.IntegratedResumeEnvironment.Tui.Hosting;

namespace RS.IntegratedResumeEnvironment.Android;

internal static class HardwareKeys
{
    private const string _letters = "abcdefghijklmnopqrstuvwxyz";

    private static readonly Dictionary<Keycode, TerminalKey> Named = new()
    {
        [Keycode.Enter] = TerminalKey.Enter,
        [Keycode.NumpadEnter] = TerminalKey.Enter,
        [Keycode.Tab] = TerminalKey.Tab,
        [Keycode.Del] = TerminalKey.Backspace,
        [Keycode.ForwardDel] = TerminalKey.Delete,
        [Keycode.Escape] = TerminalKey.Escape,
        [Keycode.DpadUp] = TerminalKey.Up,
        [Keycode.DpadDown] = TerminalKey.Down,
        [Keycode.DpadLeft] = TerminalKey.Left,
        [Keycode.DpadRight] = TerminalKey.Right,
        [Keycode.MoveHome] = TerminalKey.Home,
        [Keycode.MoveEnd] = TerminalKey.End,
        [Keycode.PageUp] = TerminalKey.PageUp,
        [Keycode.PageDown] = TerminalKey.PageDown,
        [Keycode.F1] = TerminalKey.F1,
        [Keycode.F3] = TerminalKey.F3,
        [Keycode.F4] = TerminalKey.F4,
        [Keycode.F6] = TerminalKey.F6,
        [Keycode.F9] = TerminalKey.F9,
        [Keycode.F10] = TerminalKey.F10,
    };

    public static bool Send(HostedTerminal terminal, Keycode code, KeyEvent pressed)
    {
        KeyModifiers modifiers = Held(pressed);
        if (Named.TryGetValue(code, out TerminalKey key))
        {
            terminal.Press(key, modifiers);
            return true;
        }

        if (Character(code, pressed) is not { } character)
        {
            return false;
        }

        // A typed character already carries its own shift.
        terminal.Type(character, modifiers & ~KeyModifiers.Shift);
        return true;
    }

    private static KeyModifiers Held(KeyEvent pressed)
    {
        KeyModifiers modifiers = pressed.IsShiftPressed ? KeyModifiers.Shift : KeyModifiers.None;
        modifiers |= pressed.IsCtrlPressed ? KeyModifiers.Control : KeyModifiers.None;
        return modifiers | (pressed.IsAltPressed ? KeyModifiers.Alt : KeyModifiers.None);
    }

    // With Ctrl or Alt held there is no character, so the letter comes from the key code.
    private static string? Character(Keycode code, KeyEvent pressed)
    {
        if ((pressed.IsCtrlPressed || pressed.IsAltPressed) && code >= Keycode.A && code <= Keycode.Z)
        {
            int letter = code - Keycode.A;
            return _letters[letter..(letter + 1)];
        }

        return pressed.UnicodeChar > 0 ? char.ConvertFromUtf32(pressed.UnicodeChar) : null;
    }
}
