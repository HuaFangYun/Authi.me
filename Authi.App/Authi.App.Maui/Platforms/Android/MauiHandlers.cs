using Android.Content.Res;
using Android.Graphics.Drawables;
using Authi.App.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;
using System;
using System.Linq;
using Color = Microsoft.Maui.Graphics.Color;

namespace Authi
{
    public partial class MainActivity
    {
        public static class MauiHandlers
        {
            public static void Initialize()
            {
                AddButton();
                AddEntry();
                AddRadioButton();
            }

            public static void RefreshThemedViews()
            {
                if (AuthiApp.Current.Window is not Window window)
                {
                    return;
                }

                foreach (var view in window.GetVisualTreeDescendants().OfType<IView>())
                {
                    switch (view)
                    {
                        case IEntry:
                            view.Handler?.UpdateValue(nameof(IView.Background));
                            break;
                        case IRadioButton:
                            view.Handler?.UpdateValue(nameof(RadioButtonHandler));
                            break;
                    }
                }
            }

            private static void AddButton()
            {
                ButtonHandler.Mapper.AppendToMapping(nameof(ButtonHandler), (handler, view) =>
                {
                    if (handler.PlatformView.Background is RippleDrawable ripple)
                    {
                        var rippleColor = AuthiApp.Current.GetResource<Color>("Semitransparent1").ToPlatform();
                        ripple.SetColor(ColorStateList.ValueOf(rippleColor));
                    }
                });
            }

            private static void AddEntry()
            {
                EntryHandler.Mapper.AppendToMapping(nameof(IView.Background), (handler, view) =>
                {
                    var density = handler.PlatformView.Context?.Resources?.DisplayMetrics?.Density;
                    if (!density.HasValue)
                    {
                        return;
                    }

                    var radiusPx = 8f * density.Value;

                    var focusedColor = AuthiApp.Current.GetResource<Color>("Primary").ToPlatform();
                    var focusedShape = new GradientDrawable();
                    focusedShape.SetShape(ShapeType.Rectangle);
                    focusedShape.SetCornerRadius(radiusPx);
                    focusedShape.SetColor(Android.Graphics.Color.Transparent);
                    focusedShape.SetStroke((int)(2.5f * density), focusedColor);

                    var unfocusedColor = AuthiApp.Current.GetResource<Color>("OnSurface").ToPlatform();
                    var unfocusedShape = new GradientDrawable();
                    unfocusedShape.SetShape(ShapeType.Rectangle);
                    unfocusedShape.SetCornerRadius(radiusPx);
                    unfocusedShape.SetColor(Android.Graphics.Color.Transparent);
                    unfocusedShape.SetStroke((int)(1f * density), unfocusedColor);

                    var stateListDrawable = new StateListDrawable();
                    stateListDrawable.AddState([Android.Resource.Attribute.StateFocused], focusedShape);
                    stateListDrawable.AddState([], unfocusedShape);

                    handler.PlatformView.Background = stateListDrawable;

                    var hPaddingPx = (int)(12 * density);
                    var vPaddingPx = (int)(8 * density);
                    handler.PlatformView.SetPadding(hPaddingPx, vPaddingPx, hPaddingPx, vPaddingPx);

                    if (OperatingSystem.IsAndroidVersionAtLeast(29))
                    {
                        handler.PlatformView.TextCursorDrawable?.SetTint(focusedColor);
                    }
                });
            }

            private static void AddRadioButton()
            {
                RadioButtonHandler.Mapper.AppendToMapping(nameof(RadioButtonHandler), (handler, view) =>
                {
                    if (handler.PlatformView is AndroidX.AppCompat.Widget.AppCompatRadioButton androidRadioButton)
                    {
                        androidRadioButton.ButtonTintList = new ColorStateList(
                            [
                                [Android.Resource.Attribute.StateChecked],
                                [-Android.Resource.Attribute.StateChecked]
                            ],
                            [
                                AuthiApp.Current.GetResource<Color>("Primary").ToPlatform(),
                                AuthiApp.Current.GetResource<Color>("Outline").ToPlatform()
                            ]
                        );
                    }
                });
            }
        }
    }
}
