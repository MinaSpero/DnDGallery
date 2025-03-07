using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DnDGallery.Models
{
    public class PanelItem : ObservableObject
    {
        private string _name;
        private Bitmap _image;
        private bool _fullStreen;

        public string Name 
        {
            get { return _name; }
            set { SetProperty(ref _name, value); } 
        }
        public Bitmap Image
        {
            get { return _image; }
            set { SetProperty(ref _image, value); }
        }
        public bool FullScreen
        {
            get { return _fullStreen; }
            set { SetProperty(ref _fullStreen, value); }
        }

        public PanelItem() 
        { 
            FullScreen = false;
        }

        public void SetImage(Bitmap image)
        {
            Image = image;
        }
    }
}
