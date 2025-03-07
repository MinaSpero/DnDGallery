using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using DnDGallery.ViewModels;
using DnDGallery.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DnDGallery.Models
{
    
    public class PanelSet : ObservableObject
    {   
        private PanelItem _centralPanel;
        private PanelItem _tlPanel;
        private PanelItem _trPanel;
        private PanelItem _blPanel;
        private PanelItem _brPanel;
        public PanelItem CentralPanel 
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

        public PanelSet() 
        { 
            CentralPanel = new PanelItem();
            TLPanel = new PanelItem();
            TRPanel = new PanelItem();
            BLPanel = new PanelItem();
            BRPanel = new PanelItem();
        }
    }
}
