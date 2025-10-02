using Android.App;
using Android.Runtime;
using System;

namespace Maui.Reactor.App
{
    [Application]
    public class MainApplication : MauiApplication
    {
        public MainApplication(IntPtr handle, JniHandleOwnership ownership)
            : base(handle, ownership) { }

        protected override MauiApp CreateMauiApp()
            => MauiProgram.CreateMauiApp();
    }
}
