using Terminal.Gui.Configuration;
using Terminal.Gui.Drawing;

namespace RS.IntegratedResumeEnvironment.Application.Ui.Styling;

internal static class BorlandSchemes
{
    public const string Desktop = "BorlandDesktop";
    public const string Chrome = "BorlandChrome";
    public const string Console = "BorlandConsole";
    public const string LightDesktop = "BorlandLightDesktop";
    public const string LightChrome = "BorlandLightChrome";

    public static void Register()
    {
        SchemeManager.AddScheme(Desktop, Window(ColorName16.BrightYellow, ColorName16.Blue, ColorName16.White));
        SchemeManager.AddScheme(Chrome, Chrome16(ColorName16.Black, ColorName16.Gray));
        SchemeManager.AddScheme(Console, Window(ColorName16.Gray, ColorName16.Black, ColorName16.White));
        SchemeManager.AddScheme(LightDesktop, Window(ColorName16.Black, ColorName16.White, ColorName16.Blue));
        SchemeManager.AddScheme(LightChrome, Chrome16(ColorName16.Black, ColorName16.Gray));
    }

    private static Terminal.Gui.Drawing.Attribute A(ColorName16 foreground, ColorName16 background)
    {
        return new Terminal.Gui.Drawing.Attribute(in foreground, in background);
    }

    private static Scheme Window(ColorName16 text, ColorName16 background, ColorName16 accent)
    {
        return new Scheme
        {
            Normal = A(text, background),
            HotNormal = A(accent, background),
            Focus = A(ColorName16.Black, ColorName16.Cyan),
            HotFocus = A(ColorName16.Red, ColorName16.Cyan),
            Active = A(ColorName16.Black, ColorName16.Cyan),
            HotActive = A(ColorName16.Red, ColorName16.Cyan),
            Highlight = A(ColorName16.Black, ColorName16.Cyan),
            Editable = A(text, background),
            ReadOnly = A(text, background),
            Disabled = A(ColorName16.DarkGray, background),
            Code = A(text, background),
            CodeComment = A(ColorName16.Gray, background),
            CodeKeyword = A(accent, background),
            CodeString = A(ColorName16.BrightCyan, background),
            CodeNumber = A(ColorName16.BrightMagenta, background),
            CodeType = A(ColorName16.BrightGreen, background),
        };
    }

    private static Scheme Chrome16(ColorName16 text, ColorName16 background)
    {
        return new Scheme
        {
            Normal = A(text, background),
            HotNormal = A(ColorName16.Red, background),
            Focus = A(ColorName16.Black, ColorName16.Green),
            HotFocus = A(ColorName16.Red, ColorName16.Green),
            Active = A(ColorName16.Black, ColorName16.Green),
            HotActive = A(ColorName16.Red, ColorName16.Green),
            Highlight = A(ColorName16.Black, ColorName16.Green),
            Editable = A(text, ColorName16.Cyan),
            ReadOnly = A(text, background),
            Disabled = A(ColorName16.DarkGray, background),
        };
    }
}
