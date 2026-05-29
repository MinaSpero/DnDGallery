using Avalonia.Controls;
using DungeonGallery.Models;
using System;
using System.Reflection;

namespace DungeonGallery.ViewModels
{
    public class DemonstrationViewModel : ViewModelBase
    {
        private PanelSet _panelSet;
        public PanelSet PanelSet
        {
            get { return _panelSet; }
            set 
            {
                if (_panelSet == value)
                    return;

                if (_panelSet != null)
                    _panelSet.FullScreenPanelSetEvent -= PanelSetFullScreenEvent;

                SetProperty(ref _panelSet, value);

                if (_panelSet != null)
                    _panelSet.FullScreenPanelSetEvent += PanelSetFullScreenEvent;
            }
        }

        private BackgroundModel _bgModel;
        public BackgroundModel BgModel
        {
            get { return _bgModel; }
            set { SetProperty(ref _bgModel, value); }
        }

        public double ContainerWidth;
        public double ContainerHeight;

        public DemonstrationViewModel(PanelSet panelSet, BackgroundModel bgModel)
        {
            PanelSet = panelSet;
            BgModel = bgModel;
            ContainerWidth = 0;
            ContainerHeight = 0;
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

                    PanelSet.FSPanel.ClampOffsets(containerWidth, containerHeight);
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

                PanelSet.FSPanel.ClampOffsets(containerWidth, containerHeight);
            }
            
        }

        internal void PanelSetFullScreenEvent(object sender, EventArgs e)
        {
            RefreshSize();
        }

        public void RefreshSize()
        {
            foreach (var panel in PanelSet.Panels)
            {
                double newPanelContainerWidth = ContainerWidth;
                double newPanelContainerHeight = ContainerHeight;

                if (!panel.FullScreen)
                {
                    if (PanelSet.Panels.IndexOf(panel) == 0)
                    {
                        newPanelContainerWidth /= 2;
                    }
                    else
                    {
                        newPanelContainerWidth /= 4;
                        newPanelContainerHeight /= 2;
                    }
                }
                panel.RecalculateOffsets(newPanelContainerWidth, newPanelContainerHeight);
            }
        }
    }
}
