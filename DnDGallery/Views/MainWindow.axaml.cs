using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using DungeonGallery.Models;
using DungeonGallery.ViewModels;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Avalonia.Input.Platform;
using Avalonia.Media.Imaging;

namespace DungeonGallery.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        protected override void OnOpened(EventArgs e)
        {
            base.OnOpened(e);
            MainWindowViewModel vm = (MainWindowViewModel)DataContext;
            if (vm.DGMainWindow == null) vm.DGMainWindow = this;

            foreach (var image in this.GetVisualDescendants().OfType<Image>())
            {
                if (image.DataContext is not PanelItem panel)
                    continue;

                panel.MainBoundsWidth = image.Bounds.Width;
                panel.MainBoundsHeight = image.Bounds.Height;
            }
        }

        private async void Window_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Key != Key.V ||
                !e.KeyModifiers.HasFlag(KeyModifiers.Control))
                return;

            var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;
            if (clipboard == null)
                return;

            // вывод форматов
            var formats = await clipboard.GetFormatsAsync();
            foreach (var format in formats)
                Debug.WriteLine($"Format: {format}");

            var data = await clipboard.GetDataAsync("PNG");

            if (data is not byte[] bytes)
                return;

            using var stream = new MemoryStream(bytes);


            if (DataContext is MainWindowViewModel vm)
            {
                vm.AddPastedImage(new Bitmap(stream));
                e.Handled = true;
            }

        }

        // Drag & Drop файлов
        async void OnDropFiles(object? sender, DragEventArgs e)
        {
            var items = e.Data.GetFileNames();
            if (items != null)
            {
                MainWindowViewModel vm = (MainWindowViewModel)DataContext;
                vm.DragImages(items);
            }
        }


        void OnDragOverFiles(object? sender, DragEventArgs e)
        {
            if (sender is ListBox && e.Data.Contains(DataFormats.Files))
            {
                e.DragEffects = DragDropEffects.Copy;
            }
            else
            {
                e.DragEffects = DragDropEffects.None;
            }
        }

        // Drag & Drop панелей

        private void OnDragOverPanel(object? sender, DragEventArgs e)
        {
            if (e.Data.Contains("panelItem"))
            {
                e.DragEffects = DragDropEffects.Move;
            }
            else
            {
                e.DragEffects = DragDropEffects.None;
            }
        }

        private void OnDropPanel(object? sender, DragEventArgs e)
        {
            if (e.Data.Get("panelItem") is PanelItem sourcePanel &&
                sender is Border border &&
                border.DataContext is PanelItem targetPanel &&
                sourcePanel != targetPanel)
            {
                MainWindowViewModel vm = (MainWindowViewModel)DataContext;
                var panels = vm.SelectedPanelSet.Panels;

                int i1 = panels.IndexOf(sourcePanel);
                int i2 = panels.IndexOf(targetPanel);

                if (i1 >= 0 && i2 >= 0)
                {
                    // Поменять местами
                    (panels[i1], panels[i2]) = (panels[i2], panels[i1]);
                    sourcePanel.MovePanel(i1, i2);
                    targetPanel.MovePanel(i2, i1);

                    UpdateMainBoundsPosition(this.GetVisualDescendants()
                             .OfType<Image>()
                             .FirstOrDefault(x => x.DataContext == sourcePanel));
                    UpdateMainBoundsPosition(this.GetVisualDescendants()
                             .OfType<Image>()
                             .FirstOrDefault(x => x.DataContext == targetPanel));
                }
            }
        }

        private void ListBox_DoubleTapped(object? sender, TappedEventArgs e)
        {
            var source = e.Source;
            if (source is Grid || source is TextBlock)
            {
                MainWindowViewModel vm = (MainWindowViewModel)DataContext;
                vm.PlayScene();
            }
        }

        // Смещение зуммированного изображения в точку
        private Point _pointerStartPosition;
        private PanelItem? _pressedPanel;
        private bool _isDragging;

        private const double DragThreshold = 5;

        private void OnPanelPointerPressed(object? sender, PointerPressedEventArgs args)
        {
            if (sender is not Border border ||
                border.DataContext is not PanelItem panel)
                return;

            if (!args.GetCurrentPoint(border).Properties.IsLeftButtonPressed)
                return;

            var image = border.GetVisualDescendants()
                              .OfType<Image>()
                              .FirstOrDefault();

            if (image?.Source == null)
                return;


            _pressedPanel = panel;
            _pointerStartPosition = args.GetPosition(image);
            _isDragging = false;
        }

        private async void OnPanelPointerMoved(object? sender, PointerEventArgs args)
        {
            if (_pressedPanel == null || _isDragging)
                return;

            if (!args.GetCurrentPoint(null).Properties.IsLeftButtonPressed)
                return;

            if (sender is not Border border ||
                border.DataContext is not PanelItem panel)
                return;

            if (_pressedPanel != panel)
                return;

            var image = border.GetVisualDescendants()
                              .OfType<Image>()
                              .FirstOrDefault();

            Point currentPosition = args.GetPosition(image);

            double dx = currentPosition.X - _pointerStartPosition.X;
            double dy = currentPosition.Y - _pointerStartPosition.Y;

            if (dx * dx + dy * dy < DragThreshold * DragThreshold)
                return;

            _isDragging = true;

            var data = new DataObject();
            data.Set("panelItem", _pressedPanel);

            await DragDrop.DoDragDrop(args, data, DragDropEffects.Move);

            _pressedPanel = null;
            _isDragging = false;
        }

        private void OnPanelPointerReleased(object? sender, PointerReleasedEventArgs e)
        {
            if (_pressedPanel == null)
                return;

            if (!_isDragging)
            {
                if (sender is not Border border ||
                    border.DataContext is not PanelItem panel)
                    return;
                var image = border.GetVisualDescendants()
                              .OfType<Image>()
                              .FirstOrDefault();
                if (image?.Source == null)
                    return;

                var position = e.GetPosition(image);

                // Получаем координаты в демонстрационном изображении
                Point? demoPosition = GetImagePosition(image, panel, position);

                if (demoPosition == null)
                    return;

                // Центрируем Viewport
                panel.CenterViewport(demoPosition.Value.X, demoPosition.Value.Y);

            }

            _pressedPanel = null;
        }

        // Zoom
        void OnPointerWheelChanged(object sender, PointerWheelEventArgs args)
        {
            if (sender is not Border border ||
                border.DataContext is not PanelItem panel)
                return;

            var image = border.GetVisualDescendants()
                              .OfType<Image>()
                              .FirstOrDefault();

            if (image?.Source == null)
                return;

            // Получаем координаты курсора относительно Image
            var position = args.GetPosition(image);

            // Обновляем размеры основного изображения
            panel.MainBoundsWidth = image.Bounds.Width;
            panel.MainBoundsHeight = image.Bounds.Height;

            // Переводим координаты курсора в систему демонстрационного Image
            Point? imagePosition = GetImagePosition(
                image,
                panel,
                position);

            if (imagePosition == null)
                return;

            // Масштабируем относительно точки курсора
            panel.ZoomImage(
                args.Delta.Y,
                imagePosition.Value.X,
                imagePosition.Value.Y,
                panel.DemBoundsWidth,
                panel.DemBoundsHeight);
        }

        private void Image_SizeChanged(object? sender, SizeChangedEventArgs e)
        {
            if (sender is Image image)
                UpdateMainBoundsPosition(image);
        }

        private void Grid_SizeChanged(object? sender, SizeChangedEventArgs e)
        {
            if (sender is not Grid grid)
                return;

            var image = grid.Children.OfType<Image>().FirstOrDefault();

            UpdateMainBoundsPosition(image);
        }

        private Point? GetImagePosition( Image image, PanelItem panel, Point position)
        {
            if (image.Source == null)
                return null;

            double sourceWidth = image.Source.Size.Width;
            double sourceHeight = image.Source.Size.Height;

            if (sourceWidth <= 0 || sourceHeight <= 0)
                return null;

            // Масштаб основного изображения
            double mainScale = Math.Min(
                image.Bounds.Width / sourceWidth,
                image.Bounds.Height / sourceHeight);

            double mainWidth = sourceWidth * mainScale;
            double mainHeight = sourceHeight * mainScale;

            double mainPaddingX = (image.Bounds.Width - mainWidth) / 2;
            double mainPaddingY = (image.Bounds.Height - mainHeight) / 2;

            // Относительные координаты исходного изображения
            double relativeX = (position.X - mainPaddingX) / mainWidth;
            double relativeY = (position.Y - mainPaddingY) / mainHeight;

            if (relativeX < 0 || relativeY < 0 ||
                relativeX > 1 || relativeY > 1)
                return null;

            // Масштаб демонстрационного изображения
            double demoScale = Math.Min(
                panel.DemBoundsWidth / sourceWidth,
                panel.DemBoundsHeight / sourceHeight);

            double demoWidth = sourceWidth * demoScale;
            double demoHeight = sourceHeight * demoScale;

            double demoPaddingX = (panel.DemBoundsWidth - demoWidth) / 2;
            double demoPaddingY = (panel.DemBoundsHeight - demoHeight) / 2;

            return new Point(
                demoPaddingX + relativeX * demoWidth,
                demoPaddingY + relativeY * demoHeight);
        }

        private void UpdateMainBoundsPosition(Image? image)
        {
            if (image == null || image.DataContext is not PanelItem panel)
                return;

            var grid = image.Parent as Grid;
            var canvas = grid?.Children.OfType<Canvas>().FirstOrDefault();

            if (canvas == null)
                return;

            var imagePosition = image.TranslatePoint(new Point(0, 0), canvas);

            panel.MainBoundsWidth = image.Bounds.Width;
            panel.MainBoundsHeight = image.Bounds.Height;

            panel.PositionX = imagePosition?.X ?? 0;
            panel.PositionY = imagePosition?.Y ?? 0;

            panel.UpdateViewport();
        }
    }
}