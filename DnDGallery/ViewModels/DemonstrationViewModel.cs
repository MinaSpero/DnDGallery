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
            PanelSet.RefreshSetSizes(ContainerWidth, ContainerHeight);
        }
    }
}
