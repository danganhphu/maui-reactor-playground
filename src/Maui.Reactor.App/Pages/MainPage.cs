using Maui.Reactor.App.Pages.Components;
using Home = Maui.Reactor.App.Pages.Components.Home;
using MenuButton = Maui.Reactor.App.Pages.Components.MenuButton;
using NavBar = Maui.Reactor.App.Pages.Components.NavBar;
using Onboarding = Maui.Reactor.App.Pages.Components.Onboarding;
using SideMenu = Maui.Reactor.App.Pages.Components.SideMenu;

namespace Maui.Reactor.App.Pages;

internal class MainPage : Component<MainPageState>
{
    public override VisualNode Render()
        => ContentPage(
               new StatusBarBehavior()
                   .StatusBarColor(ApplicationTheme.Background2)
                   .StatusBarStyle(CommunityToolkit.Maui.Core.StatusBarStyle.LightContent),
               Grid(
                   "*",
                   "*",
                   new Home()
                       .IsShown(!State.IsSideMenuShown)
                       .IsMovedBack(State.ShowOnboarding)
                       .OnShowOnboarding(() => SetState(s => s.ShowOnboarding = true)),
                   new SideMenu()
                       .IsShown(State.IsSideMenuShown),
                   new MenuButton()
                       .IsShown(State.IsSideMenuShown)
                       .OnToggle(() => SetState(s => s.IsSideMenuShown = !s.IsSideMenuShown)),
                   new Onboarding()
                       .Show(State.ShowOnboarding)
                       .OnClose(() => SetState(s => s.ShowOnboarding = false)),
                   new NavBar()
                       .Show(!State.IsSideMenuShown && !State.ShowOnboarding)))
           .Set(MauiControls.NavigationPage.HasNavigationBarProperty, false)
           .BackgroundColor(ApplicationTheme.Background2);
}
