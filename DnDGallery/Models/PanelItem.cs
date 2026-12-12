using Avalonia.Controls;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Diagnostics;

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

        private double _viewportX;
        private double _viewportY;
        private double _viewportWidth;
        private double _viewportHeight;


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
        
        // Масштаб и смещение
        public double Scale
        {
            get { return _scale; }
            set 
            { 
                SetProperty(ref _scale, value);
            }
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

        // Вьюпорт для рамки в основном окне
        public double ViewportX
        {
            get { return _viewportX; }
            set { SetProperty(ref _viewportX, value); }
        }
        public double ViewportY
        {
            get { return _viewportY; }
            set { SetProperty(ref _viewportY, value); }
        }
        public double ViewportWidth
        {
            get { return _viewportWidth; }
            set { SetProperty(ref _viewportWidth, value); }
        }
        public double ViewportHeight
        {
            get { return _viewportHeight; }
            set { SetProperty(ref _viewportHeight, value); }
        }

        public double ContainerWidth;
        public double ContainerHeight;
        public double MainBoundsWidth;
        public double MainBoundsHeight;
        public double MainImagePositionX;
        public double MainImagePositionY;
        public double DemBoundsWidth;
        public double DemBoundsHeight;

        public event EventHandler ImageAddedEvent;
        public event EventHandler FullScreenEvent;
        public event EventHandler ImageDeletedEvent;


        public PanelItem() 
        { 
            FullScreen = false;
            Name = "";
            Path = "";
            ResetZoom();
            IsVisible = true;
            ContainerWidth = 0;
            ContainerHeight = 0;
            MainBoundsWidth = 0;
            MainBoundsHeight = 0;
            ViewportHeight = 0;
            ViewportWidth = 0;
            ViewportX = 0;
            ViewportY = 0;
            MainImagePositionX = 0;
            MainImagePositionY = 0;
        }

        [RelayCommand]
        public void AddSingleImage(ImageItem imageItem)
        {
            Image = imageItem.Image;
            Path = imageItem.Path;
            Name = imageItem.Name;
            ResetZoom();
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
            FullScreen = false;
            ResetZoom();
            Path = "";
            Image = null;
            ImageDeletedEvent?.Invoke(this, EventArgs.Empty);
        }

        public void ResetZoom()
        {
            Scale = 1.0;
            OffsetX = 0;
            OffsetY = 0;
        }

        public void ClampOffsets(double containerWidth, double containerHeight)
        {
            if (Image == null) return;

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


            UpdateViewport();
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

            if (Image == null) return;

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

            UpdateViewport();
            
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

        public void UpdateViewport()
        {
            if (Image == null || Scale <= 0 ||
                MainBoundsWidth <= 0 || MainBoundsHeight <= 0 ||
                DemBoundsWidth <= 0 || DemBoundsHeight <= 0 ||
                ContainerWidth <= 0 || ContainerHeight <= 0)
                return;

            double sourceWidth = Image.PixelSize.Width;
            double sourceHeight = Image.PixelSize.Height;

            if (sourceWidth <= 0 || sourceHeight <= 0)
                return;

            // Масштаб изображения в основном окне
            double mainFit = Math.Min(
                MainBoundsWidth / sourceWidth,
                MainBoundsHeight / sourceHeight);

            // Масштаб изображения в демонстрационном Image
            double demoFit = Math.Min(
                DemBoundsWidth / sourceWidth,
                DemBoundsHeight / sourceHeight);

            double demoImageWidth = sourceWidth * demoFit;
            double demoImageHeight = sourceHeight * demoFit;

            // Поля Stretch="Uniform"
            double demoPaddingX = (DemBoundsWidth - demoImageWidth) / 2;
            double demoPaddingY = (DemBoundsHeight - demoImageHeight) / 2;

            // Разница между центрами Image и области просмотра
            double centerOffsetX = (DemBoundsWidth - ContainerWidth) / 2;
            double centerOffsetY = (DemBoundsHeight - ContainerHeight) / 2;

            // Видимая область в координатах демонстрационного Image
            double visibleLeft = (centerOffsetX - OffsetX) / Scale;
            double visibleTop = (centerOffsetY - OffsetY) / Scale;

            double visibleRight = (centerOffsetX + ContainerWidth - OffsetX) / Scale;
            double visibleBottom = (centerOffsetY + ContainerHeight - OffsetY) / Scale;

            // Пересечение viewport с областью изображения
            double left = Math.Max(visibleLeft, demoPaddingX);
            double top = Math.Max(visibleTop, demoPaddingY);
            double right = Math.Min(visibleRight, demoPaddingX + demoImageWidth);
            double bottom = Math.Min(visibleBottom, demoPaddingY + demoImageHeight);

            if (right <= left || bottom <= top)
            {
                ViewportWidth = 0;
                ViewportHeight = 0;
                return;
            }

            // Переводим координаты в исходное изображение
            double sourceLeft = (left - demoPaddingX) / demoFit;
            double sourceTop = (top - demoPaddingY) / demoFit;

            double sourceVisibleWidth = (right - left) / demoFit;
            double sourceVisibleHeight = (bottom - top) / demoFit;

            // Переводим область в координаты основного Image
            ViewportX = sourceLeft * mainFit + MainImagePositionX;
            ViewportY = sourceTop * mainFit + MainImagePositionY;

            ViewportWidth = sourceVisibleWidth * mainFit;
            ViewportHeight = sourceVisibleHeight * mainFit;
        }
    }
}
