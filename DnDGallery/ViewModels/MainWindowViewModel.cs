using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Platform.Storage;
using DnDGallery.Models;
using DnDGallery.Views;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Input;

namespace DnDGallery.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private Window _mainWindow;
        private Window _demonstrationWindow;

        private PanelSet _panelSet;
        public PanelSet PanelSet
        {
            get { return _panelSet; }
            set { SetProperty(ref _panelSet, value);}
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
        

        private ObservableCollection<Bitmap> _imageList;
        public ObservableCollection<Bitmap> ImageList
        {
            get { return _imageList; }
            set { SetProperty(ref _imageList, value); }
        }

        private Bitmap _selectedImage;
        public Bitmap? SelectedImage
        {
            get { return _selectedImage; }
            set { SetProperty(ref _selectedImage, value); }
        }


        public MainWindowViewModel()
        {
            ImageList = new ObservableCollection<Bitmap>();
            PanelSet = new PanelSet();
            PanelSet.CentralPanel.ImageAddedEvent += ImageAddedEvent;
            PanelSet.TLPanel.ImageAddedEvent += ImageAddedEvent;
            PanelSet.TRPanel.ImageAddedEvent += ImageAddedEvent;
            PanelSet.BLPanel.ImageAddedEvent += ImageAddedEvent;
            PanelSet.BRPanel.ImageAddedEvent += ImageAddedEvent;

            WebToggleChecked = false;
            WebUrl = string.Empty;

            //_mainWindow = ((IClassicDesktopStyleApplicationLifetime)Application.Current.ApplicationLifetime).MainWindow;

            _demonstrationWindow = new DemonstrationView
            {
                DataContext = new DemonstrationViewModel(PanelSet)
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

                PanelSet.CentralPanel.AddSingleImage(newImage);
                PanelSet.CentralPanel.FullScreen = true;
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

            if (files.Count >= 1)
            {
                foreach (var file in files)
                {
                    Bitmap newImage = new Bitmap(file.TryGetLocalPath());
                    ImageList.Insert(0, newImage);
                }
            }
            Log = $"Добавлено {files.Count} изображений";
        }
        public async Task CopyFromWeb()
        {
            using var httpClient = new HttpClient();
            try
            {
                var response = await httpClient.GetAsync(WebUrl);
                response.EnsureSuccessStatusCode();
                var data = await response.Content.ReadAsByteArrayAsync();
                Bitmap newImage = new Bitmap(new MemoryStream(data));
                ImageList.Insert(0, newImage);
                Log = "Загружено изображение из сети";
            }
            catch (HttpRequestException ex)
            {
                Log = $"При попытке загрузить изображение произошла ошибка: {ex.Message}";
            }

            WebToggleChecked = false;
            WebUrl = String.Empty;
        }
        public void DeleteImage()
        {
            if (SelectedImage != null)
            {
                ImageList.Remove(SelectedImage);
                Log = "Изображение удалено";
            }
        }
        public void DeleteAllImages()
        {
            ImageList.Clear();
            Log = "Библиотека изображений очищена";
            
        }

        public void DemonstrationWindowFullScreen(bool state)
        {
            if (!_demonstrationWindow.IsVisible)
            {
                _demonstrationWindow = new DemonstrationView
                {
                    DataContext = new DemonstrationViewModel(PanelSet)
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
