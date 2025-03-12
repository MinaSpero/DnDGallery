using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media.Imaging;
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
            AddHandler(DragDrop.DropEvent, OnDrop);
            AddHandler(DragDrop.DragOverEvent, DragOver);
        }

        async void OnDrop(object? sender, DragEventArgs e)
        {
            //e.DragEffects = e.DragEffects & (DragDropEffects.Copy);
            var items = e.Data.GetFileNames();
            if (items != null)
            {
                MainWindowViewModel vm = (MainWindowViewModel)DataContext;
                //Trace.WriteLine($"Dropped {items.FirstOrDefault()}");

                vm.DragImages(items);
            }
        }

        void DragOver(object? sender, DragEventArgs e)
        {
            if (e.Data.Contains(DataFormats.Files))
            {
                e.DragEffects = DragDropEffects.Copy;
            }
            else
            {
                e.DragEffects = DragDropEffects.None;
            }
        }

    }
}