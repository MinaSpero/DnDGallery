using Avalonia;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using System;

namespace DungeonGallery.Models
{
    public class ImageItem : ObservableObject, IDisposable
    {

        private Bitmap? _image;
        public Bitmap? Image
        {
            get { return _image; }
            set { SetProperty(ref _image, value); }
        }
        

        private Bitmap _imagePreview;
        public Bitmap ImagePreview
        {
            get { return _imagePreview; }
            set { SetProperty(ref _imagePreview, value); }
        }

        private string _path;
        public string Path
        {
            get { return _path; }
            set { SetProperty(ref _path, value); }
        }

        private string _name;
        public string Name
        {
            get { return _name; }
            set { SetProperty(ref _name, value); }
        }

        private bool _isUsed;
        public bool IsUsed
        {
            get { return _isUsed; }
            set { SetProperty(ref _isUsed, value); }
        }


        public event EventHandler DeleteImageEvent;
        

        public ImageItem(Bitmap image, string path)
        {
            Image = image;
            if (path == "📋")
            {
                Path = "📋";
                Name = "📋";
            }
            else
            {
                Path = path;
                if (SaveHelper.PathIsUri(Path)) Name = "🌐";
                else Name = System.IO.Path.GetFileNameWithoutExtension(Path);
            }

            // создаем миниатюру для превью, чтобы не перегружать интерфейс
            int wPreview = 100;
            int hPreview = 110;
            int mod = Image.Size.Width > Image.Size.Height ? (int)(Image.Size.Width / wPreview) : (int)(Image.Size.Height / hPreview);
            int w = (int)(Image.Size.Width / mod);
            int h = (int)(Image.Size.Height / mod);

            ImagePreview = Image.CreateScaledBitmap(new PixelSize(w, h));

            IsUsed = false;
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        public void DeleteImage()
        {
            DeleteImageEvent?.Invoke(this, EventArgs.Empty);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Image?.Dispose();
                Image = null;
                ImagePreview.Dispose();

            }
        }




    }
}
