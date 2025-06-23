using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.VisualTree;
using DnDGallery.Models;
using DnDGallery.ViewModels;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace DnDGallery.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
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
                // Получи доступ к списку SelectedPanelSet.Panels
                MainWindowViewModel vm = (MainWindowViewModel)DataContext;

                var panels = vm.SelectedPanelSet.Panels;

                int i1 = panels.IndexOf(sourcePanel);
                int i2 = panels.IndexOf(targetPanel);

                if (i1 >= 0 && i2 >= 0)
                {
                    // Поменять местами
                    (panels[i1], panels[i2]) = (panels[i2], panels[i1]);
                }
                
            }
        }

    }
}