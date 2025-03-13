using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using DnDGallery.Models;
using DnDGallery.Views;
using DungeonGallery.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace DnDGallery.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private Window _mainWindow;
        private Window _demonstrationWindow;
        private int _scenesCount;

        private PanelSet _demPanelSet;
        public PanelSet DemPanelSet
        {
            get { return _demPanelSet; }
            set { SetProperty(ref _demPanelSet, value);}
        }


        private string _log;
        public string Log
        {
            get { return _log; } 
            set { SetProperty(ref _log, value); }
        }

        private bool _webToggleChecked;
        public bool WebToggleChecked
        {
            get { return _webToggleChecked; }
            set { SetProperty(ref _webToggleChecked, value); }
        }

        private string _webUrl;
        public string WebUrl
        {
            get { return _webUrl; }
            set { SetProperty(ref _webUrl, value); }
        }

        private ObservableCollection<PanelSet> _scenes;
        public ObservableCollection<PanelSet> Scenes
        {
            get { return _scenes; }
            set { SetProperty(ref _scenes, value); }
        }

        private PanelSet _selectedPanelSet;
        public PanelSet SelectedPanelSet
        {
            get { return _selectedPanelSet; }
            set { SetProperty(ref _selectedPanelSet, value); }
        }
        private bool _renameToggleChecked;
        public bool RenameToggleChecked
        {
            get { return _renameToggleChecked; }
            set { SetProperty(ref _renameToggleChecked, value); }
        }
        private string _newName;
        public string NewName
        {
            get { return _newName; }
            set { SetProperty(ref _newName, value); }
        }


        private ObservableCollection<ImageItem> _imageList;
        public ObservableCollection<ImageItem> ImageList
        {
            get { return _imageList; }
            set { SetProperty(ref _imageList, value); }
        }

        private ImageItem _selectedImage;
        public ImageItem? SelectedImage
        {
            get { return _selectedImage; }
            set { SetProperty(ref _selectedImage, value); }
        }



        public MainWindowViewModel()
        {
            ImageList = new ObservableCollection<ImageItem>();
            SelectedPanelSet = new PanelSet("Сцена 1", ImageAddedEvent);
            SelectedPanelSet.IsActive = true;
            Scenes = new ObservableCollection<PanelSet> { SelectedPanelSet };
            _scenesCount = 1;

            DemPanelSet = SelectedPanelSet;

            WebToggleChecked = false;
            WebUrl = string.Empty;
            RenameToggleChecked = false;

            _demonstrationWindow = new DemonstrationView
            {
                DataContext = new DemonstrationViewModel(DemPanelSet)
            };
            _demonstrationWindow.Show();

            Log = "";

            DemoScript();

        }

        public void DemoScript()
        {
            try
            {
                Bitmap newImage = new Bitmap("DG demo.png");
                //ImageList.Insert(0, newImage);

                DemPanelSet.CCPanel.AddSingleImage(newImage);
                DemPanelSet.CCPanel.FullScreen = true;
                Log = "Добро пожаловать в Dungeon Gallery!";

            }
            catch (Exception ex) 
            {
                Log = ex.Message;
            }

        }

        public async Task OpenImages()
        {
            if (_mainWindow == null) _mainWindow = ((IClassicDesktopStyleApplicationLifetime)Application.Current.ApplicationLifetime).MainWindow;

            var files = await _mainWindow.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Добавить изображения",
                AllowMultiple = true,
                FileTypeFilter = [FilePickerFileTypes.ImageAll]
            });

            int error = 0;
            int i = 0;
            foreach (var file in files)
            {
                try
                {
                    Bitmap newImage = new Bitmap(file.TryGetLocalPath());
                    ImageItem newImageItem = new ImageItem(newImage);
                    ImageList.Insert(i, newImageItem);
                    i++;
                }
                catch (Exception ex) { error++; }
            }
            Log = $"Добавлено {i} изображений.";
            if (error != 0) Log += $" {error} файлов не получилось открыть.";
        }
        public void DragImages(IEnumerable<string> items)
        {
            int error = 0;
            int i = 0;
            foreach (var item in items)
            {
                try
                {
                    Bitmap newImage = new Bitmap(item);
                    ImageItem newImageItem = new ImageItem(newImage);
                    ImageList.Insert(i, newImageItem);
                    i++;
                }
                catch (Exception ex) { error++; }
            }
            Log = $"Вставлено {i} изображений.";
            if (error != 0) Log += $" {error} файлов не получилось открыть.";
        }
        public async Task CopyFromWeb()
        {
            if (WebUrl != "")
            {
                using var httpClient = new HttpClient();
                try
                {
                    var response = await httpClient.GetAsync(WebUrl);
                    response.EnsureSuccessStatusCode();
                    var data = await response.Content.ReadAsByteArrayAsync();
                    Bitmap newImage = new Bitmap(new MemoryStream(data));
                    ImageItem newImageItem = new ImageItem(newImage);
                    ImageList.Insert(0, newImageItem);
                    Log = "Загружено изображение из сети.";
                }
                catch (HttpRequestException ex)
                {
                    Log = $"При подключении произошла ошибка: {ex.Message}";
                }
                catch (Exception ex)
                {
                    Log = $"При попытке загрузить изображение произошла ошибка. Возможно, вставленная строка не является адресом изображения.";
                }

                WebToggleChecked = false;
                WebUrl = String.Empty;
            }
        }
        
        public void DeleteImage()
        {
            if (SelectedImage != null)
            {
                bool imageUses = false;
                foreach (var scene in Scenes)
                {
                    imageUses = imageUses || scene.IsImageUses(SelectedImage.Image);
                }
                if (!imageUses)
                {
                    SelectedImage.Dispose();
                    ImageList.Remove(SelectedImage);
                    Log = "Изображение удалено.";
                }
                else Log = "Изображение не может быть удалено, потому что используется в сцене.";


            }
        }
        public void DeleteAllImages()
        {
            int imageUsesCount = 0;
            List<ImageItem> imagesToDelete = new List<ImageItem>();
            foreach (var image in ImageList)
            {
                bool imageUses = false;
                foreach (var scene in Scenes)
                {
                    imageUses = imageUses || scene.IsImageUses(image.Image);
                }
                if (!imageUses)
                {
                    imagesToDelete.Add(image);
                }
                else imageUsesCount++;
            }

            foreach (var image in imagesToDelete)
            {
                image.Dispose();
                ImageList.Remove(image);
            }
            Log = "Библиотека изображений очищена.";
            if (imageUsesCount > 0) Log += $" {imageUsesCount} изображений не могут быть удалены, потому что используются в сцене.";
            
        }


        public void AddScene()
        {
            _scenesCount++;
            string name = $"Сцена {_scenesCount}";
            Scenes.Add(new PanelSet(name, ImageAddedEvent));
        }

        public void DeleteScene()
        {
            if (Scenes.Count > 1)
                Scenes.Remove(SelectedPanelSet);
        }

        public void StartRenameScene()
        {
            NewName = SelectedPanelSet.Name;
        }
        public void RenameScene()
        {
            SelectedPanelSet.Name = NewName;
            RenameToggleChecked = false;
        }

        public void PlayScene()
        {
            foreach (var scene in Scenes)
            {
                scene.IsActive = false;
            }
            SelectedPanelSet.IsActive = true;
            DemPanelSet = SelectedPanelSet;
            _demonstrationWindow.DataContext = new DemonstrationViewModel(DemPanelSet);
        }

        public void ClearScene()
        {
            SelectedPanelSet.ClearSet();
        }

        public void DemonstrationWindowFullScreen(bool state)
        {
            if (!_demonstrationWindow.IsVisible)
            {
                _demonstrationWindow = new DemonstrationView
                {
                    DataContext = new DemonstrationViewModel(DemPanelSet)
                };
                _demonstrationWindow.Show();
            }

            if (state) _demonstrationWindow.WindowState = WindowState.FullScreen;
            else _demonstrationWindow.WindowState = WindowState.Normal;
        }


        public void ImageAddedEvent(object sender, EventArgs e)
        {
            SelectedImage = null;
        }
    }
}
