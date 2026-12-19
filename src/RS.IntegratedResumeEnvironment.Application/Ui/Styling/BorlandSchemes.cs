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
    public const string Frame = "BorlandFrame";
    public const string LightFrame = "BorlandLightFrame";
    public const string Input = "BorlandInput";
    public const string List = "BorlandList";
    public const string Button = "BorlandButton";
    public const string DialogFrame = "BorlandDialogFrame";

    public static void Register()
    {
        SchemeManager.AddScheme(Desktop, Window(Vga.BrightYellow, Vga.Blue, Vga.White));
        SchemeManager.AddScheme(Chrome, Chrome16(Vga.Black, Vga.Gray));
        SchemeManager.AddScheme(Console, Window(Vga.Gray, Vga.Blue, Vga.White));
        SchemeManager.AddScheme(LightDesktop, Window(Vga.Black, Vga.White, Vga.Blue));
        SchemeManager.AddScheme(LightChrome, Chrome16(Vga.Black, Vga.Gray));
        SchemeManager.AddScheme(Frame, Window(Vga.White, Vga.Blue, Vga.BrightYellow));
        SchemeManager.AddScheme(LightFrame, Window(Vga.Blue, Vga.White, Vga.Blue));
        SchemeManager.AddScheme(Input, Window(Vga.White, Vga.Blue, Vga.BrightYellow));
        SchemeManager.AddScheme(List, ListScheme());
        SchemeManager.AddScheme(Button, ButtonScheme());
        SchemeManager.AddScheme(DialogFrame, Window(Vga.White, Vga.Gray, Vga.White));
    }

    private static Terminal.Gui.Drawing.Attribute A(Color foreground, Color background)
    {
        return new Terminal.Gui.Drawing.Attribute(in foreground, in background);
    }

    private static Scheme Window(Color text, Color background, Color accent)
    {
        return new Scheme
        {
            Normal = A(text, background),
            HotNormal = A(accent, background),
            Focus = A(Vga.Black, Vga.Cyan),
            HotFocus = A(Vga.Red, Vga.Cyan),
            Active = A(Vga.Black, Vga.Cyan),
            HotActive = A(Vga.Red, Vga.Cyan),
            Highlight = A(Vga.Black, Vga.Cyan),
            Editable = A(text, background),
            ReadOnly = A(text, background),
            Disabled = A(Vga.DarkGray, background),
            Code = A(text, background),
            CodeComment = A(Vga.Gray, background),
            CodeKeyword = A(accent, background),
            CodeString = A(text, background),
            CodeNumber = A(text, background),
            CodeType = A(text, background),
        };
    }

    private static Scheme ButtonScheme()
    {
        return new Scheme
        {
            Normal = A(Vga.Black, Vga.Green),
            HotNormal = A(Vga.BrightYellow, Vga.Green),
            Focus = A(Vga.White, Vga.Green),
            HotFocus = A(Vga.BrightYellow, Vga.Green),
            Active = A(Vga.White, Vga.Green),
            HotActive = A(Vga.BrightYellow, Vga.Green),
            Highlight = A(Vga.White, Vga.Green),
            Editable = A(Vga.Black, Vga.Green),
            ReadOnly = A(Vga.Black, Vga.Green),
            Disabled = A(Vga.DarkGray, Vga.Green),
        };
    }

    private static Scheme ListScheme()
    {
        return new Scheme
        {
            Normal = A(Vga.Black, Vga.Cyan),
            HotNormal = A(Vga.Red, Vga.Cyan),
            Focus = A(Vga.Black, Vga.Green),
            HotFocus = A(Vga.Red, Vga.Green),
            Active = A(Vga.Black, Vga.Green),
            HotActive = A(Vga.Red, Vga.Green),
            Highlight = A(Vga.Black, Vga.Green),
            Editable = A(Vga.Black, Vga.Cyan),
            ReadOnly = A(Vga.Black, Vga.Cyan),
            Disabled = A(Vga.DarkGray, Vga.Cyan),
        };
    }

    private static Scheme Chrome16(Color text, Color background)
    {
        return new Scheme
        {
            Normal = A(text, background),
            HotNormal = A(Vga.Red, background),
            Focus = A(Vga.Black, Vga.Green),
            HotFocus = A(Vga.Red, Vga.Green),
            Active = A(Vga.Black, Vga.Green),
            HotActive = A(Vga.Red, Vga.Green),
            Highlight = A(Vga.Black, Vga.Green),
            Editable = A(text, Vga.Cyan),
            ReadOnly = A(text, background),
            Disabled = A(Vga.DarkGray, background),
        };
    }
}
