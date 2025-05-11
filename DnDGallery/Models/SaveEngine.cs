using Avalonia.Controls;
using DnDGallery.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.IO;
using MsBox.Avalonia.Enums;
using MsBox.Avalonia.Models;
using MsBox.Avalonia;

namespace DungeonGallery.Models
{
    public class SaveItem
    {
        public string Name { get; set; }
        public string CCPanelPath { get; set; }
        public string TLPanelPath { get; set; }
        public string TRPanelPath { get; set; }
        public string BLPanelPath { get; set; }
        public string BRPanelPath { get; set; }
    }


    public static class SaveEngine
    {
        public static SaveItem CreateSaveData(PanelSet panelSet)
        {
            SaveItem saveItem = new SaveItem();
            saveItem.Name = panelSet.Name;
            saveItem.CCPanelPath = panelSet.CCPanel.Path;
            saveItem.TLPanelPath = panelSet.TLPanel.Path;
            saveItem.TRPanelPath = panelSet.TRPanel.Path;
            saveItem.BLPanelPath = panelSet.BLPanel.Path;
            saveItem.BRPanelPath = panelSet.BRPanel.Path;

            
                

            return saveItem;
        }

        public static void LoadScene(string path)
        {

        }

        public static bool SomePathAreUri(SaveItem saveItem)
        {
            return (
                PathIsUri(saveItem.CCPanelPath) ||
                PathIsUri(saveItem.TLPanelPath) ||
                PathIsUri(saveItem.TRPanelPath) ||
                PathIsUri(saveItem.BLPanelPath) ||
                PathIsUri(saveItem.BRPanelPath)
                );
        }

        public static bool PathIsUri(string path)
        {
            return Uri.IsWellFormedUriString(path, UriKind.Absolute);
        }
    }
}
