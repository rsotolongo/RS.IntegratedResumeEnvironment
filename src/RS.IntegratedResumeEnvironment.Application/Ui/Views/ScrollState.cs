using System.Runtime.InteropServices;

namespace RS.IntegratedResumeEnvironment.Application.Ui.Views;

[StructLayout(LayoutKind.Auto)]
internal readonly record struct ScrollState(int Top, int Visible, int Total, int Left, int ViewWidth, int TotalWidth);
