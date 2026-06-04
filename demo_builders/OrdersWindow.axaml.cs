using Avalonia.Controls;
using demo_builders.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace demo_builders;

public partial class OrdersWindow : Window
{
    public readonly User _currentUser;

    public OrdersWindow()
    {
        InitializeComponent();
    }

    public OrdersWindow(User user)
    {
        InitializeComponent();
        _currentUser = user;
        LoadOrders();
        if (_currentUser.RoleId != 1)
        {
            AddOrderButton.IsVisible = false;
            OrdersListBox.DoubleTapped -= OrdersListBox_DoubleTapped;
        }
    }

    public void LoadOrders()
    {
        using var context = new PostgresContext();
        var orders = context.Orders
            .Include(o => o.Status)
            .Include(o => o.Pvz)
            .Include(o => o.User)
            .OrderByDescending(o => o.OrderId)
            .ToList();
        OrdersListBox.ItemsSource = orders;
    }

    public void AddOrder_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var editWindow = new OrderEditWindow(_currentUser, null);
        editWindow.Closed += (s, args) => LoadOrders();
        editWindow.Show();
    }

    public void OrdersListBox_DoubleTapped(object? sender, Avalonia.Input.TappedEventArgs e)
    {
        if (OrdersListBox.SelectedItem is Order order)
        {
            var editWindow = new OrderEditWindow(_currentUser, order);
            editWindow.Closed += (s, args) => LoadOrders();
            editWindow.Show();
        }
    }

    public void Back_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var catalog = new CatalogWindow(_currentUser);
        catalog.Show();
        Close();
    }
}