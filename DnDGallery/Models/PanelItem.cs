using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DungeonGallery.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace DnDGallery.Models
{
    public partial class PanelItem : ObservableObject
    {
        private string _name;
        private Bitmap? _image;
        private bool _fullStreen;
        private double _opacity;



        public string Name 
        {
            get { return _name; }
            set { SetProperty(ref _name, value); } 
        }
        public Bitmap? Image
        {
            get { return _image; }
            set { SetProperty(ref _image, value); }
        }
        public bool FullScreen
        {
            get { return _fullStreen; }
            set 
            { 
                SetProperty(ref _fullStreen, value); 
                OnFullScreen(EventArgs.Empty);
            }
        }
        public double Opacity
        {
            get { return _opacity; }
            set { SetProperty(ref _opacity, value); }
        }

        public event EventHandler ImageAddedEvent;
        public event EventHandler FullScreenEvent;

        protected virtual void OnImageAdded(EventArgs e)
        {
            ImageAddedEvent?.Invoke(this, e);
        }
        protected virtual void OnFullScreen(EventArgs e)
        {
            FullScreenEvent?.Invoke(this, e);
        }

        public PanelItem() 
        { 
            FullScreen = false;
            Name = "";
            Opacity = 0.6;
        }


        public void SetOpacity(bool fullScreenMode)
        {
            if (fullScreenMode)
            {
                if (FullScreen) Opacity = 0.8;
                else Opacity = 0.4;
            }
            else Opacity = 0.6;
        }

        [RelayCommand]
        public void AddSingleImage(ImageItem imageItem)
        {
            Image = imageItem.Image;
            OnImageAdded(EventArgs.Empty);
        }
        public void AddSingleImage(Bitmap image)
        {
            Image = image;
            OnImageAdded(EventArgs.Empty);
        }

        [RelayCommand]
        public void DeleteImage()
        {
            Image = null;
            FullScreen = false;
        }

    }
}
