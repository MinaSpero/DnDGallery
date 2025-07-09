using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using DnDGallery.ViewModels;

namespace DnDGallery;

public partial class DemonstrationView : Window
{
    public DemonstrationView()
    {
        InitializeComponent();

        /*this.Closing += (_, e) =>
        {
            // Условие, при котором закрытие запрещено
            e.Cancel = true;
        };*/
    }


void Image_PointerWheelChanged(object sender, PointerWheelEventArgs args)
    {
        var position = args.GetPosition((Image)sender);

        DemonstrationViewModel vm = (DemonstrationViewModel)DataContext;
        vm.ZoomImage(args.Delta.Y, position.X, position.Y, (sender as Image).Bounds.Width, (sender as Image).Bounds.Height);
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
            vm.MoveImage(delta.X, delta.Y, (sender as Image).Bounds.Width, (sender as Image).Bounds.Height);
        }
    }
}