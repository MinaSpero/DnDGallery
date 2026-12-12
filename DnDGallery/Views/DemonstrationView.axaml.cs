using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using DungeonGallery.Models;
using DungeonGallery.ViewModels;

namespace DungeonGallery;

public partial class DemonstrationView : Window
{
    public DemonstrationView()
    {
        InitializeComponent();
    }


    void Image_PointerWheelChanged(object sender, PointerWheelEventArgs args)
    {
        var position = args.GetPosition((Image)sender);

        DemonstrationViewModel vm = (DemonstrationViewModel)DataContext;
        vm.ZoomImage(args.Delta.Y, position.X, position.Y, (sender as Image).Bounds.Width, (sender as Image).Bounds.Height, (PanelItem)(sender as Image).DataContext);
    }

    private Point? _lastPointerPosition;

    private void Image_PointerPressed(object sender, PointerPressedEventArgs e)
    {
        _lastPointerPosition = e.GetPosition((Image)sender);
    }

    private void Image_PointerReleased(object sender, PointerReleasedEventArgs e)
    {
        _lastPointerPosition = null;
    }

    private void Image_PointerMoved(object sender, PointerEventArgs e)
    {
        if (_lastPointerPosition.HasValue && e.GetCurrentPoint((Image)sender).Properties.IsLeftButtonPressed)
        {
            var currentPosition = e.GetPosition((Image)sender);
            var delta = currentPosition - _lastPointerPosition.Value;
            _lastPointerPosition = currentPosition;

            DemonstrationViewModel vm = (DemonstrationViewModel)DataContext;
            vm.MoveImage(delta.X, delta.Y, (sender as Image).Bounds.Width, (sender as Image).Bounds.Height, (PanelItem)(sender as Image).DataContext);
        }
    }

    private void Grid_SizeChanged(object? sender, SizeChangedEventArgs e)
    {
        var newSize = e.NewSize;
        DemonstrationViewModel vm = (DemonstrationViewModel)DataContext;
        vm.ContainerWidth = newSize.Width;
        vm.ContainerHeight = newSize.Height;
        vm.RefreshSize();
    }

    private void Image_SizeChanged(object? sender, SizeChangedEventArgs e)
    {
        if (sender is not Image image ||
            image.DataContext is not PanelItem panel)
            return;

        panel.DemBoundsWidth = image.Bounds.Width;
        panel.DemBoundsHeight = image.Bounds.Height;

        panel.UpdateViewport();
    }
}