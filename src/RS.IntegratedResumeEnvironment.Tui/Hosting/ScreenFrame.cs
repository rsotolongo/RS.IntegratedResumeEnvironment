namespace RS.IntegratedResumeEnvironment.Tui.Hosting;

/// <summary>
/// A finished picture of the screen.
/// </summary>
/// <param name="Columns">The width in cells.</param>
/// <param name="Rows">The height in cells.</param>
/// <param name="Cells">The cells, row after row.</param>
/// <param name="FieldBottom">The row below the focused text field, or null when none has the focus.</param>
/// <param name="CanGoBack">Whether a menu or dialog is open, so that going back closes it.</param>
public sealed record ScreenFrame(int Columns, int Rows, IReadOnlyList<ScreenCell> Cells, int? FieldBottom, bool CanGoBack);
