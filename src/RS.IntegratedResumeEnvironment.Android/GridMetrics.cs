using System.Runtime.InteropServices;

namespace RS.IntegratedResumeEnvironment.Android;

// Departure Mono is a pixel font drawn on a 7 by 14 cell at 11 pixels, so whole multiples of 11 stay sharp.
[StructLayout(LayoutKind.Auto)]
internal readonly record struct GridMetrics(int TextSize, int CellWidth, int CellHeight, int Columns, int Rows)
{
    private const int _designSize = 11;
    private const int _designWidth = 7;
    private const int _designHeight = 14;
    private const int _minimumColumns = 80;
    private const int _minimumRows = 24;

    public static GridMetrics Fit(int width, int height, float wantedTextSize)
    {
        int largest = Math.Min(width / (_minimumColumns * _designWidth), height / (_minimumRows * _designHeight));
        int wanted = Math.Max(1, Convert.ToInt32(Math.Round(wantedTextSize / _designSize, MidpointRounding.AwayFromZero)));
        int scale = Math.Max(1, Math.Min(largest, wanted));
        int cellWidth = scale * _designWidth;
        int cellHeight = scale * _designHeight;
        return new GridMetrics(scale * _designSize, cellWidth, cellHeight, width / cellWidth, height / cellHeight);
    }
}
