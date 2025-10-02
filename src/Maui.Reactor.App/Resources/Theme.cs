namespace Maui.Reactor.App.Resources;

internal static class ApplicationTheme
{
    private static Color Shadow { get; } = Color.FromUint(0xFF4A5367);
    public static Brush ShadowBrush { get; } = new SolidColorBrush(Shadow);
    public static Brush ShadowDarkBrush { get; } = new SolidColorBrush(Shadow);
    public static Color Background { get; } = Color.FromUint(0xFFF2F6FF);
    public static Color Background2 { get; } = Color.FromUint(0xFF17203A);
}
