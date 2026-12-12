using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using DungeonGallery.Models;
using DungeonGallery.ViewModels;
using System;
using System.Diagnostics;
using System.Linq;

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
                panel.ContainerHeight = image.Bounds.Height;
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

        private object? draggedData;

        private async void OnDragStartPanel(object? sender, PointerPressedEventArgs e)
        {
            if (sender is Border border && border.DataContext is PanelItem panel)
            {
                draggedData = panel;
                var data = new DataObject();
                data.Set("panelItem", draggedData);
                await DragDrop.DoDragDrop(e, data, DragDropEffects.Move);
            }
        }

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

            var position = args.GetPosition(image);

            double sourceWidth = image.Source.Size.Width;
            double sourceHeight = image.Source.Size.Height;

            if (sourceWidth <= 0 || sourceHeight <= 0)
                return;

            // 1. Вычисляем точку на исходном изображении
            double mainScale = Math.Min(
                image.Bounds.Width / sourceWidth,
                image.Bounds.Height / sourceHeight);

            double mainWidth = sourceWidth * mainScale;
            double mainHeight = sourceHeight * mainScale;

            double mainOffsetX = (image.Bounds.Width - mainWidth) / 2;
            double mainOffsetY = (image.Bounds.Height - mainHeight) / 2;

            double relativeX = (position.X - mainOffsetX) / mainWidth;
            double relativeY = (position.Y - mainOffsetY) / mainHeight;

            if (relativeX < 0 || relativeY < 0 ||
                relativeX > 1 || relativeY > 1)
                return;

            // 2. Получаем панель демонстрационного окна
            var vm = (MainWindowViewModel)DataContext;
            var demVM = (DemonstrationViewModel)vm.DemonstrationWindow.DataContext;

            int i = demVM.PanelSet.Panels.IndexOf(panel);
            if (i < 0)
                return;

            var demoPanel = demVM.PanelSet.Panels[i];

            demoPanel.MainBoundsWidth = image.Bounds.Width;
            demoPanel.MainBoundsHeight = image.Bounds.Height;

            // 3. Рассчитываем размеры изображения в демонстрационном Image
            double demoScale = Math.Min(
                demoPanel.DemBoundsWidth / sourceWidth,
                demoPanel.DemBoundsHeight / sourceHeight);

            double demoWidth = sourceWidth * demoScale;
            double demoHeight = sourceHeight * demoScale;

            // Поля Stretch="Uniform"
            double demoPaddingX = (demoPanel.DemBoundsWidth - demoWidth) / 2;
            double demoPaddingY = (demoPanel.DemBoundsHeight - demoHeight) / 2;

            // 4. Переводим точку в координаты демонстрационного Image
            double targetX = demoPaddingX + relativeX * demoWidth;
            double targetY = demoPaddingY + relativeY * demoHeight;

            // 5. Масштабируем относительно найденной точки
            demVM.ZoomImage(
                args.Delta.Y,
                targetX,
                targetY,
                demoPanel.DemBoundsWidth,
                demoPanel.DemBoundsHeight,
                demoPanel);
        }

        private void Image_SizeChanged(object? sender, SizeChangedEventArgs e)
        {
            if (sender is not Image image || image.DataContext is not PanelItem panel)
                return;

            var vm = (MainWindowViewModel)DataContext;
            var demVM = (DemonstrationViewModel) vm.DemonstrationWindow.DataContext;

            int i = demVM.PanelSet.Panels.IndexOf(panel);

            var grid = image.Parent as Grid;
            var canvas = grid?.Children.OfType<Canvas>().FirstOrDefault();
            var imagePosition = image.TranslatePoint(new Point(0, 0), canvas);

            panel.MainBoundsWidth = image.Bounds.Width;
            panel.MainBoundsHeight = image.Bounds.Height;
            panel.MainImagePositionX = imagePosition?.X ?? 0;
            panel.MainImagePositionY = imagePosition?.Y ?? 0;

            panel.UpdateViewport();
        }

        private void Grid_SizeChanged(object? sender, SizeChangedEventArgs e)
        {
            if (sender is not Grid grid)
                return;

            var image = grid.Children.OfType<Image>().FirstOrDefault();
            var canvas = grid.Children.OfType<Canvas>().FirstOrDefault();

            if (image?.DataContext is not PanelItem panel || canvas == null)
                return;

            var imagePosition = image.TranslatePoint(new Point(0, 0), canvas);

            panel.MainBoundsWidth = image.Bounds.Width;
            panel.MainBoundsHeight = image.Bounds.Height;
            panel.MainImagePositionX = imagePosition?.X ?? 0;
            panel.MainImagePositionY = imagePosition?.Y ?? 0;

            panel.UpdateViewport();
        }
    }
}