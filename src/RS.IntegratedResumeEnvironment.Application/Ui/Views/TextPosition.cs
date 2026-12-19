using System.Runtime.InteropServices;

namespace RS.IntegratedResumeEnvironment.Application.Ui.Views;

[StructLayout(LayoutKind.Auto)]
internal readonly record struct TextPosition(int Line, int Column)
{
    public bool IsAfter(TextPosition other)
    {
        return Line != other.Line ? Line > other.Line : Column > other.Column;
    }
}
