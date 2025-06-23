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
using MsBox.Avalonia.Enums;
using MsBox.Avalonia;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Avalonia.Controls.Shapes;
using System.Linq;
using System.Text.Json;
using MsBox.Avalonia.Models;
using Path = System.IO.Path;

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
            SelectedPanelSet = new PanelSet("Сцена 1", ImageAddedToPanel, ImageDeletedFromPanel);
            SelectedPanelSet.IsActive = true;
            SelectedPanelSet.DeletePanelSetEvent += DeleteSceneContextMenu;
            Scenes = new ObservableCollection<PanelSet> { SelectedPanelSet };
            _scenesCount = 1;

            DemPanelSet = SelectedPanelSet;

            WebToggleChecked = false;
            WebUrl = string.Empty;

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

                DemPanelSet.Panels[0].AddSingleImage(newImage);
                DemPanelSet.Panels[0].FullScreen = true;

                Log = "Добро пожаловать в Dungeon Gallery!";

            }
            catch (Exception ex) 
            {
                Log = ex.Message;
            }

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
        public async void AboutCommand()
        {
            if (_mainWindow == null) _mainWindow = ((IClassicDesktopStyleApplicationLifetime)Application.Current.ApplicationLifetime).MainWindow;
            var aboutDialog = MessageBoxManager.GetMessageBoxStandard(
                    "О программе",
                    "© Демиденко Н.О. (MinaSpero), 2025\n\n" +
                    "По вопросам и предложениям писать в Telegram: @Mina_Spero\n\n" +
                    "Telegram-канал с новостями разработки: https://t.me/minaspero_devlog",
                    ButtonEnum.Ok,
                    Icon.None);
            await aboutDialog.ShowWindowDialogAsync(_mainWindow);
        }

        // Работа с изображениями
        public async Task OpenImages()
        {
            if (_mainWindow == null) _mainWindow = ((IClassicDesktopStyleApplicationLifetime)Application.Current.ApplicationLifetime).MainWindow;

            var files = await _mainWindow.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Открыть изображения",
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
                    bool res = newImageItem(newImage, i, file.TryGetLocalPath());
                    if (res) i++;
                }
                catch (Exception ex) { error++; }
            }
            Log = $"Добавлено изображений: {i}.";
            if (error != 0) Log += $"Не удалось открыть файлов: {error}.";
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
                    bool res = newImageItem(newImage, i, item);
                    if (res) i++;
                }
                catch (Exception ex) { error++; }
            }
            Log = $"Вставлено изображений: {i}.";
            if (error != 0) Log += $"Не удалось открыть файлов: {error}.";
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
                    bool res = newImageItem(newImage, 0, WebUrl);
                    if (res) Log = "Загружено изображение из сети.";
                    else Log = "Изображение уже было загружено.";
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
                WebUrl = System.String.Empty;
            }
        }
        
        public void DeleteImage(object sender, EventArgs e)
        {
            ImageItem item = (ImageItem)sender;
            if (item != null)
            {
                bool imageUses = false;
                foreach (var scene in Scenes)
                {
                    imageUses = imageUses || scene.IsImageUsed(item.Image);
                }
                if (!imageUses)
                {
                    item.Dispose();
                    ImageList.Remove(item);
                    Log = "Изображение удалено.";
                }
                else Log = "Изображение не может быть удалено, потому что используется в сцене.";
            }
        }
        public async Task DeleteAllImages()
        {
            if (_mainWindow == null) _mainWindow = ((IClassicDesktopStyleApplicationLifetime)Application.Current.ApplicationLifetime).MainWindow;
            var box = MessageBoxManager.GetMessageBoxCustom(
                new MsBox.Avalonia.Dto.MessageBoxCustomParams
                {
                    ButtonDefinitions = new List<ButtonDefinition>
                    {
                        new ButtonDefinition { Name = "Да", },
                        new ButtonDefinition { Name = "Нет", }
                    },
                    ContentTitle = "Удаление всех изображений из галереи",
                    ContentMessage = "Вы уверены, что хотите удалить все изображения из галереи?",
                    Icon = Icon.Question,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen,
                    SizeToContent = SizeToContent.WidthAndHeight,
                });
            var result = await box.ShowWindowDialogAsync(_mainWindow);
            if (result == "Да")
            {
                int imageUsesCount = 0;
                List<ImageItem> imagesToDelete = new List<ImageItem>();
                foreach (var image in ImageList)
                {
                    if (!image.IsUsed) imagesToDelete.Add(image);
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
            
        }
        public void ImageToTheLeft()
        {
            int curImageIndex = ImageList.IndexOf(SelectedImage);
            if (curImageIndex > 0)
            {
                ImageList.Move(curImageIndex, curImageIndex - 1);
                SelectedImage = ImageList[curImageIndex - 1];
            }
            
        }

        public void ImageToTheRight()
        {
            int curImageIndex = ImageList.IndexOf(SelectedImage);
            if (curImageIndex > -1 && curImageIndex < ImageList.Count - 1)
            {
                ImageList.Move(curImageIndex, curImageIndex + 1);
                SelectedImage = ImageList[curImageIndex + 1];
            }
        }

        // Работа со сценами
        public void AddScene()
        {
            _scenesCount++;
            string name = $"Сцена {_scenesCount}";
            PanelSet newScene = new PanelSet(name, ImageAddedToPanel, ImageDeletedFromPanel);
            newScene.DeletePanelSetEvent += DeleteSceneContextMenu;
            Scenes.Add(newScene);
        }
        public void DeleteScene()
        {
            if (Scenes.Count > 1)
            {
                Scenes.Remove(SelectedPanelSet);
                checkAllUsedImages();
            }
        }
        public void DeleteSceneContextMenu(object sender, EventArgs e)
        {
            DeleteScene();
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
        public async Task OpenScene()
        {

            if (_mainWindow == null) _mainWindow = ((IClassicDesktopStyleApplicationLifetime)Application.Current.ApplicationLifetime).MainWindow;

            FilePickerFileType type = new FilePickerFileType("json")
            {
                Patterns = new[] { "*.json" },
            };
            var files = await _mainWindow.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Открыть сцену",
                AllowMultiple = true,
                FileTypeFilter = [type]
            });

            int imgOpened = 0;
            int imgOpenError = 0;
            int imgLoaded = 0;
            int imgLoadError = 0;
            int sceneOpened = 0;

            foreach (var file in files)
            {
                try
                {
                    SaveItem? saveItem;
                    using (FileStream fs = new FileStream(file.TryGetLocalPath(), FileMode.OpenOrCreate))
                    {
                        saveItem = await JsonSerializer.DeserializeAsync<SaveItem>(fs);
                    }

                    if (saveItem != null && saveItem.Name != null && saveItem.PanelPaths != null)
                    {
                        PanelSet newScene = new PanelSet(saveItem.Name, ImageAddedToPanel, ImageDeletedFromPanel);
                        newScene.DeletePanelSetEvent += DeleteSceneContextMenu;
                        Scenes.Add(newScene);

                        for (int i = 0; i < 5; i++)
                        {
                            if (saveItem.PanelPaths[i] == "") continue;
                            bool imageIsNew = false;
                            if (SaveHelper.PathIsUri(saveItem.PanelPaths[i]))
                            {
                                using var httpClient = new HttpClient();
                                try
                                {
                                    var response = await httpClient.GetAsync(saveItem.PanelPaths[i]);
                                    response.EnsureSuccessStatusCode();
                                    var data = await response.Content.ReadAsByteArrayAsync();
                                    Bitmap newImage = new Bitmap(new MemoryStream(data));
                                    imageIsNew = newImageItem(newImage, 0, saveItem.PanelPaths[i]);
                                    imgLoaded++;
                                }
                                catch (Exception ex) { imgLoadError++; continue; }
                            }
                            else
                            {
                                string path = saveItem.PanelPaths[i];
                                if (!File.Exists(path))
                                {
                                    path = Path.Combine(Path.GetDirectoryName(file.TryGetLocalPath()), Path.GetFileName(saveItem.PanelPaths[i]));
                                    if (!File.Exists(path))
                                    {
                                        imgOpenError++;
                                        continue;
                                    }
                                }
                                try
                                {
                                    Bitmap newImage = new Bitmap(path);
                                    imageIsNew = imageIsNew = newImageItem(newImage, 0, path);
                                    imgOpened++;
                                }
                                catch (Exception ex) { imgOpenError++; continue; }
                            }
                            if (imageIsNew) { newScene.Panels[i].AddSingleImage(ImageList[0]); }
                            else { newScene.Panels[i].AddSingleImage(SelectedImage); }
                        }
                    }
                    else continue;
                }
                catch (Exception ex) 
                { 
                    continue; 
                }

                sceneOpened++;
            }

            if (files.Count > 0)
            {
                if (imgOpenError == 0 && imgOpenError == 0)
                {
                    Log = $"{sceneOpened} сцен было успешно открыто. {imgOpened + imgLoaded} изображений добавлено.";
                }
                else
                {
                    string loadError = "";
                    if (imgLoadError > 0)
                        loadError = $"\n\n{imgLoadError} изображений из сети не удалось загрузить.";

                    string openError = "";
                    if (imgOpenError > 0)
                        openError = $"\n\n{imgOpenError} изображений не удалось открыть. Возможно, изображения были перемещены или удалены.\n\nЧтобы восстановить сцену, разместите изображения в одной папке с файлом сохранения сцены, после чего попробуйте открыть сцену снова.";

                    if (_mainWindow == null)  _mainWindow = ((IClassicDesktopStyleApplicationLifetime)Application.Current.ApplicationLifetime).MainWindow;
                    var success = MessageBoxManager.GetMessageBoxStandard(
                            "Открытие сцен завершено",
                            $"{sceneOpened} сцен было открыто.\n{imgOpened} изображений было открыто.\n{imgLoaded} изображений было загружено из сети." + loadError + openError,
                            ButtonEnum.Ok,
                            Icon.Success);
                    await success.ShowWindowDialogAsync(_mainWindow);
                }
            }

        }


        // События
        public void ImageAddedToPanel(object sender, EventArgs e)
        {
            SelectedImage = null;
            checkAllUsedImages();
        }

        public void ImageDeletedFromPanel(object sender, EventArgs e)
        {
            checkAllUsedImages();
        }

        private bool newImageItem(Bitmap bitmap, int index, string path)
        {
            foreach (var imageItem in ImageList)
            {
                if (imageItem.Path == path)
                {
                    SelectedImage = imageItem;
                    return false;
                }
            }

            ImageItem newImageItem = new ImageItem(bitmap);
            newImageItem.Path = path;
            newImageItem.DeleteImageEvent += DeleteImage;
            ImageList.Insert(index, newImageItem);
            return true;
        }
    
        private void checkAllUsedImages()
        {
            foreach (var image in ImageList)
            {
                bool imageUses = false;
                foreach (var scene in Scenes)
                {
                    imageUses = imageUses || scene.IsImageUsed(image.Image);
                }
                image.IsUsed = imageUses;
            }
        }
    }
}
