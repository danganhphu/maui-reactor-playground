namespace Maui.Reactor.App.Pages.Components;

internal partial class MenuButton : Component<MenuButtonState>
{
    [Prop] private Action? _onToggle;

    [Prop] private bool _isShown;

    protected override void OnPropsChanged()
    {
        State.TranslationX = _isShown ? 180 : 0;
        base.OnPropsChanged();
    }

    public override VisualNode Render()
        => Grid(
               "44",
               "44",
               ContentView(RenderButton("menu_black.png", !_isShown))
                   .Opacity(!_isShown ? 1.0 : 0.0)
                   .WithAnimation(easing: Easing.CubicIn, duration: 300),
               ContentView(RenderButton("close_black.png", _isShown))
                   .Opacity(_isShown ? 1.0 : 0.0)
                   .WithAnimation(easing: Easing.CubicIn, duration: 300))
           .VStart()
           .HStart()
           .Margin(24, 54)
           .TranslationX(State.TranslationX)
           .WithAnimation(easing: Easing.CubicIn, duration: 300);

    private ImageButton RenderButton(string image, bool show)
        => ImageButton(image)
           .Aspect(Aspect.Center)
           .CornerRadius(18)
           .Shadow(
               new Shadow().Brush(show ? ApplicationTheme.ShadowBrush : ApplicationTheme.ShadowDarkBrush)
                           .Opacity(0.1f).Offset(5, 5))
           .HeightRequest(36)
           .WidthRequest(36)
           .BackgroundColor(Colors.White)
           .OnClicked(_onToggle);
}
