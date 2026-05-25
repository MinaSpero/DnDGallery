using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;

namespace DungeonGallery.Models
{
    public partial class PanelItem : ObservableObject
    {
        private Bitmap? _image;
        private bool _fullStreen;
        private bool _isVisible;
        private string _name;
        private string _path;

        private double _scale;
        private double _offsetX;
        private double _offsetY;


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
                FullScreenEvent?.Invoke(this, EventArgs.Empty);
            }
        }
        public bool IsVisible
        {
            get { return _isVisible; }
            set
            {
                SetProperty(ref _isVisible, value);
            }
        }
        public string Name 
        {
            get { return _name; }
            set { SetProperty(ref _name, value); } 
        }
        public string Path
        {
            get { return _path; }
            set { SetProperty(ref _path, value); }
        }
        public double Scale
        {
            get { return _scale; }
            set { SetProperty(ref _scale, value); }
        }
        public double OffsetX
        {
            get { return _offsetX;  }
            set { SetProperty(ref _offsetX, value); }
        }
        public double OffsetY
        {
            get { return _offsetY; }
            set { SetProperty(ref _offsetY, value); }
        }

        public event EventHandler ImageAddedEvent;
        public event EventHandler FullScreenEvent;
        public event EventHandler ImageDeletedEvent;


        public PanelItem() 
        { 
            FullScreen = false;
            Name = "";
            Path = "";
            Scale = 1.0;
            OffsetX = 0;
            OffsetY = 0;
            IsVisible = true;
        }

        [RelayCommand]
        public void AddSingleImage(ImageItem imageItem)
        {
            Image = imageItem.Image;
            Path = imageItem.Path;
            Name = imageItem.Name;
            Scale = 1.0;
            OffsetX = 0;
            OffsetY = 0;
            ImageAddedEvent?.Invoke(this, EventArgs.Empty);
            imageItem.IsUsed = true;
        }
        public void AddSingleImage(Bitmap image, string name)
        {
            Image = image;
            Name = name;
            ImageAddedEvent?.Invoke(this, EventArgs.Empty);
        }

        [RelayCommand]
        public void DeleteImage()
        {
            Image = null;
            FullScreen = false;
            Path = "";
            ImageDeletedEvent?.Invoke(this, EventArgs.Empty);
        }

    }
}
