using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;
using MsBox.Avalonia.Enums;
using MsBox.Avalonia;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using Avalonia.Controls;
using MsBox.Avalonia.Models;
using System.Collections.ObjectModel;

namespace DungeonGallery.Models
{
    
    public class PanelSet : ObservableObject
    {   
        private string _name;
        private bool _isActive;
        private bool _fullStreenMode;
        private PanelItem _fsPanel;
        private string _newName;
        private bool _renameMode;

        public string Name
        {
            get { return _name; }
            set { SetProperty(ref _name, value); }
        }
        public bool IsActive
        {
            get { return _isActive; }
            set { SetProperty(ref _isActive, value); }
        }
        
        public ObservableCollection<PanelItem> Panels { get; set; }
        public bool FullScreenMode
        {
            get { return _fullStreenMode; }
            set { SetProperty(ref _fullStreenMode, value); }
        }
        public PanelItem FSPanel
        {
            get { return _fsPanel; }
            set { SetProperty(ref _fsPanel, value); }
        }
        public string NewName
        {
            get { return _newName; }
            set { SetProperty(ref _newName, value); }
        }
        public bool RenameMode
        {
            get { return _renameMode; }
            set { SetProperty(ref _renameMode, value); }
        }

        public event EventHandler DeletePanelSetEvent;
        public event EventHandler FullScreenPanelSetEvent;

        public PanelSet(string name, EventHandler imageAddedEvent, EventHandler imageDeletedEvent) 
        {
            Name = name;
            IsActive = false;
            RenameMode = false;

            FSPanel = new PanelItem();
            FullScreenMode = false;

            Panels = new ObservableCollection<PanelItem>();
            for (int i = 0; i < 5; i++)
            {
                Panels.Add(new PanelItem());
                Panels[i].FullScreenEvent += ChangeFullScreenStateEvent;
                Panels[i].ImageAddedEvent += imageAddedEvent;
                Panels[i].ImageDeletedEvent += imageDeletedEvent;
            }
        }
        public void ChangeFullScreenStateEvent(object sender, EventArgs e)
        {
            if (((PanelItem)sender).FullScreen)
            {
                FSPanel = (PanelItem)sender;
                foreach (var panel in Panels)
                {
                    if ((PanelItem)sender == panel)
                    {
                        panel.IsVisible = true;
                    }
                    else
                    {
                        if (panel.FullScreen)
                        {
                            panel.FullScreen = false;
                        }
                    }
                }
                FullScreenMode = true;
            }
            else
            {
                if ((PanelItem)sender == FSPanel)
                {
                    FullScreenMode = false;

                }

            }
            FullScreenPanelSetEvent?.Invoke(this, EventArgs.Empty);
        }

        public void ClearSet()
        {
            foreach (var panel in Panels)
            {
                panel.DeleteImage();
            }
        }

        public void DeleteSet()
        {
            DeletePanelSetEvent?.Invoke(this, new EventArgs());
        }

        public bool IsImageUsed(Bitmap image)
        {
            bool result = false;
            foreach (var panel in Panels)
            {
                result = result || (panel.Image == image);
            }

            return result;
        }

        public void StartRenameSet()
        {
            NewName = Name;
            RenameMode = true;
        }

        public void EndRenameSet()
        {
            if (NewName != "") Name = NewName;
            RenameMode = false;
        }

        public void CancelRenameSet()
        { 
            RenameMode = false;
        }

        public async Task SaveScene()
        {
            FilePickerFileType type = new FilePickerFileType("json")
            {
                Patterns = new[] { "*.json" },
            };
            var _mainWindow = ((IClassicDesktopStyleApplicationLifetime)Application.Current.ApplicationLifetime).MainWindow;
            var file = await _mainWindow.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Сохранить сцену в файл",
                SuggestedFileName = $"{Name} (DG)",
                DefaultExtension = "json",
                FileTypeChoices = new List<FilePickerFileType> { type }

            });

            if (file is not null)
            {
                SaveItem saveItem = SaveHelper.CreateSaveData(this);
                bool saveWeb = false;
                bool saveClipboard = false;
                bool needToSaveImages = false;
                // Если обнаружены сетевые изображения
                if (SaveHelper.SomePathAreUri(saveItem))
                {
                    var question = MessageBoxManager.GetMessageBoxCustom(
                        new MsBox.Avalonia.Dto.MessageBoxCustomParams
                        {
                            ButtonDefinitions = new List<ButtonDefinition>
                            {
                                new ButtonDefinition { Name = "Локально", },
                                new ButtonDefinition { Name = "Оставить адреса", }
                            },
                            ContentTitle = "Обнаружены изображения из сети",
                            ContentMessage = "В сцене обнаружены изображения из сети. Сохранить изображения локально?\n\n" +
                                             "Локально - будет предложено выбрать путь для сохранения изображений.\n" +
                                             "Оставить адреса - будет сохранен URL, и при следующем открытии будет предпринята попытка скачать изображения заново.",
                            Icon = Icon.Question,
                            WindowStartupLocation = WindowStartupLocation.CenterScreen,
                            SizeToContent = SizeToContent.WidthAndHeight,
                        });
                    var resultWeb = await question.ShowWindowDialogAsync(_mainWindow);
                    saveWeb = resultWeb == "Локально";
                }
                // Если обнаружены изображения, вставленные из буфера обмена
                if (SaveHelper.SomePathArePasted(saveItem))
                {
                    var question = MessageBoxManager.GetMessageBoxCustom(
                        new MsBox.Avalonia.Dto.MessageBoxCustomParams
                        {
                            ButtonDefinitions = new List<ButtonDefinition>
                            {
                                new ButtonDefinition { Name = "Сохранить", },
                                new ButtonDefinition { Name = "Не сохранять", }
                            },
                            ContentTitle = "Обнаружены изображения из буфера обмена",
                            ContentMessage = "В сцене обнаружены изображения, вставленные из буфера обмена. Сохранить изображения локально?\n\n" +
                                             "Сохранить - будет предложено выбрать путь для сохранения изображений.\n" +
                                             "Не сохранять - изображения из буфера обмена не будут сохранены и не появятся в сцене при следующем открытии.",
                            Icon = Icon.Question,
                            WindowStartupLocation = WindowStartupLocation.CenterScreen,
                            SizeToContent = SizeToContent.WidthAndHeight,
                        });
                    var resultClipborad = await question.ShowWindowDialogAsync(_mainWindow);
                    saveClipboard = resultClipborad == "Сохранить";
                }
                if (saveWeb || saveClipboard)
                {
                    var dir = await _mainWindow.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
                    {
                        Title = "Выбрать каталог",
                        AllowMultiple = false,
                    });

                    if (dir is not null)
                    {
                        int imagesToSave = 0;
                        string fileDir = dir[0].TryGetLocalPath();


                        for (int i = 0; i < 5; i++)
                        {
                            if (SaveHelper.PathIsUri(Panels[i].Path) && saveWeb || SaveHelper.PathIsPasted(Panels[i].Path) && saveClipboard)
                            {
                                imagesToSave++;
                                string filename = Path.Combine(fileDir, $"img{imagesToSave} ({DateTime.Now.ToString("dd-MM-yyyy HH-mm-ss")}).png");
                                Panels[i].Image.Save(filename);
                                Panels[i].Path = filename;
                                Panels[i].Name = Path.GetFileNameWithoutExtension(filename);
                                saveItem.PanelPaths[i] = filename;
                            }
                        }

                        var successSaveToDir = MessageBoxManager.GetMessageBoxStandard(
                            "Изображения сохранены",
                            $"{imagesToSave} изображений было успешно сохранено.",
                            ButtonEnum.Ok);
                        await successSaveToDir.ShowWindowDialogAsync(_mainWindow);
                    }

                }
                // Чистим если что-то осталось
                for (int i = 0; i < 5; i++)
                {
                    if (saveItem.PanelPaths[i] == "📋")
                    {
                        saveItem.PanelPaths[i] = "";
                    }
                }

                string saveContent = JsonSerializer.Serialize(saveItem);
                await using var stream = await file.OpenWriteAsync();
                using var streamWriter = new StreamWriter(stream);
                await streamWriter.WriteLineAsync(saveContent);

                var success = MessageBoxManager.GetMessageBoxStandard(
                    "Успех!",
                    "Сцена была успешно сохранена.",
                    ButtonEnum.Ok,
                    Icon.Success);
                await success.ShowWindowDialogAsync(_mainWindow);
            }
        }
 
        public void RefreshSetSizes(double containerWidth, double containerHeight)
        {
            foreach (var panel in Panels)
            {
                double newPanelContainerWidth = containerWidth;
                double newPanelContainerHeight = containerHeight;

                if (!panel.FullScreen)
                {
                    if (Panels.IndexOf(panel) == 0)
                    {
                        newPanelContainerWidth /= 2;
                    }
                    else
                    {
                        newPanelContainerWidth /= 4;
                        newPanelContainerHeight /= 2;
                    }
                }
                panel.RecalculateOffsets(newPanelContainerWidth, newPanelContainerHeight);
            }
        }
    }
}
