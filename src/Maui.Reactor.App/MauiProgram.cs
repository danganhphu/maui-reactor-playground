#if ANDROID
    using Microsoft.Maui.Controls.Compatibility.Platform.Android;
#endif

    namespace Maui.Reactor.App;

    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiReactorApp<MainPage>()
                .UseMauiCommunityToolkit()
                .ConfigureMauiHandlers(_ => { })
                .UseSkiaSharp()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("Inter-Regular.ttf", "InterRegular");
                    fonts.AddFont("Inter-SemiBold.ttf", "InterSemiBold");
                    fonts.AddFont("Poppins-Bold.ttf", "PoppinsBold");
                });

            RemoveBordersFromEntry();

            return builder.Build();
        }

        [ComponentServices]
        private static void RemoveBordersFromEntry()
        {
            Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping(
                "Borderless",
                (handler, _) =>
                {
                #if ANDROID
                    handler.PlatformView.Background = null;
                    handler.PlatformView.SetBackgroundColor(Android.Graphics.Color.Transparent);
                    handler.PlatformView.BackgroundTintList =
                        Android.Content.Res.ColorStateList.ValueOf(Colors.Transparent.ToAndroid());

                    if (Android.Graphics.PorterDuff.Mode.Darken is not null)
                    {
                        handler.PlatformView.TextCursorDrawable?.SetColorFilter(
                            new Android.Graphics.PorterDuffColorFilter(
                                Android.Graphics.Color.White,
                                Android.Graphics.PorterDuff.Mode.Darken));
                    }
                #elif IOS
            handler.PlatformView.BackgroundColor = UIKit.UIColor.Clear;
            handler.PlatformView.Layer.BorderWidth = 0;
            handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None;
            handler.PlatformView.TintColor = UIKit.UIColor.White;
                #endif
                });

            Microsoft.Maui.Handlers.PickerHandler.Mapper.AppendToMapping(
                "Borderless",
                (handler, _) =>
                {
                #if ANDROID
                    handler.PlatformView.Background = null;
                    handler.PlatformView.SetBackgroundColor(Android.Graphics.Color.Transparent);
                    handler.PlatformView.BackgroundTintList =
                        Android.Content.Res.ColorStateList.ValueOf(Colors.Transparent.ToAndroid());
                #elif IOS
            handler.PlatformView.BackgroundColor = UIKit.UIColor.Clear;
            handler.PlatformView.Layer.BorderWidth = 0;
            handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None;
                #endif
                });
        }
    }
