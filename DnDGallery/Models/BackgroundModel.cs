using Avalonia.Media;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;

namespace DungeonGallery.Models
{
    public class BackgroundModel : ObservableObject
    {
        public readonly string BgImagesPath = "Backgrounds";

        private bool _bgColorMode;
        public bool BgColorMode
        {
            get { return _bgColorMode; }
            set { SetProperty(ref _bgColorMode, value);  }
        }
        private bool _bgImageMode;
        public bool BgImageMode
        {
            get { return _bgImageMode; }
            set 
            { 
                SetProperty(ref _bgImageMode, value);
                refreshBgImage();
            }
        }
        private ObservableCollection<BackgroundImageItem> _bgImages;
        public ObservableCollection<BackgroundImageItem> BgImages
        {
            get { return _bgImages; }
            set { SetProperty(ref _bgImages, value); }
        }
        private BackgroundImageItem _selectedBgImage;
        public BackgroundImageItem SelectedBgImage
        {
            get { return _selectedBgImage; }
            set 
            { 
                SetProperty(ref _selectedBgImage, value);
                refreshBgImage();
            }
        }
        private Color _bgColor;
        public Color BgColor
        {
            get { return _bgColor; }
            set 
            { 
                SetProperty(ref _bgColor, value);
                BgBrush = new SolidColorBrush(_bgColor);
            }
        }
        private SolidColorBrush _bgBrush;
        public SolidColorBrush BgBrush
        {
            get { return _bgBrush; }
            set { SetProperty(ref _bgBrush, value); }
        }
        private Bitmap _bgImage;
        public Bitmap BgImage
        {
            get { return _bgImage; }
            set { SetProperty(ref _bgImage, value); }
        }


        public BackgroundModel()
        {
            BgColorMode = true;
            BgColor = Colors.Black;
            BgImages = new ObservableCollection<BackgroundImageItem>();
            RefreshList();
        }

        public bool RefreshList()
        {
            if (!Directory.Exists(BgImagesPath))
            {
                Directory.CreateDirectory(BgImagesPath);

                return false; // Папка создана, но изображений нет
            }

            // Список поддерживаемых расширений
            var supportedExtensions = new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif", "webp" };

            // Получение всех подходящих файлов
            var imageFiles = Directory.EnumerateFiles(BgImagesPath)
                .Where(file => supportedExtensions.Contains(Path.GetExtension(file).ToLowerInvariant()));

            foreach (var filePath in imageFiles)
            {
                var newBg = new BackgroundImageItem(filePath);
                if (newBg.ImagePreview == null) continue;
                else BgImages.Add(newBg);
            }
            return true;
        }

        private void refreshBgImage()
        {
            BgImage?.Dispose();
            BgImage = null;

            if (BgImageMode && SelectedBgImage != null) BgImage = SelectedBgImage.GetFullImage();
        }
    }
}
