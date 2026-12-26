using System.Runtime.InteropServices;

namespace RS.IntegratedResumeEnvironment.Tui.Hosting;

/// <summary>
/// One character of the screen.
/// </summary>
/// <param name="Text">The character drawn in the cell.</param>
/// <param name="Foreground">The text colour as 0xRRGGBB.</param>
/// <param name="Background">The background colour as 0xRRGGBB.</param>
[StructLayout(LayoutKind.Auto)]
public readonly record struct ScreenCell(string Text, int Foreground, int Background);
