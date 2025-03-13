using Avalonia.Controls;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using DnDGallery.ViewModels;
using DnDGallery.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DnDGallery.Models
{
    
    public class PanelSet : ObservableObject
    {   
        private string _name;
        private bool _isActive;
        private PanelItem _centralPanel;
        private PanelItem _tlPanel;
        private PanelItem _trPanel;
        private PanelItem _blPanel;
        private PanelItem _brPanel;
        private bool _fullStreenMode;
        private PanelItem _fsPanel;

        public string Name
        {
            get { return _name; }
            set { SetProperty(ref _name, value); }
        }
        public bool IsActive
        {
            get { return _isActive; }
            set { SetProperty(ref _isActive, value); }
        }
        public PanelItem CCPanel 
        { 
            get { return _centralPanel; }
            set { SetProperty(ref _centralPanel, value); } 
        }
        public PanelItem TLPanel
        {
            get { return _tlPanel; }
            set { SetProperty(ref _tlPanel, value); }
        }
        public PanelItem TRPanel
        {
            get { return _trPanel; }
            set { SetProperty(ref _trPanel, value); }
        }
        public PanelItem BLPanel
        {
            get { return _blPanel; }
            set { SetProperty(ref _blPanel, value); }
        }
        public PanelItem BRPanel
        {
            get { return _brPanel; }
            set { SetProperty(ref _brPanel, value); }
        }
        public bool FullScreenMode
        {
            get { return _fullStreenMode; }
            set { SetProperty(ref _fullStreenMode, value); SetAllOpacity(); }
        }
        public PanelItem FSPanel
        {
            get { return _fsPanel; }
            set { SetProperty(ref _fsPanel, value); }
        }

        public PanelSet(string name, EventHandler imageAddedEvent) 
        {
            Name = name;
            IsActive = false;
            CCPanel = new PanelItem();
            TLPanel = new PanelItem();
            TRPanel = new PanelItem();
            BLPanel = new PanelItem();
            BRPanel = new PanelItem();

            FSPanel = new PanelItem();
            FullScreenMode = false;

            CCPanel.FullScreenEvent += ChangeFullScreenStateEvent;
            TLPanel.FullScreenEvent += ChangeFullScreenStateEvent;
            TRPanel.FullScreenEvent += ChangeFullScreenStateEvent;
            BLPanel.FullScreenEvent += ChangeFullScreenStateEvent;
            BRPanel.FullScreenEvent += ChangeFullScreenStateEvent;

            CCPanel.ImageAddedEvent += imageAddedEvent;
            TLPanel.ImageAddedEvent += imageAddedEvent;
            TRPanel.ImageAddedEvent += imageAddedEvent;
            BLPanel.ImageAddedEvent += imageAddedEvent;
            BRPanel.ImageAddedEvent += imageAddedEvent;
        }

        public void ClearSet()
        {

            CCPanel.DeleteImage();
            TLPanel.DeleteImage();
            TRPanel.DeleteImage();
            BLPanel.DeleteImage();
            BRPanel.DeleteImage();
        }

        public void ChangeFullScreenStateEvent(object sender, EventArgs e)
        {
            if (((PanelItem)sender).FullScreen)
            {
                FSPanel = (PanelItem)sender;
                if ((PanelItem)sender != CCPanel) CCPanel.FullScreen = false;
                if ((PanelItem)sender != TLPanel) TLPanel.FullScreen = false;
                if ((PanelItem)sender != TRPanel) TRPanel.FullScreen = false;
                if ((PanelItem)sender != BLPanel) BLPanel.FullScreen = false;
                if ((PanelItem)sender != BRPanel) BRPanel.FullScreen = false;
                FullScreenMode = true;
            }                 
            else
            {
                if ((PanelItem)sender == FSPanel) FullScreenMode = false;
            }
        }
        public bool IsImageUses(Bitmap image)
        {
            bool result = false;
            result = result || (CCPanel.Image == image);
            result = result || (TLPanel.Image == image);
            result = result || (TRPanel.Image == image);
            result = result || (BLPanel.Image == image);
            result = result || (BRPanel.Image == image);

            return result;
        }

        public void SetAllOpacity()
        {
            CCPanel.SetOpacity(FullScreenMode);
            TLPanel.SetOpacity(FullScreenMode);
            TRPanel.SetOpacity(FullScreenMode);
            BLPanel.SetOpacity(FullScreenMode);
            BRPanel.SetOpacity(FullScreenMode);
        }


    }
}
