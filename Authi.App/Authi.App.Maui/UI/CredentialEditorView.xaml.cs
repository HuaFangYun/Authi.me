using Authi.App.Logic.ViewModels;
using Authi.App.Maui.Controls;
using Authi.App.Maui.Extensions;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System;
using System.Collections.Generic;
using System.Globalization;
using L10n = Authi.App.Logic.Localization;

namespace Authi.App.Maui.UI;

public partial class CredentialEditorView : IAdaptiveView
{
    private ICredentialEditorViewModel? ViewModel => BindingContext as ICredentialEditorViewModel;

    private readonly IReadOnlyDictionary<object, Label> _labeledEntries;

    private bool _isCompact = true;

    public CredentialEditorView()
    {
        InitializeComponent();
        ButtonsGrid.UseSystemInsetsAsPadding(new(SafeAreaRegions.None, SafeAreaRegions.None, SafeAreaRegions.Container, SafeAreaRegions.Container));
        EditorContent.SizeChanged += OnEditorContentSizeChanged;

        var bottom = QrScanButton.HeightRequest + QrScanButton.Margin.VerticalThickness;
        CredentialsEditorView.Padding = new Thickness(0, 0, 0, bottom);

        _labeledEntries = new Dictionary<object, Label>()
        {
            { TitleEntry, TitleLabel  },
            { SecretEntry, SecretLabel },
            { SubtitleEntry, SubtitleLabel },
            { PeriodEntry, PeriodLabel }
        };
    }

    private void OnEditorContentSizeChanged(object? sender, EventArgs e)
    {
        const double MinContentHeight = 96;
        var buttonsHeight = QrScanButton.HeightRequest + QrScanButton.Margin.VerticalThickness;
        ButtonsGrid.IsVisible = EditorContent.Height >= buttonsHeight + MinContentHeight;
    }

    public void SetCompactSize(bool isCompact)
    {
        _isCompact = isCompact;
        UpdateButtonsBackground(isCompact);
        Header.SetCompactSize(isCompact);
        foreach (var label in _labeledEntries.Values)
        {
            label.SetDynamicResource(BackgroundProperty, isCompact
                ? "SurfaceBrush"
                : "Surface2Brush");
        }
    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();

        AuthiApp.Current.RequestedThemeChanged -= OnRequestedThemeChanged;
        if (Handler != null)
        {
            AuthiApp.Current.RequestedThemeChanged += OnRequestedThemeChanged;
            UpdateButtonsBackground(_isCompact);
        }
    }

    private void UpdateButtonsBackground(bool isCompact)
    {
        var from = AuthiApp.Current.GetResource<Color>(isCompact ? "Surface" : "Surface2");
        var to = from.WithAlpha(0);
        ButtonsBackground.Background = new LinearGradientBrush(
            [
                new GradientStop(to, 0f),
                new GradientStop(from, 0.5f),
            ],
            new Point(0, 0),
            new Point(0, 1));
    }

    private void OnRequestedThemeChanged(object? sender, AppThemeChangedEventArgs e) => UpdateButtonsBackground(_isCompact);

    private void OnBindingContextChanged(object sender, EventArgs e)
    {
        if (ViewModel != null)
        {
            Header.Title = ViewModel.PageTitle;
        }
    }

    private void OnClose(object sender, EventArgs e)
    {
        ViewModel?.Close();
    }

    private void OnSaveClicked(object sender, EventArgs e)
    {
        ViewModel?.Save();
    }

    private void OnFocusedEntry(object sender, FocusEventArgs e) => SetLabelFocusedState(_labeledEntries[sender]);

    private void OnUnfocusedEntry(object sender, FocusEventArgs e) => SetLabelUnfocusedState(_labeledEntries[sender]);

    private void OnUnfocusedPeriod(object sender, FocusEventArgs e)
    {
        OnUnfocusedEntry(sender, e);
        if (ViewModel == null)
        {
            return;
        }
        if (int.TryParse(PeriodEntry.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var period) && period >= 1)
        {
            return;
        }
        if (ViewModel.Period < 1)
        {
            ViewModel.Period = 1;
        }
        PeriodEntry.Text = ViewModel.Period.ToString(CultureInfo.InvariantCulture);
    }

    private async void OnAdvancedClicked(object sender, EventArgs e)
    {
        AdvancedContent.IsVisible = !AdvancedContent.IsVisible;
        await AdvancedChevron.RotateToAsync(AdvancedContent.IsVisible ? 180 : 0, AnimationLength.ShortUnsigned, Easing.CubicOut);
    }

    private static void SetLabelFocusedState(Label label)
    {
        label.SetDynamicResource(Label.TextColorProperty, "Primary");
    }

    private static void SetLabelUnfocusedState(Label label)
    {
        label.SetDynamicResource(Label.TextColorProperty, "OnSurface");
    }

    private async void OnScanQR(object sender, EventArgs e)
    {
        var scanner = new QrScanner();
        scanner.CodeDetected += OnQrCodeDetected;
        await DialogPresenter.Current.ShowDialogAsync(
            title: null,
            content: scanner,
            L10n.Generic.Cancel);
        scanner.CodeDetected -= OnQrCodeDetected;
    }

    private void OnQrCodeDetected(string code)
    {
        if (ViewModel == null)
        {
            return;
        }
        if (ViewModel.QrScanned(code))
        {
            DialogPresenter.Current.HideDialog();
        }
    }
}
