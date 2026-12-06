using Authi.App.Logic.ViewModels;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using System;

namespace Authi.App.Maui.UI;

public partial class CredentialItemView
{
    private static CredentialViewModel? _editedViewModel;
    private CredentialViewModel? _viewModel;

    public CredentialItemView()
    {
        InitializeComponent();
    }

    private void OnBindingContextChanged(object sender, EventArgs e)
    {
        _viewModel = (CredentialViewModel)BindingContext;
    }

    private void OnClicked(object sender, EventArgs e)
    {
        _viewModel?.CopyToClipboard();
        AnimateClick();
    }

    private void AnimateClick()
    {
        if (this.AnimationIsRunning(nameof(AnimateClick)))
        {
            return;
        }
        const double begin = 0;
        const double down = 0.25;
        const double up = 0.5;
        const double end = 1d;
        var cornerRadius = RootShape.CornerRadius.TopLeft;
        var scaleDownX = Root.Width > Root.Margin.HorizontalThickness ? (Root.Width - Root.Margin.HorizontalThickness) / Root.Width : 1;
        var scaleDownY = Root.Height > Root.Margin.VerticalThickness ? (Root.Height - Root.Margin.VerticalThickness) / Root.Height : 1;
        var scaleUpX = Root.Width > 0 ? (Root.Width + Root.Margin.HorizontalThickness) / Root.Width : 1;
        var scaleUpY = Root.Height > 0 ? (Root.Height + Root.Margin.VerticalThickness * 2) / Root.Height : 1;
        var animation = new Animation
        {
            { begin, down, new Animation(v => RootShape.CornerRadius = v, cornerRadius, Root.Height / 2, Easing.CubicOut) },
            { begin, down, new Animation(v => Root.ScaleX = v, 1, scaleDownX, Easing.CubicOut) },
            { begin, down, new Animation(v => Root.ScaleY = v, 1, scaleDownY, Easing.CubicOut) },
            { down, up, new Animation(v => RootShape.CornerRadius = v, Root.Height / 2, 0, Easing.CubicIn) },
            { down, up, new Animation(v => Root.ScaleX = v, scaleDownX, scaleUpX, Easing.CubicIn) },
            { down, up, new Animation(v => Root.ScaleY = v, scaleDownY, scaleUpY, Easing.CubicIn) },
            { up, end, new Animation(v => RootShape.CornerRadius = v, 0, cornerRadius, Easing.CubicOut) },
            { up, end, new Animation(v => Root.ScaleX = v, scaleUpX, 1, Easing.CubicOut) },
            { up, end, new Animation(v => Root.ScaleY = v, scaleUpY, 1, Easing.CubicOut) },
        };
        animation.Commit(this, nameof(AnimateClick), length: AnimationLength.LongUnsigned);
    }

    private void OnEditClicked(object sender, EventArgs e)
    {
        _viewModel?.Edit();
    }

    private void OnDeleteClicked(object sender, EventArgs e)
    {
        _viewModel?.Delete();
    }

    private void OptionsClicked(object sender, EventArgs e)
    {
        if (_viewModel is not CredentialViewModel viewModel)
        {
            return;
        }

        if (!viewModel.IsEditing &&
            _editedViewModel is CredentialViewModel previous &&
            previous != viewModel)
        {
            previous.IsEditing = false;
        }

        viewModel.IsEditing = !viewModel.IsEditing;
        _editedViewModel = viewModel.IsEditing ? viewModel : null;
    }
}