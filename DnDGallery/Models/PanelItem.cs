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

        public double DemContainerWidth;
        public double DemContainerHeight;
        public double MainBoundsWidth;
        public double MainBoundsHeight;
        public double PositionX;
        public double PositionY;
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
            DemContainerWidth = 0;
            DemContainerHeight = 0;
            MainBoundsWidth = 0;
            MainBoundsHeight = 0;
            ViewportHeight = 0;
            ViewportWidth = 0;
            ViewportX = 0;
            ViewportY = 0;
            PositionX = 0;
            PositionY = 0;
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
                DemContainerWidth <= 0 ||
                DemContainerHeight <= 0 ||
                newWidth <= 0 ||
                newHeight <= 0)
            {

                DemContainerWidth = newWidth;
                DemContainerHeight = newHeight;
                SetDemBounds(newWidth, newHeight);

                return;
            }
            SetDemBounds(newWidth, newHeight);
            if (Image == null) return;

            double imageWidth = Image.PixelSize.Width;
            double imageHeight = Image.PixelSize.Height;

            // Fit-scale
            double oldFitScale = Math.Min(DemContainerWidth / imageWidth, DemContainerHeight / imageHeight);
            double newFitScale = Math.Min(newWidth / imageWidth, newHeight / imageHeight);

            double oldTotalScale = oldFitScale * Scale;
            double newTotalScale = newFitScale * Scale;

            // Размер изображения после fit+zoom
            double oldScaledWidth = imageWidth * oldTotalScale;
            double oldScaledHeight = imageHeight * oldTotalScale;

            double newScaledWidth = imageWidth * newTotalScale;
            double newScaledHeight = imageHeight * newTotalScale;

            // Базовое центрирование изображения
            double oldBaseX = (DemContainerWidth - oldScaledWidth) / 2;
            double oldBaseY = (DemContainerHeight - oldScaledHeight) / 2;

            double newBaseX = (newWidth - newScaledWidth) / 2;
            double newBaseY = (newHeight - newScaledHeight) / 2;

            // Какая точка изображения была в центре viewport
            double imagePointX = (DemContainerWidth / 2 - oldBaseX - OffsetX) / oldTotalScale;
            double imagePointY = (DemContainerHeight / 2 - oldBaseY - OffsetY) / oldTotalScale;

            // Возвращаем её в центр нового viewport
            OffsetX = newWidth / 2 - newBaseX - imagePointX * newTotalScale;
            OffsetY = newHeight / 2 - newBaseY - imagePointY * newTotalScale;

            DemContainerWidth = newWidth;
            DemContainerHeight = newHeight;

            UpdateViewport();
            
        }

        public void MovePanel(int iFrom, int iTo)
        {
            if (!FullScreen)
            {
                if (iFrom == 0)
                {
                    double newWidth = DemContainerWidth / 2;
                    double newHeight = DemContainerHeight / 2;

                    RecalculateOffsets(newWidth, newHeight);
                }
                else if (iTo == 0)
                {
                    double newWidth = DemContainerWidth * 2;
                    double newHeight = DemContainerHeight * 2;

                    RecalculateOffsets(newWidth, newHeight);
                }
            }
        }
        
        public void ZoomImage(double delta, double posX, double posY, double containerWidth, double containerHeight)
        {
            const double zoomFactor = 1.1;
            // Старый масштаб
            double oldScale = Scale;

            // Обновление масштаба
            if (delta > 0)
                Scale *= zoomFactor;
            else if (delta < 0)
                Scale /= zoomFactor;
            else Scale = oldScale;

            if (Scale < 1.0)
            {
                Scale = 1.0;
                OffsetX = 0;
                OffsetY = 0;
            }
            else
            {
                // Корректировка смещения, чтобы масштабировалось в точку курсора
                double deltaX = (posX - OffsetX) * (Scale / oldScale - 1);
                OffsetX -= deltaX;

                double deltaY = (posY - OffsetY) * (Scale / oldScale - 1);
                OffsetY -= deltaY;

                ClampOffsets(containerWidth, containerHeight);
            }
        }

        public void CenterViewport(double posX, double posY)
        {
            if (Scale <= 0 ||
                DemBoundsWidth <= 0 ||
                DemBoundsHeight <= 0)
                return;

            OffsetX = DemBoundsWidth / 2 - posX * Scale;
            OffsetY = DemBoundsHeight / 2 - posY * Scale;

            ClampOffsets(DemBoundsWidth, DemBoundsHeight);

            UpdateViewport();
        }

        public void UpdateViewport()
        {
            if (Image == null || Scale <= 0 ||
                MainBoundsWidth <= 0 || MainBoundsHeight <= 0 ||
                DemBoundsWidth <= 0 || DemBoundsHeight <= 0 ||
                DemContainerWidth <= 0 || DemContainerHeight <= 0)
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
            double centerOffsetX = (DemBoundsWidth - DemContainerWidth) / 2;
            double centerOffsetY = (DemBoundsHeight - DemContainerHeight) / 2;

            // Видимая область в координатах демонстрационного Image
            double visibleLeft = (centerOffsetX - OffsetX) / Scale;
            double visibleTop = (centerOffsetY - OffsetY) / Scale;

            double visibleRight = (centerOffsetX + DemContainerWidth - OffsetX) / Scale;
            double visibleBottom = (centerOffsetY + DemContainerHeight - OffsetY) / Scale;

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
            ViewportX = sourceLeft * mainFit + PositionX;
            ViewportY = sourceTop * mainFit + PositionY;

            ViewportWidth = sourceVisibleWidth * mainFit;
            ViewportHeight = sourceVisibleHeight * mainFit;
        }

        public void SetDemBounds(double width, double height)
        {
            if (Image == null) return;

            double sourceWidth = Image.PixelSize.Width;
            double sourceHeight = Image.PixelSize.Height;

            if (sourceWidth <= 0 || sourceHeight <= 0) return;

            double fitScale = Math.Min(
                width / sourceWidth,
                height / sourceHeight);

            DemBoundsWidth = sourceWidth * fitScale;
            DemBoundsHeight = sourceHeight * fitScale;
        }
    }
}
