using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Практика
{
    public partial class Window2 : Window
    {
        private учебнаяEntities dbContext;
        private string currentUserRole;

        public Window2(string username, int userId, string role)
        {
            InitializeComponent();
            currentUserRole = role;
            Loaded += Window2_Loaded;

            // Можно добавить отображение информации о пользователе
            this.Title = $"Товары - {username} ({role})";
        }

        private void Window2_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Инициализация контекста БД
                dbContext = new учебнаяEntities();

                // Загрузка данных о товарах
                LoadProductsData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadProductsData()
        {
            try
            {
                // Получаем данные из таблицы Товары
                var products = dbContext.Товары.ToList();

                // Устанавливаем источник данных для DataGrid
                DGridКлиенты.ItemsSource = products;

                // Можно добавить информацию о количестве товаров
                this.Title += $" - Товаров: {products.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке товаров: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обновить данные (например, по кнопке "Обновить")
        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadProductsData();
        }

        // Фильтрация данных
        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                // Если строка поиска пуста, показываем все товары
                DGridКлиенты.ItemsSource = dbContext.Товары.ToList();
            }
            else
            {
                // Фильтруем товары по различным полям
                string searchText = txtSearch.Text.ToLower();
                var filteredProducts = dbContext.Товары
                    .Where(p =>
                        p.артикул.ToLower().Contains(searchText) ||
                        p.наименование.ToLower().Contains(searchText) ||
                        p.производитель.ToLower().Contains(searchText) ||
                        p.категория.ToLower().Contains(searchText) ||
                        p.описание.ToLower().Contains(searchText))
                    .ToList();

                DGridКлиенты.ItemsSource = filteredProducts;
            }
        }

        // Сортировка по цене (от дешевых к дорогим)
        private void BtnSortPriceAsc_Click(object sender, RoutedEventArgs e)
        {
            var sortedProducts = dbContext.Товары
                .OrderBy(p => p.стоимость)
                .ToList();
            DGridКлиенты.ItemsSource = sortedProducts;
        }

        // Сортировка по цене (от дорогих к дешевым)
        private void BtnSortPriceDesc_Click(object sender, RoutedEventArgs e)
        {
            var sortedProducts = dbContext.Товары
                .OrderByDescending(p => p.стоимость)
                .ToList();
            DGridКлиенты.ItemsSource = sortedProducts;
        }

        // Сортировка по количеству на складу
        private void BtnSortQuantity_Click(object sender, RoutedEventArgs e)
        {
            var sortedProducts = dbContext.Товары
                .OrderByDescending(p => p.кол_во_на_складе)
                .ToList();
            DGridКлиенты.ItemsSource = sortedProducts;
        }

        // Показать только товары со скидкой
        private void BtnShowDiscounted_Click(object sender, RoutedEventArgs e)
        {
            var discountedProducts = dbContext.Товары
                .Where(p => p.действующая_скидка > 0)
                .OrderByDescending(p => p.действующая_скидка)
                .ToList();
            DGridКлиенты.ItemsSource = discountedProducts;
        }

        // Показать все товары (сброс фильтров)
        private void BtnShowAll_Click(object sender, RoutedEventArgs e)
        {
            LoadProductsData();
            txtSearch.Text = "";
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            dbContext?.Dispose();
        }
    }
}