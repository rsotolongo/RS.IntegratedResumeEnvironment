using Android.Graphics;

namespace RS.IntegratedResumeEnvironment.Android;

// Frame, shade and block characters are drawn as shapes, so that lines join across cells.
internal sealed class CellPainter : IDisposable
{
    private const int _opaque = -16_777_216; // 0xFF000000: no transparency.

    // Each group is one line as x1 y1 x2 y2, where 0 and 4 are the edges, 2 the middle and 1 and 3 beside it.
    private static readonly Dictionary<char, string> Lines = new()
    {
        ['─'] = "0242",
        ['│'] = "2024",
        ['═'] = "0141 0343",
        ['║'] = "1014 3034",
        ['┌'] = "2242 2224",
        ['┐'] = "2202 2224",
        ['└'] = "2242 2220",
        ['┘'] = "2202 2220",
        ['├'] = "2024 2242",
        ['┤'] = "2024 0222",
        ['╔'] = "1141 1114 3343 3334",
        ['╗'] = "3101 3134 1303 1314",
        ['╚'] = "1343 1310 3141 3130",
        ['╝'] = "3303 3330 1101 1110",
    };

    // The part of the cell's height a block character fills, in quarters.
    private static readonly Dictionary<char, (int From, int To)> Blocks = new()
    {
        ['█'] = (0, 4),
        ['▀'] = (0, 2),
        ['▄'] = (2, 4),
        ['▂'] = (3, 4),
    };

    private readonly Paint _text = new(PaintFlags.AntiAlias);
    private readonly Paint _fill = new();
    private readonly Dictionary<(char Glyph, int Foreground, int Background), Bitmap> _shades = [];
    private GridMetrics _metrics;

    public CellPainter(Typeface font)
    {
        _text.SetTypeface(font);
    }

    public void Use(GridMetrics metrics)
    {
        _metrics = metrics;
        _text.TextSize = metrics.TextSize;
        _fill.StrokeWidth = Math.Max(1, metrics.CellWidth / 9);
        Forget();
    }

    public void Draw(Canvas canvas, string glyph, int foreground, int background, float x, float y)
    {
        _fill.Color = Opaque(background);
        canvas.DrawRect(x, y, x + _metrics.CellWidth, y + _metrics.CellHeight, _fill);
        if (string.IsNullOrWhiteSpace(glyph))
        {
            return;
        }

        _fill.Color = Opaque(foreground);
        if (glyph.Length is 1 && Shape(canvas, glyph[0], foreground, background, x, y))
        {
            return;
        }

        _text.Color = Opaque(foreground);
        using Paint.FontMetrics font = _text.GetFontMetrics()!;
        canvas.DrawText(glyph, x, y + ((_metrics.CellHeight - font.Descent + font.Ascent) / 2) - font.Ascent, _text);
    }

    public void Dispose()
    {
        Forget();
        _text.Dispose();
        _fill.Dispose();
    }

    private static Color Opaque(int rgb)
    {
        return new Color(_opaque | rgb);
    }

    private static bool Filled(char glyph, int across, int down)
    {
        bool sparse = (across + (down * 2)) % 4 is 0;
        return glyph switch
        {
            '▒' => (across + down) % 2 is 0,
            '░' => sparse,
            _ => !sparse,
        };
    }

    private bool Shape(Canvas canvas, char glyph, int foreground, int background, float x, float y)
    {
        if (Lines.TryGetValue(glyph, out string? lines))
        {
            DrawLines(canvas, lines, x, y);
            return true;
        }

        if (Blocks.TryGetValue(glyph, out (int From, int To) block))
        {
            canvas.DrawRect(x, y + (_metrics.CellHeight * block.From / 4f), x + _metrics.CellWidth, y + (_metrics.CellHeight * block.To / 4f), _fill);
            return true;
        }

        if (glyph is not ('▓' or '▒' or '░'))
        {
            return false;
        }

        canvas.DrawBitmap(Shade(glyph, foreground, background), x, y, paint: null);
        return true;
    }

    private void DrawLines(Canvas canvas, string lines, float x, float y)
    {
        float gap = Math.Max(2, _metrics.CellWidth / 6f);
        float[] across = [0, (_metrics.CellWidth / 2f) - gap, _metrics.CellWidth / 2f, (_metrics.CellWidth / 2f) + gap, _metrics.CellWidth];
        float[] down = [0, (_metrics.CellHeight / 2f) - gap, _metrics.CellHeight / 2f, (_metrics.CellHeight / 2f) + gap, _metrics.CellHeight];
        foreach (string line in lines.Split(' '))
        {
            canvas.DrawLine(x + across[line[0] - '0'], y + down[line[1] - '0'], x + across[line[2] - '0'], y + down[line[3] - '0'], _fill);
        }
    }

    private Bitmap Shade(char glyph, int foreground, int background)
    {
        if (_shades.TryGetValue((glyph, foreground, background), out Bitmap? known))
        {
            return known;
        }

        int dot = Math.Max(2, _metrics.CellWidth / 6);
        var bitmap = Bitmap.CreateBitmap(_metrics.CellWidth, _metrics.CellHeight, Bitmap.Config.Argb8888!);
        using Canvas canvas = new(bitmap);
        using Paint paint = new();
        for (int down = 0; down * dot < _metrics.CellHeight; down++)
        {
            for (int across = 0; across * dot < _metrics.CellWidth; across++)
            {
                paint.Color = Opaque(Filled(glyph, across, down) ? foreground : background);
                canvas.DrawRect(across * dot, down * dot, (across + 1) * dot, (down + 1) * dot, paint);
            }
        }

        _shades[(glyph, foreground, background)] = bitmap;
        return bitmap;
    }

    private void Forget()
    {
        foreach (Bitmap bitmap in _shades.Values)
        {
            bitmap.Dispose();
        }

        _shades.Clear();
    }
}
