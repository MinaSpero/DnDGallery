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

        public double ContainerWidth;
        public double ContainerHeight;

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
            ContainerWidth = 0;
            ContainerHeight = 0;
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

        public void ClampOffsets(double containerWidth, double containerHeight)
        {
            double imageWidth = Image.PixelSize.Width;
            double imageHeight = Image.PixelSize.Height;

            double fitScaleX = containerWidth / imageWidth;
            double fitScaleY = containerHeight / imageHeight;
            double fitScale = Math.Min(fitScaleX, fitScaleY);

            double totalScale = fitScale * Scale;

            double scaledWidth = imageWidth * totalScale;
            double scaledHeight = imageHeight * totalScale;

            double minOffsetX = Math.Min(0, containerWidth - scaledWidth);
            double minOffsetY = Math.Min(0, containerHeight - scaledHeight);

            OffsetX = Math.Clamp(OffsetX, minOffsetX, 0);
            OffsetY = Math.Clamp(OffsetY, minOffsetY, 0);

        }

        public void RecalculateOffsets(double newWidth, double newHeight)
        {
            if (Scale <= 1.0 ||
                ContainerWidth <= 0 ||
                ContainerHeight <= 0 ||
                newWidth <= 0 ||
                newHeight <= 0)
            {
                ContainerWidth = newWidth; 
                ContainerHeight = newHeight;
                return;
            }

            double imageWidth = Image.PixelSize.Width;
            double imageHeight = Image.PixelSize.Height;

            // Fit-scale
            double oldFitScale = Math.Min(ContainerWidth / imageWidth, ContainerHeight / imageHeight);
            double newFitScale = Math.Min(newWidth / imageWidth, newHeight / imageHeight);

            double oldTotalScale = oldFitScale * Scale;
            double newTotalScale = newFitScale * Scale;

            // Размер изображения после fit+zoom
            double oldScaledWidth = imageWidth * oldTotalScale;
            double oldScaledHeight = imageHeight * oldTotalScale;

            double newScaledWidth = imageWidth * newTotalScale;
            double newScaledHeight = imageHeight * newTotalScale;

            // Базовое центрирование изображения
            double oldBaseX = (ContainerWidth - oldScaledWidth) / 2;
            double oldBaseY = (ContainerHeight - oldScaledHeight) / 2;

            double newBaseX = (newWidth - newScaledWidth) / 2;
            double newBaseY = (newHeight - newScaledHeight) / 2;

            // Какая точка изображения была в центре viewport
            double imagePointX = (ContainerWidth / 2 - oldBaseX - OffsetX) / oldTotalScale;
            double imagePointY = (ContainerHeight / 2 - oldBaseY - OffsetY) / oldTotalScale;

            // Возвращаем её в центр нового viewport
            OffsetX = newWidth / 2 - newBaseX - imagePointX * newTotalScale;
            OffsetY = newHeight / 2 - newBaseY - imagePointY * newTotalScale;

            ContainerWidth = newWidth;
            ContainerHeight = newHeight;
        }

        public void MovePanel(int iFrom, int iTo)
        {
            if (!FullScreen)
            {
                if (iFrom == 0)
                {
                    double newWidth = ContainerWidth / 2;
                    double newHeight = ContainerHeight / 2;

                    RecalculateOffsets(newWidth, newHeight);
                }
                else if (iTo == 0)
                {
                    double newWidth = ContainerWidth * 2;
                    double newHeight = ContainerHeight * 2;

                    RecalculateOffsets(newWidth, newHeight);
                }
            }
        }
    }
}
