using Terminal.Gui.Drawing;

namespace RS.IntegratedResumeEnvironment.Tui.Styling;

internal static class Contrast
{
    private const double _minimum = 4.5;

    // The colour as it is, or black or white when it cannot be read on the background.
    public static Color Readable(Color foreground, Color background)
    {
        if (Ratio(foreground, background) >= _minimum)
        {
            return foreground;
        }

        return Ratio(Vga.Black, background) >= Ratio(Vga.White, background) ? Vga.Black : Vga.White;
    }

    private static double Ratio(Color first, Color second)
    {
        double a = Luminance(first);
        double b = Luminance(second);
        return (Math.Max(a, b) + 0.05) / (Math.Min(a, b) + 0.05);
    }

    private static double Luminance(Color colour)
    {
        return (0.2126 * Channel(colour.R)) + (0.7152 * Channel(colour.G)) + (0.0722 * Channel(colour.B));
    }

    private static double Channel(int value)
    {
        double part = value / 255.0;
        return part <= 0.04045 ? part / 12.92 : Math.Pow((part + 0.055) / 1.055, 2.4);
    }
}
