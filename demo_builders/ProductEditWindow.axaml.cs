using Avalonia.Controls;
using Avalonia.Platform.Storage;
using demo_builders.Models;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace demo_builders;

public partial class ProductEditWindow : Window
{
    private readonly User _user;
    private readonly Product? _editingProduct;
    private string? _newImageFullPath;
    private string? _oldImageFullPath;

    public ProductEditWindow()
    {
        InitializeComponent();
    }

    public ProductEditWindow(User user, Product? product)
    {
        InitializeComponent();
        _user = user;
        _editingProduct = product;
        LoadComboBoxes();
        if (product != null)
        {
            LoadProductData(product);
        }
        else
        {
            SetPlaceholderImage();
        }
    }

    private void LoadComboBoxes()
    {
        using var context = new PostgresContext();
        CategoryCombo.ItemsSource = context.Categories.ToList();
        ManufacturerCombo.ItemsSource = context.Manufacturers.ToList();
        SupplierCombo.ItemsSource = context.Suppliers.ToList();
    }

    private void LoadProductData(Product product)
    {
        IdTextBox.Text = product.ProductId.ToString();
        ArticleTextBox.Text = product.Article;
        NameTextBox.Text = product.ProductName;
        DescriptionTextBox.Text = product.Description;
        CostTextBox.Text = product.Cost.ToString("0.00");
        UnitTextBox.Text = product.Unit;
        CountTextBox.Text = product.Count.ToString();
        DiscountTextBox.Text = product.Discount.ToString();
        if (CategoryCombo.ItemsSource is IEnumerable<Category> categories)
            CategoryCombo.SelectedItem = categories.FirstOrDefault(c => c.CategoryId == product.CategoryId);
        if (ManufacturerCombo.ItemsSource is IEnumerable<Manufacturer> manufacturers)
            ManufacturerCombo.SelectedItem = manufacturers.FirstOrDefault(m => m.ManufacturerId == product.ManufacturerId);
        if (SupplierCombo.ItemsSource is IEnumerable<Supplier> suppliers)
            SupplierCombo.SelectedItem = suppliers.FirstOrDefault(s => s.SupplierId == product.SupplierId);
        if (!string.IsNullOrEmpty(product.ImagePath))
        {
            string fullPath = AppDomain.CurrentDomain.BaseDirectory + product.ImagePath;
            if (File.Exists(fullPath))
            {
                _oldImageFullPath = fullPath;
                ProductImage.Source = new Avalonia.Media.Imaging.Bitmap(fullPath);
                return;
            }
        }
        SetPlaceholderImage();
    }

    private void SetPlaceholderImage()
    {
        string placeholder = AppDomain.CurrentDomain.BaseDirectory + "images/picture.png";
        if (File.Exists(placeholder))
            ProductImage.Source = new Avalonia.Media.Imaging.Bitmap(placeholder);
    }

    private async void LoadImage_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var topLevel = GetTopLevel(this);
        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Выберите изображение",
            AllowMultiple = false,
            FileTypeFilter = new[] { new FilePickerFileType("Images") { Patterns = new[] { "*.jpg", "*.jpeg", "*.png" } } }
        });
        if (files.Count == 0) return;

        string tempPath = files[0].Path.LocalPath;
        string imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
        if (!Directory.Exists(imagesDir))
            Directory.CreateDirectory(imagesDir);

        string ext = Path.GetExtension(tempPath);
        string newFileName = Guid.NewGuid().ToString() + ext;
        string destPath = Path.Combine(imagesDir, newFileName);
        File.Copy(tempPath, destPath, true);

        _newImageFullPath = destPath;
        ProductImage.Source = new Avalonia.Media.Imaging.Bitmap(destPath);
    }

    private async void Save_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(ArticleTextBox.Text))
        {
            await ShowError("Артикул не может быть пустым.");
            return;
        }
        if (string.IsNullOrWhiteSpace(NameTextBox.Text))
        {
            await ShowError("Введите наименование товара.");
            return;
        }
        if (string.IsNullOrWhiteSpace(UnitTextBox.Text))
        {
            await ShowError("Укажите единицу измерения.");
            return;
        }
        if (!decimal.TryParse(CostTextBox.Text, out decimal cost) || cost < 0)
        {
            await ShowError("Цена должна быть положительным числом (можно с сотыми).");
            return;
        }
        if (!int.TryParse(CountTextBox.Text, out int count) || count < 0)
        {
            await ShowError("Количество не может быть отрицательным.");
            return;
        }
        if (!int.TryParse(DiscountTextBox.Text, out int discount) || discount < 0 || discount > 100)
        {
            await ShowError("Скидка должна быть от 0 до 100.");
            return;
        }
        if (CategoryCombo.SelectedItem == null)
        {
            await ShowError("Выберите категорию товара.");
            return;
        }
        if (ManufacturerCombo.SelectedItem == null)
        {
            await ShowError("Выберите производителя.");
            return;
        }
        if (SupplierCombo.SelectedItem == null)
        {
            await ShowError("Выберите поставщика.");
            return;
        }

        using var context = new PostgresContext();
        bool articleExists;
        if (_editingProduct == null)
        {
            articleExists = context.Products.Any(p => p.Article == ArticleTextBox.Text.Trim());
        }
        else
        {
            articleExists = context.Products.Any(p => p.Article == ArticleTextBox.Text.Trim() && p.ProductId != _editingProduct.ProductId);
        }
        if (articleExists)
        {
            await ShowError("Товар с таким артикулом уже существует.");
            return;
        }

        Product productToSave;
        bool isNew = (_editingProduct == null);
        if (isNew)
        {
            productToSave = new Product();
            context.Products.Add(productToSave);
        }
        else
        {
            productToSave = context.Products.First(p => p.ProductId == _editingProduct.ProductId);
        }

        productToSave.Article = ArticleTextBox.Text.Trim();
        productToSave.ProductName = NameTextBox.Text.Trim();
        productToSave.Description = DescriptionTextBox.Text?.Trim() ?? "";
        productToSave.Cost = cost;
        productToSave.Unit = UnitTextBox.Text.Trim();
        productToSave.Count = count;
        productToSave.Discount = discount;

        if (CategoryCombo.SelectedItem is Category cat)
            productToSave.CategoryId = cat.CategoryId;
        if (ManufacturerCombo.SelectedItem is Manufacturer man)
            productToSave.ManufacturerId = man.ManufacturerId;
        if (SupplierCombo.SelectedItem is Supplier sup)
            productToSave.SupplierId = sup.SupplierId;

        if (_newImageFullPath != null)
        {
            if (!isNew && _oldImageFullPath != null && File.Exists(_oldImageFullPath))
            {
                string placeholderFull = AppDomain.CurrentDomain.BaseDirectory + "images/picture.png";
                if (_oldImageFullPath != placeholderFull)
                    File.Delete(_oldImageFullPath);
            }
            string relativePath = Path.GetRelativePath(AppDomain.CurrentDomain.BaseDirectory, _newImageFullPath);
            productToSave.ImagePath = relativePath;
        }
        else if (isNew)
        {
            productToSave.ImagePath = "images/picture.png";
        }

        await context.SaveChangesAsync();
        await ShowInfo("Товар сохранён.");
        var win = new CatalogWindow(_user);
        win.Show();
        Close();
    }

    private async void Delete_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_editingProduct == null) return;
        using var context = new PostgresContext();
        bool inOrder = context.OrderProducts.Any(op => op.ProductId == _editingProduct.ProductId);
        if (inOrder)
        {
            await ShowError("Нельзя удалить товар, который присутствует в заказе.");
            return;
        }
        var confirm = await MessageBoxManager.GetMessageBoxStandard("Подтверждение", "Удалить товар?", ButtonEnum.YesNo).ShowWindowDialogAsync(this);
        if (confirm != ButtonResult.Yes) return;
        var product = context.Products.Find(_editingProduct.ProductId);
        if (product != null)
        {
            if (!string.IsNullOrEmpty(product.ImagePath))
            {
                string fullPath = AppDomain.CurrentDomain.BaseDirectory + product.ImagePath;
                string placeholderFull = AppDomain.CurrentDomain.BaseDirectory + "images/picture.png";
                if (File.Exists(fullPath) && fullPath != placeholderFull)
                    File.Delete(fullPath);
            }
            context.Products.Remove(product);
            await context.SaveChangesAsync();
            await ShowInfo("Товар удалён.");
        }
        var win = new CatalogWindow(_user);
        win.Show();
        Close();
    }

    public void Cancel_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var win = new CatalogWindow(_user);
        win.Show();
        Close();
    }

    private async Task ShowError(string message)
    {
        var msg = MessageBoxManager.GetMessageBoxStandard("Ошибка", message, ButtonEnum.Ok);
        await msg.ShowWindowDialogAsync(this);
    }

    private async Task ShowInfo(string message)
    {
        var msg = MessageBoxManager.GetMessageBoxStandard("Информация", message, ButtonEnum.Ok);
        await msg.ShowWindowDialogAsync(this);
    }
}