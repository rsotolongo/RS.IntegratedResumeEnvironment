using Terminal.Gui.Drawing;

namespace RS.IntegratedResumeEnvironment.Tui.Styling;

internal static class Vga
{
    public static readonly Color Black = new(0x000000);
    public static readonly Color Blue = new(0x0000AA);
    public static readonly Color Green = new(0x00AA00);
    public static readonly Color Cyan = new(0x00AAAA);
    public static readonly Color Red = new(0xAA0000);
    public static readonly Color Magenta = new(0xAA00AA);
    public static readonly Color Brown = new(0xAA5500);
    public static readonly Color Gray = new(0xAAAAAA);
    public static readonly Color DarkGray = new(0x555555);
    public static readonly Color BrightBlue = new(0x5555FF);
    public static readonly Color BrightGreen = new(0x55FF55);
    public static readonly Color BrightCyan = new(0x55FFFF);
    public static readonly Color BrightRed = new(0xFF5555);
    public static readonly Color BrightMagenta = new(0xFF55FF);
    public static readonly Color BrightYellow = new(0xFFFF55);
    public static readonly Color White = new(0xFFFFFF);

    // Outside the VGA set: the VGA colour they stand for is below 4.5:1 on the background they are used on.
    public static readonly Color DimGray = new(0x999999);
    public static readonly Color LightRed = new(0xFF7777);
    public static readonly Color LightBlue = new(0x9999FF);
    public static readonly Color DarkRed = new(0x550000);
    public static readonly Color DarkGreen = new(0x006600);
    public static readonly Color DarkCyan = new(0x006666);
    public static readonly Color DarkMagenta = new(0x880088);
    public static readonly Color DarkYellow = new(0x7A5200);
}
