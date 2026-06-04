using Avalonia.Controls;
using demo_builders.Models;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace demo_builders;

public partial class OrderEditWindow : Window
{
    private readonly User _currentUser;
    private readonly Order? _editingOrder;

    public OrderEditWindow()
    {
        InitializeComponent();
    }

    public OrderEditWindow(User user, Order? order)
    {
        InitializeComponent();
        _currentUser = user;
        _editingOrder = order;
        LoadComboBoxes();
        if (order != null)
            LoadOrderData(order);
    }

    private void LoadComboBoxes()
    {
        using var context = new PostgresContext();
        StatusCombo.ItemsSource = context.Statuses.ToList();
        PvzCombo.ItemsSource = context.Pvzs.ToList();
        UserCombo.ItemsSource = context.Users.ToList();
    }

    private void LoadOrderData(Order order)
    {
        CodeTextBox.Text = order.Code;
        DateOrderPicker.SelectedDate = order.DateOrder.ToDateTime(TimeOnly.MinValue);
        DateDeliveryPicker.SelectedDate = order.DateDelivery.ToDateTime(TimeOnly.MinValue);
        if (StatusCombo.ItemsSource is System.Collections.IEnumerable statuses)
            StatusCombo.SelectedItem = statuses.Cast<Status>().FirstOrDefault(s => s.StatusId == order.StatusId);
        if (PvzCombo.ItemsSource is System.Collections.IEnumerable pvzs)
            PvzCombo.SelectedItem = pvzs.Cast<Pvz>().FirstOrDefault(p => p.PvzId == order.PvzId);
        if (UserCombo.ItemsSource is System.Collections.IEnumerable users)
            UserCombo.SelectedItem = users.Cast<User>().FirstOrDefault(u => u.UserId == order.UserId);
    }

    private async void Save_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(CodeTextBox.Text))
        {
            await ShowError("Введите артикул (код заказа).");
            return;
        }
        if (DateOrderPicker.SelectedDate == null)
        {
            await ShowError("Выберите дату заказа.");
            return;
        }
        if (DateDeliveryPicker.SelectedDate == null)
        {
            await ShowError("Выберите дату доставки.");
            return;
        }
        if (StatusCombo.SelectedItem == null)
        {
            await ShowError("Выберите статус заказа.");
            return;
        }
        if (PvzCombo.SelectedItem == null)
        {
            await ShowError("Выберите адрес пункта выдачи.");
            return;
        }
        if (UserCombo.SelectedItem == null)
        {
            await ShowError("Выберите пользователя.");
            return;
        }
        var dateOrder = DateOrderPicker.SelectedDate.Value;
        var dateDelivery = DateDeliveryPicker.SelectedDate.Value;
        if (dateDelivery < dateOrder)
        {
            await ShowError("Дата доставки не может быть раньше даты заказа.");
            return;
        }
        using var context = new PostgresContext();
        Order orderToSave;
        bool isNew = (_editingOrder == null);
        if (isNew)
        {
            orderToSave = new Order();
            context.Orders.Add(orderToSave);
        }
        else
        {
            orderToSave = context.Orders
                .Include(o => o.Status)
                .Include(o => o.Pvz)
                .First(o => o.OrderId == _editingOrder.OrderId);
        }
        orderToSave.Code = CodeTextBox.Text.Trim();
        orderToSave.DateOrder = DateOnly.FromDateTime(dateOrder);
        orderToSave.DateDelivery = DateOnly.FromDateTime(dateDelivery);
        if (StatusCombo.SelectedItem is Status status)
            orderToSave.StatusId = status.StatusId;
        if (PvzCombo.SelectedItem is Pvz pvz)
            orderToSave.PvzId = pvz.PvzId;
        if (UserCombo.SelectedItem is User user)
            orderToSave.UserId = user.UserId;
        await context.SaveChangesAsync();
        await ShowInfo("Заказ сохранён.");
        Close();
    }

    private async void Delete_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_editingOrder == null) return;
        using var context = new PostgresContext();
        bool hasProducts = context.OrderProducts.Any(op => op.OrderId == _editingOrder.OrderId);
        if (hasProducts)
        {
            await ShowError("Нельзя удалить заказ, в котором есть товары. Сначала удалите товары из заказа.");
            return;
        }
        var confirm = await MessageBoxManager.GetMessageBoxStandard("Подтверждение", "Удалить заказ?", ButtonEnum.YesNo).ShowWindowDialogAsync(this);
        if (confirm != ButtonResult.Yes) return;
        var order = context.Orders.Find(_editingOrder.OrderId);
        if (order != null)
        {
            context.Orders.Remove(order);
            await context.SaveChangesAsync();
            await ShowInfo("Заказ удалён.");
        }
        Close();
    }

    private void Cancel_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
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