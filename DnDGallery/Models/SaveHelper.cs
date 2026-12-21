using DungeonGallery.Models;
using System;
using System.Collections.Generic;

namespace DungeonGallery.Models
{
    public class SaveItem
    {
        public string Name { get; set; }
        public List<string> PanelPaths { get; set; }
    }


    public static class SaveHelper
    {
        public static SaveItem CreateSaveData(PanelSet panelSet)
        {
            SaveItem saveItem = new SaveItem();
            saveItem.Name = panelSet.Name;

            saveItem.PanelPaths = new List<string>();
            foreach (var panel in panelSet.Panels)
            {
               saveItem.PanelPaths.Add(panel.Path);
            }

            return saveItem;
        }


        public static bool SomePathAreUri(SaveItem saveItem)
        {
            bool result = false;

            foreach (var panel in saveItem.PanelPaths)
            {
                result = result || PathIsUri(panel);
            }

            return result;
        }

        public static bool SomePathArePasted(SaveItem saveItem)
        {
            bool result = false;

            foreach (var panel in saveItem.PanelPaths)
            {
                result = result || panel == "📋";
            }

            return result;
        }

        public static bool PathIsUri(string path)
        {
            return Uri.IsWellFormedUriString(path, UriKind.Absolute);
        }

        public static bool PathIsPasted(string path)
        {
            return path == "📋";
        }
    }
}
