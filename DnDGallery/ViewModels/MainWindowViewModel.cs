using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using DungeonGallery.Models;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using MsBox.Avalonia.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using Path = System.IO.Path;

namespace DungeonGallery.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private const string _version = "1.3.3 (x86)";
        private const string _logFilePath = "log.txt";
        private const long _maxLogSize = 1 * 1024 * 1024;

        public Window DGMainWindow;

        public Window DemonstrationWindow;
        private bool _demWindowFullScreen;
        public bool DemWindowFullScreen
        {
            get { return _demWindowFullScreen; }
            set 
            { 
                SetProperty(ref _demWindowFullScreen, value);
                if (!DemonstrationWindow.IsVisible)
                {
                    DemonstrationWindow = new DemonstrationView
                    {
                        DataContext = new DemonstrationViewModel(DemPanelSet, BgModel)
                    };
                    DemonstrationWindow.Show();
                    DemWindowFullScreen = false;
                }
                else
                {
                    if (value) DemonstrationWindow.WindowState = WindowState.FullScreen;
                    else DemonstrationWindow.WindowState = WindowState.Normal;
                }
            }
        }

        private int _scenesCount;

        private PanelSet _demPanelSet;
        public PanelSet DemPanelSet
        {
            get { return _demPanelSet; }
            set { SetProperty(ref _demPanelSet, value); checkAllUsedImages(); }
        }


        private string _log;
        public string Log
        {
            get { return _log; } 
            set { SetProperty(ref _log, value); }
        }

        // Галерея изображений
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

        // Сцены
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
            set 
            { 
                SetProperty(ref _selectedPanelSet, value);
                if (DemonstrationWindow != null)
                {
                    SelectedPanelSet.RefreshSetSizes(
                        ((DemonstrationViewModel)DemonstrationWindow.DataContext).ContainerWidth, 
                        ((DemonstrationViewModel)DemonstrationWindow.DataContext).ContainerHeight
                        );
                }

            }
        }

        // Фоны
        private BackgroundModel _bgModel;
        public BackgroundModel BgModel
        {
            get { return _bgModel; }
            set { SetProperty(ref _bgModel, value); }
        }

        public MainWindowViewModel()
        {
            // подготовка логгера
            if (File.Exists(_logFilePath))
            {
                var fileInfo = new FileInfo(_logFilePath);
                if (fileInfo.Length > _maxLogSize)
                {
                    File.WriteAllText(_logFilePath, string.Empty); // Очистка файла
                }
            }

            BgModel = new BackgroundModel();
            ImageList = new ObservableCollection<ImageItem>();
            Scenes = new ObservableCollection<PanelSet>();
            _scenesCount = 0;

            WebToggleChecked = false;
            WebUrl = string.Empty;
            Log = "";


            
            DemPanelSet = new PanelSet("Стартовая сцена", ImageAddedToPanel, ImageDeletedFromPanel);
            DemonstrationWindow = new DemonstrationView
            {
                DataContext = new DemonstrationViewModel(DemPanelSet, BgModel)
            };
            DemonstrationWindow.Show();
            DemWindowFullScreen = false;


            AddScene();
            SelectedPanelSet = Scenes[0];

            DemoScript();

        }

        public void DemoScript()
        {
            try
            {
                Bitmap newImage = new Bitmap("DG demo.png");

                DemPanelSet.Panels[0].AddSingleImage(newImage, "DG demo");
                DemPanelSet.Panels[0].FullScreen = true;

                Log = "Добро пожаловать в Dungeon Gallery!";

            }
            catch (Exception ex) 
            {
                Log = ex.Message;
                writeToLogFile(ex.Message);
            }

        }

        public async void AboutCommand()
        {
            var aboutDialog = MessageBoxManager.GetMessageBoxCustom(
                new MsBox.Avalonia.Dto.MessageBoxCustomParams
                {
                    ButtonDefinitions = new List<ButtonDefinition>
                    {
                        new ButtonDefinition { Name = "Закрыть", }
                    },
                    ContentTitle =  "О программе",
                    ContentMessage = $"## Dungeon Gallery\n\n" +
                    $"*версия {_version}*\n\n" +
                    $"**Dungeon Gallery** - это бесплатная программа для гибкой демонстрации изображений на втором экране.\n\n" +
                    $"© Демиденко Н.О. (MinaSpero), 2025",
                    WindowStartupLocation = WindowStartupLocation.CenterScreen,
                    SizeToContent = SizeToContent.WidthAndHeight,
                    MaxWidth = 500,
                    Icon = Icon.None,
                    Markdown = true,
                });
            await aboutDialog.ShowWindowDialogAsync(DGMainWindow);
        }
        public void HelpCommand()
        {
            var helpWindow = new HelpView();
            helpWindow.Show();
        }

        // Работа с изображениями
        public async Task OpenImages()
        {
            var files = await DGMainWindow.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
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
                catch (Exception ex) { error++; writeToLogFile(ex.Message); }
            }
            Log = $"Добавлено изображений: {i}.";
            if (error != 0) Log += $" Не удалось открыть файлов: {error}.";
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
                catch (Exception ex) { error++; writeToLogFile(ex.Message); }
            }
            Log = $"Вставлено изображений: {i}.";
            if (error != 0) Log += $" Не удалось открыть файлов: {error}.";
        }
        public async Task CopyFromWeb()
        {
            if (WebUrl != "")
            {
                string errorMessage = "";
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
                    errorMessage = $"При подключении произошла ошибка.";
                    writeToLogFile(ex.Message);
                }
                catch (Exception ex)
                {
                    errorMessage = $"При попытке загрузить изображение произошла ошибка. Возможно, вставленная строка не является адресом изображения.";
                    writeToLogFile(ex.Message);
                }

                if (errorMessage != "")
                {
                    var box = MessageBoxManager.GetMessageBoxStandard(
                        "Ошибка",
                        errorMessage,
                        ButtonEnum.Ok,
                        Icon.Error,
                        WindowStartupLocation.CenterScreen);
                    await box.ShowWindowDialogAsync(DGMainWindow);
                    Log = "Не удалось загрузить изображение.";
                }

                WebToggleChecked = false;
                WebUrl = System.String.Empty;
            }
        }
        public void AddPastedImage(Bitmap image)
        {
            newImageItem(image, 0, "📋");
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
            var result = await box.ShowWindowDialogAsync(DGMainWindow);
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
        public void DeselectImage()
        {
            SelectedImage = null;
        }

        // Работа со сценами
        public void AddScene()
        {
            _scenesCount++;
            string name = $"Сцена {_scenesCount}";
            newSceneItem(name);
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
            if (SelectedPanelSet != null)
            {
                SelectedPanelSet.IsActive = true;
                DemPanelSet = SelectedPanelSet;
                var demVM = (DemonstrationViewModel)DemonstrationWindow.DataContext;
                demVM.PanelSet = DemPanelSet;
                DemPanelSet.RefreshSetSizes(demVM.ContainerWidth, demVM.ContainerHeight);
            }
        }
        public async Task OpenScene()
        {
            FilePickerFileType type = new FilePickerFileType("json")
            {
                Patterns = new[] { "*.json" },
            };
            var files = await DGMainWindow.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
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
                        PanelSet newScene = newSceneItem(saveItem.Name);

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
                                catch (Exception ex) { imgLoadError++; writeToLogFile(ex.Message); continue; }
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
                                catch (Exception ex) { imgOpenError++; writeToLogFile(ex.Message); continue; }
                            }
                            if (imageIsNew) { newScene.Panels[i].AddSingleImage(ImageList[0]); }
                            else { newScene.Panels[i].AddSingleImage(SelectedImage); }
                        }
                    }
                    else continue;
                }
                catch (Exception ex) 
                {
                    writeToLogFile(ex.Message);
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
                        openError = $"\n\n{imgOpenError} изображений не удалось открыть. Возможно, изображения были перемещены или удалены.\n\nОбратитесь к справке, чтобы узнать, как можно попытаться восстановить сцену.";

                    var success = MessageBoxManager.GetMessageBoxStandard(
                            "Открытие сцен завершено",
                            $"{sceneOpened} сцен было открыто.\n{imgOpened} изображений было открыто.\n{imgLoaded} изображений было загружено из сети." + loadError + openError,
                            ButtonEnum.Ok,
                            Icon.Success);
                    await success.ShowWindowDialogAsync(DGMainWindow);
                }
            }

        }

        // Фоны
        public async void RefreshBgImagesCommand()
        {
            BgModel.BgImages.Clear();
            bool result = BgModel.RefreshList();
            if (!result || BgModel.BgImages.Count == 0)
            {
                BgModel.BgColorMode = true;
                var box = MessageBoxManager.GetMessageBoxStandard("Папка с фоновыми изображениями пуста!", 
                    $"Папка с фоновыми изображениями пуста.\n" +
                    $"Добавьте изображения в папку \"{BgModel.BgImagesPath}\" в папке с программой и обновите список фоновых изображений.", 
                    ButtonEnum.Ok, 
                    Icon.Warning, 
                    WindowStartupLocation.CenterScreen);
                await box.ShowWindowDialogAsync(DGMainWindow);
            }
            else
            {
                Log = $"Список фоновых изображений обновлен.";
            }
        }

        public void OpenBgImagesFolderCommand()
        {
            string fullBgPath = Path.Combine(AppContext.BaseDirectory, BgModel.BgImagesPath);
            if (Directory.Exists(fullBgPath))
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = fullBgPath,
                    UseShellExecute = true
                });
            }
        }

        // События
        public void ImageAddedToPanel(object sender, EventArgs e)
        {
            SelectedImage = null;
            checkAllUsedImages();
            if (DemonstrationWindow != null)
            {
                SelectedPanelSet.RefreshSetSizes(
                            ((DemonstrationViewModel)DemonstrationWindow.DataContext).ContainerWidth,
                            ((DemonstrationViewModel)DemonstrationWindow.DataContext).ContainerHeight
                            );
            }
        }

        public void ImageDeletedFromPanel(object sender, EventArgs e)
        {
            checkAllUsedImages();
        }

        public void PanelSetFullScreen(object sender, EventArgs e)
        {
            if (DemonstrationWindow != null)
            {
                SelectedPanelSet.RefreshSetSizes(
                ((DemonstrationViewModel)DemonstrationWindow.DataContext).ContainerWidth,
                ((DemonstrationViewModel)DemonstrationWindow.DataContext).ContainerHeight
                );
            }
        }

        private bool newImageItem(Bitmap bitmap, int index, string path)
        {
            if (path != "📋")
            {
                foreach (var imageItem in ImageList)
                {
                    if (imageItem.Path == path)
                    {
                        SelectedImage = imageItem;
                        return false;
                    }
                }
            }

            ImageItem newImageItem = new ImageItem(bitmap, path);
            newImageItem.DeleteImageEvent += DeleteImage;
            ImageList.Insert(index, newImageItem);
            return true;
        }

        private PanelSet newSceneItem(string name)
        {
            PanelSet newScene = new PanelSet(name, ImageAddedToPanel, ImageDeletedFromPanel);
            newScene.DeletePanelSetEvent += DeleteSceneContextMenu;
            newScene.FullScreenPanelSetEvent += PanelSetFullScreen;
            Scenes.Add(newScene);

            return newScene;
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
                imageUses = imageUses || DemPanelSet.IsImageUsed(image.Image);
                image.IsUsed = imageUses;
            }
        }

        private void writeToLogFile(string message)
        {
            try
            {
                // Добавление строки в конец
                using (var writer = File.AppendText(_logFilePath))
                {
                    writer.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss}  {message}");
                }
            }
            catch (Exception ex)
            {
                // Можно логировать в другое место или игнорировать
                Trace.WriteLine("Ошибка при записи в лог: " + ex.Message);
            }
        }
    }
}
