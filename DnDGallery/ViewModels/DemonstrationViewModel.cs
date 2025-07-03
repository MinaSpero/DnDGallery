using DnDGallery.Models;
using DungeonGallery.Models;
using System;

namespace DnDGallery.ViewModels
{
    public class DemonstrationViewModel : ViewModelBase
    {
        private PanelSet _panelSet;
        public PanelSet PanelSet
        {
            get { return _panelSet; }
            set { SetProperty(ref _panelSet, value); }
        }

        private BackgroundModel _bgModel;
        public BackgroundModel BgModel
        {
            get { return _bgModel; }
            set { SetProperty(ref _bgModel, value); }
        }

        public DemonstrationViewModel(PanelSet panelSet, BackgroundModel bgModel)
        {
            PanelSet = panelSet;
            BgModel = bgModel;
        }

        public void ZoomImage(double delta, double posX, double posY, double containerWidth, double containerHeight)
        {

            if (PanelSet.FullScreenMode)
            {
                const double zoomFactor = 1.1;
                // Старый масштаб
                double oldScale = PanelSet.FSPanel.Scale;

                // Обновление масштаба
                if (delta > 0)
                    PanelSet.FSPanel.Scale *= zoomFactor;
                else
                    PanelSet.FSPanel.Scale /= zoomFactor;

                if (PanelSet.FSPanel.Scale < 1.0)
                {
                    PanelSet.FSPanel.Scale = 1.0;
                    PanelSet.FSPanel.OffsetX = 0;
                    PanelSet.FSPanel.OffsetY = 0;
                }
                else
                {
                    // Корректировка смещения, чтобы масштабировалось в точку курсора
                    double deltaX = (posX - PanelSet.FSPanel.OffsetX) * (PanelSet.FSPanel.Scale / oldScale - 1);
                    PanelSet.FSPanel.OffsetX -= deltaX;

                    double deltaY = (posY - PanelSet.FSPanel.OffsetY) * (PanelSet.FSPanel.Scale / oldScale - 1);
                    PanelSet.FSPanel.OffsetY -= deltaY;

                    ClampOffsets(PanelSet.FSPanel, containerWidth, containerHeight);
                }

            }
        }

        public void MoveImage(double deltaX, double deltaY, double containerWidth, double containerHeight)
        {
            if (PanelSet.FullScreenMode && PanelSet.FSPanel.Scale > 1.0)
            {
                double speed = 1.0 + (PanelSet.FSPanel.Scale - 1.0) * 0.6;

                PanelSet.FSPanel.OffsetX += deltaX * speed;
                PanelSet.FSPanel.OffsetY += deltaY * speed;

                ClampOffsets(PanelSet.FSPanel, containerWidth, containerHeight);
            }
            
        }

        private void ClampOffsets(PanelItem panel, double containerWidth, double containerHeight)
        {
            double imageWidth = panel.Image.PixelSize.Width;
            double imageHeight = panel.Image.PixelSize.Height;

            double fitScaleX = containerWidth / imageWidth;
            double fitScaleY = containerHeight / imageHeight;
            double fitScale = Math.Min(fitScaleX, fitScaleY);

            double totalScale = fitScale * panel.Scale;

            double scaledWidth = imageWidth * totalScale;
            double scaledHeight = imageHeight * totalScale;

            double minOffsetX = Math.Min(0, containerWidth - scaledWidth);
            double minOffsetY = Math.Min(0, containerHeight - scaledHeight);

            PanelSet.FSPanel.OffsetX = Math.Clamp(panel.OffsetX, minOffsetX, 0);
            PanelSet.FSPanel.OffsetY = Math.Clamp(panel.OffsetY, minOffsetY, 0);

        }
    }
}
