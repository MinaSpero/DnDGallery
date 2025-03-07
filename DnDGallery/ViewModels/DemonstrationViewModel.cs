using DnDGallery.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        public DemonstrationViewModel(PanelSet panelSet)
        {
            PanelSet = panelSet;
        }
    }
}
