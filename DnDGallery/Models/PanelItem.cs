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
        private Bitmap? _image;
        private bool _fullStreen;
        private string _name;
        private string _path;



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

        public event EventHandler ImageAddedEvent;
        public event EventHandler FullScreenEvent;
        public event EventHandler ImageDeletedEvent;


        public PanelItem() 
        { 
            FullScreen = false;
            Name = "";
            Path = "";
        }

        [RelayCommand]
        public void AddSingleImage(ImageItem imageItem)
        {
            Image = imageItem.Image;
            Path = imageItem.Path;
            ImageAddedEvent?.Invoke(this, EventArgs.Empty);
            imageItem.IsUsed = true;
        }
        public void AddSingleImage(Bitmap image)
        {
            Image = image;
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
