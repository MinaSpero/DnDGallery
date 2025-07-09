using Avalonia;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.IO;

namespace DungeonGallery.Models
{
    public class BackgroundImageItem : ObservableObject
    {
        private string _path;
        private string _fileName;
        public string FileName
        {
            get { return _fileName; }
            set { SetProperty(ref _fileName, value); }
        }
        private Bitmap? _imagePreview;
        public Bitmap? ImagePreview
        {
            get { return _imagePreview; }
            set { SetProperty(ref _imagePreview, value); }
        }


        public BackgroundImageItem(string path)
        {
            try
            {
                _path = path;
                FileName = Path.GetFileNameWithoutExtension(_path);
                using var stream = File.OpenRead(_path);
                Bitmap image = new Bitmap(stream);

                // создаем миниатюру для превью, чтобы не перегружать интерфейс
                int wPreview = 64;
                int hPreview = 64;
                int mod = image.Size.Width > image.Size.Height ? (int)(image.Size.Width / wPreview) : (int)(image.Size.Height / hPreview);
                int w = (int)(image.Size.Width / mod);
                int h = (int)(image.Size.Height / mod);

                ImagePreview = image.CreateScaledBitmap(new PixelSize(w, h));
                
                image.Dispose();
            }
            catch (Exception ex)
            {
                _path = "";
            }
        }

        public Bitmap GetFullImage()
        {
            try
            {
                using var stream = File.OpenRead(_path);
                Bitmap image = new Bitmap(stream);

                return image;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

    }
}
