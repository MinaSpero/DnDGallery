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
        public List<string> PanelPaths { get; set; }
    }


    public static class SaveEngine
    {
        public static SaveItem CreateSaveData(PanelSet panelSet)
        {
            SaveItem saveItem = new SaveItem();
            saveItem.Name = panelSet.Name;

            saveItem.PanelPaths = new List<string>();
            for (int i = 0; i < 5; i++)
            {
               saveItem.PanelPaths.Add(panelSet.Panels[i].Path);
            }

            return saveItem;
        }

        public static void LoadScene(string path)
        {

        }

        public static bool SomePathAreUri(SaveItem saveItem)
        {
            bool result = false;

            for (int i = 0; i < 5; i++)
            {
                result = result || PathIsUri(saveItem.PanelPaths[i]);
            }

            return result;
        }

        public static bool PathIsUri(string path)
        {
            return Uri.IsWellFormedUriString(path, UriKind.Absolute);
        }
    }
}
