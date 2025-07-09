using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using System;
using System.IO;

namespace DungeonGallery;

public partial class HelpView : Window
{
    public HelpView()
    {
        InitializeComponent();

        string helpPath = "README.md";
        string helpText;
        try
        {
            helpText = File.ReadAllText(helpPath);
        }
        catch (Exception ex)
        {
            helpText = $"# Файл {helpPath} отсутствует.";
        }

        MdViewer.Markdown = helpText;
    }
}