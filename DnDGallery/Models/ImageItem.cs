using Avalonia;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DungeonGallery.Models
{
    public class ImageItem : ObservableObject, IDisposable
    {

        private Bitmap _image;
        public Bitmap Image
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

        public ImageItem(Bitmap image)
        {
            Image = image;
            int wPrev = 100;
            int hPrev = 110;
            int mod = Image.Size.Width > Image.Size.Height ? (int)(Image.Size.Width / wPrev) : (int)(Image.Size.Height / hPrev);
            int w = (int)(Image.Size.Width / mod);
            int h = (int)(Image.Size.Height / mod);

            ImagePreview = Image.CreateScaledBitmap(new PixelSize(w, h));
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        // Protected implementation of Dispose pattern.
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Image.Dispose();
                ImagePreview.Dispose();
            }
        }


    }
}
