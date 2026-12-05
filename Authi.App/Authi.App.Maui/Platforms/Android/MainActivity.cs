using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using AndroidX.Activity;
using Authi.App.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using System;
using static Android.Content.Intent;

namespace Authi
{
    [Activity(
        Theme = "@style/Maui.SplashTheme", 
        MainLauncher = true,
        LaunchMode = LaunchMode.SingleTop,
        ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    [IntentFilter([ActionView],
        Categories = new[] { CategoryDefault, CategoryBrowsable },
        DataScheme = "otpauth",
        DataHost = "*",
        DataPathPrefix = "/")]
    public partial class MainActivity : MauiAppCompatActivity
    {
        private OnBackPressedCallback? _backPressedCallback;

        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            MauiHandlers.Initialize();
            _backPressedCallback = new AppBackPressedCallback(this);
            OnBackPressedDispatcher.AddCallback(this, _backPressedCallback);

            if (Platform.CurrentActivity?.Window is Android.Views.Window window)
            {
                EdgeToEdge.Enable(this);
                UpdateSystemBarsAppearance();
            }

            AuthiApp.Current.RequestedThemeChanged -= OnRequestedThemeChanged;
            AuthiApp.Current.RequestedThemeChanged += OnRequestedThemeChanged;

            if (Intent is Intent intent)
            {
                OnIntent(intent);
            }
        }

        protected override void OnDestroy()
        {
            AuthiApp.Current.RequestedThemeChanged -= OnRequestedThemeChanged;
            base.OnDestroy();
        }

        private void UpdateSystemBarsAppearance()
        {
            if (OperatingSystem.IsAndroidVersionAtLeast(30) && Window?.InsetsController is IWindowInsetsController controller)
            {
                var flags = (int)(WindowInsetsControllerAppearance.LightStatusBars | WindowInsetsControllerAppearance.LightNavigationBars);
                controller.SetSystemBarsAppearance(AuthiApp.Current.IsDarkMode ? 0 : flags, flags);
            }
        }

        protected override void OnNewIntent(Intent? intent)
        {
            base.OnNewIntent(intent);
            OnIntent(intent);
        }

        private static void OnIntent(Intent? intent)
        {
            if (intent?.DataString is string deeplink)
            {
                AuthiApp.Current.HandleDeeplink(deeplink);
            }
        }

        private void OnRequestedThemeChanged(object? sender, AppThemeChangedEventArgs e)
        {
            UpdateSystemBarsAppearance();
            MauiHandlers.RefreshThemedViews();
        }

        private sealed class AppBackPressedCallback(MainActivity activity) : OnBackPressedCallback(true)
        {
            private readonly MainActivity _activity = activity;

            public override void HandleOnBackPressed()
            {
                if (AuthiApp.Current.Window?.Page is Shell shell && 
                    shell.CurrentPage is Page page &&
                    page.SendBackButtonPressed() == true)
                {
                    return;
                }

                Enabled = false;
                try
                {
                    _activity.OnBackPressedDispatcher.OnBackPressed();
                }
                finally
                {
                    Enabled = true;
                }
            }
        }
    }
}
