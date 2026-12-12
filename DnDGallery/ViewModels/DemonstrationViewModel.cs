using Avalonia.Controls;
using DungeonGallery.Models;
using System;
using System.Diagnostics;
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

        public void ZoomImage(double delta, double posX, double posY, double containerWidth, double containerHeight, PanelItem panel)
        {
            const double zoomFactor = 1.1;
            // Старый масштаб
            double oldScale = panel.Scale;

            // Обновление масштаба
            if (delta > 0)
                panel.Scale *= zoomFactor;
            else
                panel.Scale /= zoomFactor;

            if (panel.Scale < 1.0)
            {
                panel.Scale = 1.0;
                panel.OffsetX = 0;
                panel.OffsetY = 0;
            }
            else
            {
                // Корректировка смещения, чтобы масштабировалось в точку курсора
                double deltaX = (posX - panel.OffsetX) * (panel.Scale / oldScale - 1);
                panel.OffsetX -= deltaX;

                double deltaY = (posY - panel.OffsetY) * (panel.Scale / oldScale - 1);
                panel.OffsetY -= deltaY;

                panel.ClampOffsets(containerWidth, containerHeight);
            }
        }

        public void MoveImage(double deltaX, double deltaY, double containerWidth, double containerHeight, PanelItem panel)
        {
            if (panel.Scale > 1.0)
            {
                double speed = 1.0 + (panel.Scale - 1.0) * 0.6;

                panel.OffsetX += deltaX * speed;
                panel.OffsetY += deltaY * speed;

                panel.ClampOffsets(containerWidth, containerHeight);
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
