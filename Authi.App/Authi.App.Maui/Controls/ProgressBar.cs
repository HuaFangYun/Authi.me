using Authi.Common.Client;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Graphics;
using System;

namespace Authi.App.Maui.Controls
{
    public class ProgressBar : GraphicsView, IDrawable
    {
        private static readonly TimeSpan RefreshInterval = TimeSpan.FromMilliseconds(33);

        public static readonly BindableProperty PrimaryColorProperty = BindableProperty.Create(
            nameof(PrimaryColor), typeof(Color), typeof(ProgressBar), Colors.Transparent, propertyChanged: OnColorChanged);

        public static readonly BindableProperty SecondaryColorProperty = BindableProperty.Create(
            nameof(SecondaryColor), typeof(Color), typeof(ProgressBar), Colors.Transparent, propertyChanged: OnColorChanged);

        public Color PrimaryColor
        {
            get => (Color)GetValue(PrimaryColorProperty);
            set => SetValue(PrimaryColorProperty, value);
        }

        public Color SecondaryColor
        {
            get => (Color)GetValue(SecondaryColorProperty);
            set => SetValue(SecondaryColorProperty, value);
        }

        private IDispatcherTimer? _timer;
        private Window? _window;

        public ProgressBar()
        {
            SetDynamicResource(PrimaryColorProperty, "Tertiary");
            SetDynamicResource(SecondaryColorProperty, "OnTertiary");

            Drawable = this;
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            var width = dirtyRect.Width;
            var height = dirtyRect.Height;
            if (width <= 0 || height <= 0)
            {
                return;
            }

            var timeLeft = (int)DateTime.Now.TimeOfDay.TotalMilliseconds % Config.UpdateMs;
            var progress = timeLeft / (float)Config.UpdateMs;
            var estimate = 1f - progress;

            var radius = height / 2;
            var diameter = height;

            var fullWidth = width + radius * 4;
            var primaryLeft = -radius;
            var primaryRight = fullWidth * progress - radius * 4;

            var secondaryLeft = primaryRight + diameter;
            var secondaryRight = width + radius;
            if (secondaryLeft > width - diameter * 2)
            {
                secondaryLeft = width - diameter * 2;
            }
            var circleRight = secondaryLeft + diameter;

            var primaryColor = PrimaryColor;
            var secondaryBaseColor = SecondaryColor;
            var secondaryColor = new Color(
                primaryColor.Red * progress + secondaryBaseColor.Red * estimate,
                primaryColor.Green * progress + secondaryBaseColor.Green * estimate,
                primaryColor.Blue * progress + secondaryBaseColor.Blue * estimate,
                primaryColor.Alpha * progress + secondaryBaseColor.Alpha * estimate);

            FillRoundedRect(canvas, secondaryColor, secondaryLeft, secondaryRight, height, radius);
            FillRoundedRect(canvas, primaryColor, primaryLeft, primaryRight, height, radius);
            FillRoundedRect(canvas, primaryColor, secondaryLeft, circleRight, height, radius);
        }

        private static void OnColorChanged(BindableObject bindable, object oldValue, object newValue)
        {
            var control = (ProgressBar)bindable;
            control.Invalidate();
        }

        private static void FillRoundedRect(ICanvas canvas, Color color, float left, float right, float height, float radius)
        {
            if (right <= left)
            {
                return;
            }
            canvas.FillColor = color;
            canvas.FillRoundedRectangle(left, 0, right - left, height, radius);
        }

        private void StartTimer()
        {
            if (_timer == null)
            {
                _timer = Dispatcher.CreateTimer();
                _timer.Interval = RefreshInterval;
                _timer.Tick += (_, _) => Invalidate();
            }
            if (!_timer.IsRunning)
            {
                _timer.Start();
            }
            Invalidate();
        }

        private void StopTimer()
        {
            _timer?.Stop();
        }

        private void OnLoaded(object? sender, EventArgs e)
        {
            _window = Window;
            if (_window != null)
            {
                _window.Stopped += OnWindowStopped;
                _window.Resumed += OnWindowResumed;
            }
            StartTimer();
        }

        private void OnUnloaded(object? sender, EventArgs e)
        {
            StopTimer();
            if (_window != null)
            {
                _window.Stopped -= OnWindowStopped;
                _window.Resumed -= OnWindowResumed;
                _window = null;
            }
        }

        private void OnWindowStopped(object? sender, EventArgs e) => StopTimer();

        private void OnWindowResumed(object? sender, EventArgs e) => StartTimer();
    }
}
