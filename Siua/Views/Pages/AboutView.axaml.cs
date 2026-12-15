using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Siua.ViewModels;

namespace Siua.Views.Pages;

/// <summary>展示应用版本与作者信息的页面。</summary>
public partial class AboutView : UserControl
{
    public AboutView()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object? sender, EventArgs e)
    {
        if (DataContext is not AboutViewModel viewModel) return;
        viewModel.PropertyChanged += (_, args) =>
        {
            switch (args.PropertyName)
            {
                case nameof(AboutViewModel.IsReleaseNotesOpen):
                    if (viewModel.IsReleaseNotesOpen) PlayOpen(ReleasePanel);
                    else ResetPanel(ReleasePanel);
                    break;
                case nameof(AboutViewModel.IsHistoryOpen):
                    if (viewModel.IsHistoryOpen)
                        PlayOpen(HistoryPanel, HistoryScroll);
                    else
                    {
                        ResetPanel(HistoryPanel);
                    }
                    break;
            }
        };
    }

    private static void PlayOpen(Border panel, ScrollViewer? scroll = null)
    {
        if (scroll is not null) scroll.Offset = new Vector(0, 0);
        Dispatcher.UIThread.Post(() =>
        {
            panel.Opacity = 1;
            panel.RenderTransform = new ScaleTransform(1, 1);
        }, DispatcherPriority.Loaded);
    }

    private static void ResetPanel(Border panel)
    {
        panel.Opacity = 1;
        panel.RenderTransform = new ScaleTransform(0.75, 0.75);
    }

    private void OnRowPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is Button button) button.RenderTransform = new ScaleTransform(0.94, 0.94);
    }

    private void OnRowPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (sender is Button button) button.RenderTransform = new ScaleTransform(1, 1);
    }

    private void OnRowPointerExited(object? sender, PointerEventArgs e)
    {
        if (sender is Button button) button.RenderTransform = new ScaleTransform(1, 1);
    }
}
