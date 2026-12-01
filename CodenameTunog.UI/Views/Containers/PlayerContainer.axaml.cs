using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using CodenameTunog.UI.Converters;
using CodenameTunog.UI.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace CodenameTunog.UI.Views.Containers;

public partial class PlayerContainer : UserControl
{
    private PlayerContainerViewModel ViewModel => (PlayerContainerViewModel)DataContext!;

    public PlayerContainer()
    {
        InitializeComponent();
        DataContext = App.Services.GetRequiredService<PlayerContainerViewModel>();

        TimePositionSlider.AddHandler(PointerPressedEvent, TimePositionSlider_PointerPressed,
            RoutingStrategies.Tunnel, handledEventsToo: true);

        TimePositionSlider.AddHandler(PointerReleasedEvent, TimePositionSlider_PointerReleased,
            RoutingStrategies.Tunnel, handledEventsToo: true);
    }

    private void TimePositionSlider_PointerMoved(object? sender, PointerEventArgs e)
    {
        if (!ViewModel.MusicLoaded) return;

        var slider = (Slider)sender!;
        var track = slider.GetVisualDescendants().OfType<Track>().FirstOrDefault();
        if (track is null) return;

        double thumbWidth = track.Thumb?.Bounds.Width ?? 0;
        double x = e.GetPosition(track).X;
        double usable = track.Bounds.Width - thumbWidth;
        double ratio = usable > 0 ? Math.Clamp((x - thumbWidth / 2) / usable, 0, 1) : 0;

        double value = slider.Minimum + ratio * (slider.Maximum - slider.Minimum);
        var valueRounded = (int)(value + 0.5d);
        TimePositionHoverText.Text = PlayerContainerConverters.ConvertTimeSecondsToString(valueRounded);

        TimePositionHoverPopup.IsOpen = true;
        double popupWidth = TimePositionHoverPopup.Child?.Bounds.Width ?? 0;
        TimePositionHoverPopup.HorizontalOffset = e.GetPosition(slider).X - popupWidth / 2;
    }

    private void TimePositionSlider_PointerExited(object? sender, PointerEventArgs e)
    {
        TimePositionHoverPopup.IsOpen = false;
    }

    private void TimePositionSlider_PointerCaptureLost(object? sender, PointerCaptureLostEventArgs e)
    {
        TimePositionHoverPopup.IsOpen = false;
        ViewModel.SliderIsDragging = false;
    }

    private void TimePositionSlider_PointerPressed(object? sender, PointerPressedEventArgs e) => ViewModel.SliderIsDragging = true;

    private void TimePositionSlider_PointerReleased(object? sender, PointerReleasedEventArgs e) => ViewModel.SliderIsDragging = false;
}