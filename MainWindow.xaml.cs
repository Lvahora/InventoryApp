using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace InventoryApp;

public partial class MainWindow : Window
{
    private InventoryDbContext _db = null!;
    private ObservableCollection<InventoryItem> _items = new();
    private ICollectionView _view;

    public MainWindow()
    {
        InitializeComponent();
        _db = App.Db;
        LoadData();
    }

    private void LoadData()
    {
        _items.Clear();
        var dbItems = _db.InventoryItems.OrderBy(x => x.Id).ToList();
        foreach (var item in dbItems)
            _items.Add(item);

        _view = CollectionViewSource.GetDefaultView(_items);
        InventoryGrid.ItemsSource = _view;
        UpdateCount();
    }

    private void UpdateCount()
        => CountLabel.Text = $"📊 Записей: {_view.Cast<InventoryItem>().Count()} из 200";

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();

    private void ClearSearch_Click(object sender, RoutedEventArgs e)
    {
        SearchBox.Text = "";
        ApplyFilter();
        SearchBox.Focus();
    }

    private void ApplyFilter()
    {
        string query = SearchBox.Text.Trim().ToLower();
        string searchBy = (SearchByCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "All";

        _view.Filter = item =>
        {
            if (string.IsNullOrEmpty(query)) return true;
            var el = (InventoryItem)item;

            return searchBy switch
            {
                "LastName" => el.LastName.ToLower().Contains(query),
                "FirstName" => el.FirstName.ToLower().Contains(query),
                "InventoryNumber" => el.InventoryNumber.ToLower().Contains(query),
                "EquipmentType" => el.EquipmentType.ToLower().Contains(query),
                "Location" => el.Location.ToLower().Contains(query),
                "Cost" => el.Cost.ToString("N2").Contains(query),
                _ => el.LastName.ToLower().Contains(query) ||
                     el.FirstName.ToLower().Contains(query) ||
                     el.Patronymic.ToLower().Contains(query) ||
                     el.InventoryNumber.ToLower().Contains(query) ||
                     el.EquipmentType.ToLower().Contains(query) ||
                     el.Location.ToLower().Contains(query) ||
                     el.Cost.ToString().Contains(query)
            };
        };
        _view.Refresh();
        UpdateCount();
    }

    private void AddToDb_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(InputLastName.Text) ||
            string.IsNullOrWhiteSpace(InputFirstName.Text) ||
            string.IsNullOrWhiteSpace(InputInvNum.Text) ||
            string.IsNullOrWhiteSpace(InputCost.Text) ||
            string.IsNullOrWhiteSpace(InputLoc.Text))
        {
            MessageBox.Show("⚠️ Заполните все обязательные поля!", "Внимание",
                          MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!decimal.TryParse(InputCost.Text.Replace(",", "."), out decimal cost) || cost <= 0)
        {
            MessageBox.Show("❌ Введите корректную стоимость (число больше 0)", "Ошибка",
                          MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (_db.InventoryItems.Any(i => i.InventoryNumber == InputInvNum.Text.Trim()))
        {
            MessageBox.Show($"❌ Инвентарный номер \"{InputInvNum.Text.Trim()}\" уже существует!\n" +
                          "Каждому устройству присваивается уникальный номер.",
                          "Дубликат номера", MessageBoxButton.OK, MessageBoxImage.Error);
            InputInvNum.Focus();
            return;
        }

        var newItem = new InventoryItem
        {
            LastName = InputLastName.Text.Trim(),
            FirstName = InputFirstName.Text.Trim(),
            Patronymic = InputPatronymic.Text.Trim(),
            InventoryNumber = InputInvNum.Text.Trim(),
            EquipmentType = (InputType.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Другое",
            Cost = cost,
            Location = InputLoc.Text.Trim()
        };

        try
        {
            _db.InventoryItems.Add(newItem);
            _db.SaveChanges();

            _items.Add(newItem);
            _view.Refresh();
            UpdateCount();

            InputLastName.Clear();
            InputFirstName.Clear();
            InputPatronymic.Clear();
            InputInvNum.Clear();
            InputCost.Clear();
            InputLoc.Clear();
            InputType.SelectedIndex = 0;

            MessageBox.Show("✅ Запись успешно добавлена!", "Успех",
                          MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (DbUpdateException ex) when (ex.InnerException?.Message?.Contains("unique") == true)
        {
            MessageBox.Show("❌ Такой инвентарный номер уже существует в базе!",
                          "Ошибка уникальности", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"❌ Ошибка: {ex.Message}", "Ошибка",
                          MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void DeleteSelected_Click(object sender, RoutedEventArgs e)
    {
        if (InventoryGrid.SelectedItem is InventoryItem selected)
        {
            var res = MessageBox.Show(
                $"🗑️ Удалить запись?\n\n" +
                $"👤 {selected.FullName}\n" +
                $"🔢 {selected.InventoryNumber}\n" +
                $"🖥️ {selected.EquipmentType}\n" +
                $"💰 {selected.Cost:N2} ₽",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question,
                MessageBoxResult.No);

            if (res == MessageBoxResult.Yes)
            {
                try
                {
                    _db.InventoryItems.Remove(selected);
                    _db.SaveChanges();

                    _items.Remove(selected);
                    _view.Refresh();
                    UpdateCount();

                    MessageBox.Show("✅ Запись удалена", "Готово",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"❌ Ошибка: {ex.Message}", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        else
        {
            MessageBox.Show("👆 Выберите строку в таблице для удаления", "Внимание",
                          MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}