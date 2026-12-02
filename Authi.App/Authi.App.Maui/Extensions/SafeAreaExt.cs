#if ANDROID
using AndroidX.Core.Graphics;
using AndroidX.Core.View;
using Microsoft.Maui.ApplicationModel;
#endif

using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace Authi.App.Maui.Extensions
{
    public static class SafeAreaExt
    {
        public static void UseSystemInsetsAsPadding(this Layout layout, SafeAreaEdges edges)
        {
            layout.SafeAreaEdges = SafeAreaEdges.None;
#if ANDROID
            var basePadding = layout.Padding;

            void Update()
            {
                var insets = GetSystemInsets(edges);
                var padding = new Thickness(
                    basePadding.Left + insets.Left,
                    basePadding.Top + insets.Top,
                    basePadding.Right + insets.Right,
                    basePadding.Bottom + insets.Bottom);
                if (layout.Padding != padding)
                {
                    layout.Padding = padding;
                }
            }

            Update();
            layout.SizeChanged += (_, _) => Update();
#endif
        }

#if ANDROID
        private static Thickness GetSystemInsets(SafeAreaEdges edges)
        {
            if (Platform.CurrentActivity?.Window?.DecorView is not Android.Views.View view ||
                ViewCompat.GetRootWindowInsets(view) is not WindowInsetsCompat windowInsets ||
                windowInsets.GetInsets(
                    WindowInsetsCompat.Type.SystemBars() |
                    WindowInsetsCompat.Type.DisplayCutout()) is not Insets insets)
            {
                return Thickness.Zero;
            }
            
            var isKeyboardVisible = windowInsets.IsVisible(WindowInsetsCompat.Type.Ime());
            var density = view.Context?.Resources?.DisplayMetrics?.Density ?? 1f;

            return new Thickness(
                edges.Left != SafeAreaRegions.None ? insets.Left / density : 0,
                edges.Top != SafeAreaRegions.None ? insets.Top / density : 0,
                edges.Right != SafeAreaRegions.None ? insets.Right / density : 0,
                edges.Bottom != SafeAreaRegions.None && !isKeyboardVisible ? insets.Bottom / density : 0);
        }
#endif
    }
}
