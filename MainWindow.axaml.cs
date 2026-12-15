using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;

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

    private void ShowScreen(Control screen)
    {
        ItemsListBox.IsVisible = screen == ItemsListBox;
        DetailsPanel.IsVisible = screen == DetailsPanel;
        AddPanel.IsVisible = screen == AddPanel;
    }

    private void OnDetailsClick(object? sender, RoutedEventArgs e)
    {
        if (ItemsListBox.SelectedItem is not CatalogItem item)
        {
            StatusTextBlock.Text = "Wybierz pozycję z listy, aby zobaczyć szczegóły.";
            return;
        }

        DetailTitleText.Text = item.Title;
        DetailCategoryText.Text = $"Kategoria: {item.Category}";
        DetailYearText.Text = $"Rok: {item.Year}";
        DetailDescriptionText.Text = item.Description;
        ShowScreen(DetailsPanel);
    }

    private void OnBackToListClick(object? sender, RoutedEventArgs e)
    {
        ShowScreen(ItemsListBox);
    }

    private void OnAddScreenClick(object? sender, RoutedEventArgs e)
    {
        TitleInput.Text = string.Empty;
        CategoryInput.Text = string.Empty;
        YearInput.Text = string.Empty;
        DescriptionInput.Text = string.Empty;
        ShowScreen(AddPanel);
    }

    private void OnSaveItemClick(object? sender, RoutedEventArgs e)
    {
        var title = TitleInput.Text?.Trim() ?? string.Empty;
        var category = CategoryInput.Text?.Trim() ?? string.Empty;
        var year = YearInput.Text?.Trim() ?? string.Empty;
        var description = (DescriptionInput.Text?.Trim() ?? string.Empty).Replace("\r\n", " ").Replace("\n", " ");

        if (string.IsNullOrWhiteSpace(title))
        {
            StatusTextBlock.Text = "Tytuł nie może być pusty.";
            return;
        }

        try
        {
            Directory.CreateDirectory("dane");
            var line = $"{title} | {category} | {year} | {description}{Environment.NewLine}";
            File.AppendAllText(DataFilePath, line, new UTF8Encoding(false));
            LoadItems();
            ShowScreen(ItemsListBox);
            StatusTextBlock.Text = $"Dodano pozycję: {title}";
        }
        catch (Exception ex)
        {
            StatusTextBlock.Text = $"Błąd zapisu pliku: {ex.Message}";
        }
    }

    private void OnCountClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (!File.Exists(DataFilePath))
            {
                CountResultText.Text = "Liczba pozycji: 0";
                return;
            }

            var lines = File.ReadAllLines(DataFilePath, Encoding.UTF8);
            var count = 0;
            foreach (var line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                    count++;
            }

            CountResultText.Text = $"Liczba pozycji: {count}";
        }
        catch (Exception ex)
        {
            StatusTextBlock.Text = $"Błąd zliczania pozycji: {ex.Message}";
        }
    }
}
