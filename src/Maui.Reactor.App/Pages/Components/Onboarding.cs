using Border = MauiReactor.Border;

namespace Maui.Reactor.App.Pages.Components;

internal class OnboardingState
{
    public double TranslationY { get; set; }

    public bool ShowLogin { get; set; }
}

internal partial class Onboarding : Component<OnboardingState>
{
    [Prop] private bool _show;

    [Prop] private Action? _onClose;

    protected override void OnMountedOrPropsChanged()
    {
        State.TranslationY = _show ? -50 : -DeviceDisplay.Current.MainDisplayInfo.Height;
        base.OnMountedOrPropsChanged();
    }

    public override VisualNode Render()
        => Grid(
               "*",
               "*",
               RenderBody(),
               new Login()
                   .Show(State.ShowLogin)
                   .OnClose(() => SetState(s => s.ShowLogin = false)))
           .TranslationY(State.TranslationY)
           .WithAnimation(easing: ExtendedEasing.OutQuart, duration: 600);

    private Border RenderBody()
        => Border(
               Grid(
                   "100, Auto, *, 100, 76",
                   "*",
                   Image("onboarding_background.png")
                       .Aspect(Aspect.Fill)
                       .GridRowSpan(5),
                   RenderCloseButton(),
                   Label("Learn design & code")
                       .GridRow(1)
                       .Margin(40, 32, 120, 30)
                       .FontFamily("Poppins")
                       .FontSize(60)
                       .FontAttributes(FontAttributes.Bold)
                       .TextColor(Colors.Black),
                   Label(
                           "Don’t skip design. Learn design and code, by building real apps with React and Swift. Complete courses about the best tools.")
                       .FontSize(17)
                       .GridRow(2)
                       .Margin(40, 0, 120, 0)
                       .TextColor(Colors.Black),
                   new StartCourseButton()
                       .OnTapped(() => SetState(s => s.ShowLogin = true))
                       .GridRow(3),
                   Label(
                           "Purchase includes access to 30+ courses, 240+ premium tutorials, 120+ hours of videos, source files and certificates.")
                       .FontSize(12)
                       .GridRow(4)
                       .TextColor(Colors.Black)
                       .Margin(40, 0, 50, 31)))
           .StrokeCornerRadius(30)
           .Margin(7, 0, 7, 10)
           .Background(Colors.White);

    private ImageButton RenderCloseButton()
        => ImageButton("close.png")
           .Aspect(Aspect.Center)
           .CornerRadius(18)
           .Shadow(
               new Shadow().Brush(ApplicationTheme.ShadowBrush)
                           .Opacity(0.1f).Offset(5, 5))
           .HeightRequest(36)
           .WidthRequest(36)
           .HEnd()
           .VEnd()
           .Margin(24, 0)
           .BackgroundColor(Colors.White)
           .OnClicked(_onClose);
}

internal class StartCourseButtonState
{
    public bool IsPressed { get; set; }
    public double MainScale { get; set; } = 1.0f;
    public double BorderScaleX { get; set; }
}

internal class StartCourseButton : Component<StartCourseButtonState>
{
    private Action _onTapped = null!;

    public StartCourseButton OnTapped(Action action)
    {
        _onTapped = action;

        return this;
    }

    public override VisualNode Render()
        => new CanvasView()
           {
               new Align
                   {
                       new Group
                       {
                           new Align
                               {
                                   new Box()
                                       .CornerRadius(10, 20, 20, 20)
                                       .Background(
                                           new LinearGradientBrush(
                                           [
                                               new GradientStop(Color.FromArgb("#F6AAA2"), 0.1535f),
                                               new GradientStop(Color.FromArgb("#FF557C"), 0.8795f)
                                           ]))
                               }
                               .HStart()
                               .VStart()
                               .Height(63)
                               .Width(69),
                           new Picture("RiveApp.Resources.Images.start_course_button.png")
                               .Margin(8, 8, 0, 0),
                           new Align()
                               {
                                   new ClipRectangle
                                   {
                                       new Box
                                           {
                                               new Align
                                                   {
                                                       new Box()
                                                           .CornerRadius(25)
                                                           .BorderColor(Color.FromUint(0xFF6792FF).WithLuminosity(0.6f))
                                                           .BackgroundColor(Colors.Transparent)
                                                           .BorderSize(2)
                                                   }
                                                   .HCenter()
                                                   .Width(228)
                                           }
                                           .Padding(9, 10, 2, 2)
                                           .IsVisible(State.IsPressed),
                                   }
                               }
                               .Width(() => 236.0f * (float)State.BorderScaleX)
                               .HCenter(),
                           new AnimationController
                               {
                                   new SequenceAnimation
                                       {
                                           new DoubleAnimation()
                                               .StartValue(1.0)
                                               .TargetValue(0.8)
                                               .Duration(200)
                                               .Easing(Easing.CubicIn)
                                               .OnTick(v => SetState(s => s.MainScale = v, false)),
                                           new DoubleAnimation()
                                               .StartValue(0.8)
                                               .TargetValue(1.0)
                                               .Duration(200)
                                               .Easing(Easing.CubicOut)
                                               .OnTick(v => SetState(s => s.MainScale = v, false)),
                                           new DoubleAnimation()
                                               .StartValue(0.0)
                                               .TargetValue(1.0)
                                               .Easing(Easing.CubicIn)
                                               .Duration(300)
                                               .OnTick(v => SetState(s => s.BorderScaleX = v, false)),
                                           new DoubleAnimation()
                                               .StartValue(1.0)
                                               .TargetValue(0.0)
                                               .Easing(Easing.CubicIn)
                                               .Duration(20)
                                               .OnTick(v => SetState(s => s.BorderScaleX = v, false))
                                       }
                                       .IterationCount(1)
                               }
                               .IsEnabled(State.IsPressed)
                               .OnIsEnabledChanged(isEnabled => SetState(s => s.IsPressed = isEnabled))
                       }
                   }
                   .ScaleX(() => (float)State.MainScale)
                   .ScaleY(() => (float)State.MainScale)
           }
           .HeightRequest(66)
           .WidthRequest(236)
           .BackgroundColor(Colors.Transparent)
           .OnTapped(() =>
           {
               SetState(s => s.IsPressed = true);
               Application.Current?.Dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(800), _onTapped);
           })
           .Margin(40, 23)
           .HStart();
}
