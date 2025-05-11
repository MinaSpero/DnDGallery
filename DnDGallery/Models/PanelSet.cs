using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;
using DungeonGallery.Models;
using MsBox.Avalonia.Enums;
using MsBox.Avalonia;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using Avalonia.Controls;
using MsBox.Avalonia.Models;
using System.Drawing;

namespace DnDGallery.Models
{
    
    public class PanelSet : ObservableObject
    {   
        private string _name;
        private bool _isActive;
        private PanelItem _centralPanel;
        private PanelItem _tlPanel;
        private PanelItem _trPanel;
        private PanelItem _blPanel;
        private PanelItem _brPanel;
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
        public PanelItem CCPanel 
        { 
            get { return _centralPanel; }
            set { SetProperty(ref _centralPanel, value); } 
        }
        public PanelItem TLPanel
        {
            get { return _tlPanel; }
            set { SetProperty(ref _tlPanel, value); }
        }
        public PanelItem TRPanel
        {
            get { return _trPanel; }
            set { SetProperty(ref _trPanel, value); }
        }
        public PanelItem BLPanel
        {
            get { return _blPanel; }
            set { SetProperty(ref _blPanel, value); }
        }
        public PanelItem BRPanel
        {
            get { return _brPanel; }
            set { SetProperty(ref _brPanel, value); }
        }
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

        public PanelSet(string name, EventHandler imageAddedEvent) 
        {
            Name = name;
            IsActive = false;
            RenameMode = false;

            CCPanel = new PanelItem();
            TLPanel = new PanelItem();
            TRPanel = new PanelItem();
            BLPanel = new PanelItem();
            BRPanel = new PanelItem();

            FSPanel = new PanelItem();
            FullScreenMode = false;

            CCPanel.FullScreenEvent += ChangeFullScreenStateEvent;
            TLPanel.FullScreenEvent += ChangeFullScreenStateEvent;
            TRPanel.FullScreenEvent += ChangeFullScreenStateEvent;
            BLPanel.FullScreenEvent += ChangeFullScreenStateEvent;
            BRPanel.FullScreenEvent += ChangeFullScreenStateEvent;

            CCPanel.ImageAddedEvent += imageAddedEvent;
            TLPanel.ImageAddedEvent += imageAddedEvent;
            TRPanel.ImageAddedEvent += imageAddedEvent;
            BLPanel.ImageAddedEvent += imageAddedEvent;
            BRPanel.ImageAddedEvent += imageAddedEvent;
        }
        public void ChangeFullScreenStateEvent(object sender, EventArgs e)
        {
            if (((PanelItem)sender).FullScreen)
            {
                FSPanel = (PanelItem)sender;
                if ((PanelItem)sender != CCPanel) CCPanel.FullScreen = false;
                if ((PanelItem)sender != TLPanel) TLPanel.FullScreen = false;
                if ((PanelItem)sender != TRPanel) TRPanel.FullScreen = false;
                if ((PanelItem)sender != BLPanel) BLPanel.FullScreen = false;
                if ((PanelItem)sender != BRPanel) BRPanel.FullScreen = false;
                FullScreenMode = true;
            }                 
            else
            {
                if ((PanelItem)sender == FSPanel) FullScreenMode = false;
            }
        }

        public void ClearSet()
        {

            CCPanel.DeleteImage();
            TLPanel.DeleteImage();
            TRPanel.DeleteImage();
            BLPanel.DeleteImage();
            BRPanel.DeleteImage();
        }

        public void DeleteSet()
        {
            DeletePanelSetEvent?.Invoke(this, new EventArgs());
        }

        public bool IsImageUses(Bitmap image)
        {
            bool result = false;
            result = result || (CCPanel.Image == image);
            result = result || (TLPanel.Image == image);
            result = result || (TRPanel.Image == image);
            result = result || (BLPanel.Image == image);
            result = result || (BRPanel.Image == image);

            return result;
        }

        public void StartRenameSet()
        {
            NewName = Name;
            RenameMode = true;
        }

        public void EndRenameSet()
        {
            Name = NewName;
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
                SaveItem saveItem = SaveEngine.CreateSaveData(this);
                if (SaveEngine.SomePathAreUri(saveItem))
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
                    var result = await question.ShowAsync();
                    if (result == "Локально")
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
                            if (SaveEngine.PathIsUri(CCPanel.Path))
                            {
                                imagesToSave++;
                                string filename = Path.Combine(fileDir, $"img{imagesToSave} ({DateTime.Now.ToString("dd-MM-yyyy HH-mm-ss")}).png");
                                CCPanel.Image.Save(filename);
                                CCPanel.Path = filename;
                                saveItem.CCPanelPath = filename;
                            }
                            if (SaveEngine.PathIsUri(TLPanel.Path))
                            {
                                imagesToSave++;
                                string filename = Path.Combine(fileDir, $"img{imagesToSave} ({DateTime.Now.ToString("dd-MM-yyyy HH-mm-ss")}).png");
                                TLPanel.Image.Save(filename);
                                TLPanel.Path = filename;
                                saveItem.TLPanelPath = filename;
                            }
                            if (SaveEngine.PathIsUri(TRPanel.Path))
                            {
                                imagesToSave++;
                                string filename = Path.Combine(fileDir, $"img{imagesToSave} ({DateTime.Now.ToString("dd-MM-yyyy HH-mm-ss")}).png");
                                TRPanel.Image.Save(filename);
                                TRPanel.Path = filename;
                                saveItem.TRPanelPath = filename;
                            }
                            if (SaveEngine.PathIsUri(BLPanel.Path))
                            {
                                imagesToSave++;
                                string filename = Path.Combine(fileDir, $"img{imagesToSave} ({DateTime.Now.ToString("dd-MM-yyyy HH-mm-ss")}).png");
                                BLPanel.Image.Save(filename);
                                BLPanel.Path = filename;
                                saveItem.BLPanelPath = filename;
                            }
                            if (SaveEngine.PathIsUri(BRPanel.Path))
                            {
                                imagesToSave++;
                                string filename = Path.Combine(fileDir, $"img{imagesToSave} ({DateTime.Now.ToString("dd-MM-yyyy HH-mm-ss")}).png");
                                BRPanel.Image.Save(filename);
                                BRPanel.Path = filename;
                                saveItem.BRPanelPath = filename;
                            }

                            var successSaveToDir = MessageBoxManager.GetMessageBoxStandard(
                                "Изображения сохранены",
                                $"{imagesToSave} изображений из сети было успешно сохранено.",
                                ButtonEnum.Ok);
                            await successSaveToDir.ShowAsync();
                        }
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
                await success.ShowAsync();
            }
        }

    }
}
