using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using demo_builders.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace demo_builders;

public partial class CatalogWindow : Window
{
    public User _user;
    public CatalogWindow()
    {
        InitializeComponent();
    }

    public CatalogWindow(User user)
    {
        InitializeComponent();
        _user = user;
        var context = new PostgresContext();
        var products = context.Products.Include(x => x.Category)
            .Include(x => x.Supplier)
            .Include(x => x.Manufacturer);
        DataContext = new { Products = products };
        FioBox.Text = _user.Fio;
        LoadData();
        ConfigureAccessByRole();
    }

    public void ConfigureAccessByRole()
    {
        AddProductButton.IsVisible = false;
        OrdersButton.IsVisible = false;

        if (_user.RoleId == 1) // Администратор
        {
            AddProductButton.IsVisible = true;
            OrdersButton.IsVisible = true;
            // Двойной клик для редактирования товара разрешён
            ProductList.DoubleTapped += ProductList_DoubleTapped;
        }
        else if (_user.RoleId == 2) // Менеджер
        {
            OrdersButton.IsVisible = true;
            // Двойной клик запрещаем
            ProductList.DoubleTapped -= ProductList_DoubleTapped;
        }
        else // Клиент
        {
            // Все кнопки скрыты
            SortPanel.IsVisible = false;
            SearchTxtBox.IsVisible = false;
            ProductList.DoubleTapped -= ProductList_DoubleTapped;
        }
    }

    public void LoadData()
    {
        var context = new PostgresContext();
        List<Manufacturer> manuf = new List<Manufacturer>();
        manuf.Add(new Manufacturer
        {
            ManufacturerId = 0,
            ManufacturerName = "Все производители"
        });
        var manufacturers = context.Manufacturers.ToList();
        foreach (var manufac in manufacturers)
        {
            manuf.Add(manufac);
        }
        SortManufCombo.ItemsSource = manuf;
    }

    public void ApplyFilters()
    {
        var context = new PostgresContext();
        string search = "";
        var products = context.Products.Include(x => x.Manufacturer)
            .Include(x => x.Supplier)
            .Include(x => x.Category).ToList();
        if (SearchTxtBox?.Text?.Trim() != "" && SearchTxtBox?.Text?.Trim() != null)
        {
            search = SearchTxtBox.Text.Trim().ToLower();
            products = products.Where(x => x.Unit.ToLower().Contains(search) ||
                                      x.Supplier.SupplierName.ToLower().Contains(search) ||
                                      x.Manufacturer.ManufacturerName.ToLower().Contains(search) ||
                                      x.Article.ToLower().Contains(search) ||
                                      x.ProductName.ToLower().Contains(search) ||
                                      x.Category.CategoryName.ToLower().Contains(search) ||
                                      x.Description.ToLower().Contains(search)).ToList();
        }

        if (SortCost.SelectedIndex == 0)
        {
            products = products.OrderBy(x => x.Cost).ToList();
        }
        else if (SortCost.SelectedIndex == 1)
        {
            products = products.OrderByDescending(x => x.Cost).ToList();
        }

        if (SortCount.SelectedIndex == 0)
        {
            products = products.OrderBy(x => x.Count).ToList();
        }
        else if (SortCount.SelectedIndex == 1)
        {
            products = products.OrderByDescending(x => x.Count).ToList();
        }

        if (SortDiscount.SelectedIndex == 0)
        {
            products = products.OrderBy(x => x.Discount).ToList();
        }
        else if (SortDiscount.SelectedIndex == 1)
        {
            products = products.OrderByDescending(x => x.Discount).ToList();
        }

        if (SortManufCombo.SelectedIndex > 0)
        {
            products = products.Where(x => x.ManufacturerId == context.Manufacturers.Where(x => x.ManufacturerId == SortManufCombo.SelectedIndex + 1).Select(x => x.ManufacturerId).FirstOrDefault()).ToList();
        }

        ProductList.ItemsSource = products;

    }

    private void Exit_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var win = new MainWindow();
        win.Show();
        Close();
    }

    private void SortChanged(object? sender, SelectionChangedEventArgs e)
    {
        ApplyFilters();
    }

    private void SearchTxtBox_KeyUp(object? sender, Avalonia.Input.KeyEventArgs e)
    {
        ApplyFilters();
    }

    private void SortManufCombo_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        ApplyFilters();
    }

    private void SortDiscount_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        ApplyFilters();
    }

    private void SortCost_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        ApplyFilters();
    }

    private void SortCount_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        ApplyFilters();
    }

    private void AddProduct_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var editWindow = new ProductEditWindow(_user, null);
        editWindow.Show();
        Close();
    }

    private void ProductList_DoubleTapped(object? sender, Avalonia.Input.TappedEventArgs e)
    {
        if (ProductList.SelectedItem is Product product)
        {
            var editWindow = new ProductEditWindow(_user, product);
            editWindow.Show();
            Close();
        }
    }

    private void Orders_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var win = new OrdersWindow(_user);
        win.Show();
        Close();
    }
}