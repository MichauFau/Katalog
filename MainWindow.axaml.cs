using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Avalonia.Controls;

namespace Katalog;

public class CatalogItem
{
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Year { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public override string ToString() => $"{Title} ({Category}, {Year})";
}

public partial class MainWindow : Window
{
    private const string DataFilePath = "dane/pozycje.txt";
    private readonly List<CatalogItem> _items = new();

    public MainWindow()
    {
        InitializeComponent();
        LoadItems();
    }

    private void LoadItems()
    {
        _items.Clear();
        try
        {
            if (File.Exists(DataFilePath))
            {
                var lines = File.ReadAllLines(DataFilePath, Encoding.UTF8);
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    var parts = line.Split('|');
                    _items.Add(new CatalogItem
                    {
                        Title = parts.Length > 0 ? parts[0].Trim() : string.Empty,
                        Category = parts.Length > 1 ? parts[1].Trim() : string.Empty,
                        Year = parts.Length > 2 ? parts[2].Trim() : string.Empty,
                        Description = parts.Length > 3 ? parts[3].Trim() : string.Empty
                    });
                }
            }

            ItemsListBox.ItemsSource = null;
            ItemsListBox.ItemsSource = _items;
            StatusTextBlock.Text = $"Wczytano pozycji: {_items.Count}";
        }
        catch (Exception ex)
        {
            StatusTextBlock.Text = $"Błąd odczytu pliku: {ex.Message}";
        }
    }
}
