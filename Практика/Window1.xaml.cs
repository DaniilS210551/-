using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Практика
{
    public partial class Window1 : Window
    {
        private учебнаяEntities dbContext;
        private string currentUsername;
        private int currentUserId;
        private string currentRole;

        public Window1(string username, int userId, string role)
        {
            InitializeComponent();

            currentUsername = username;
            currentUserId = userId;
            currentRole = role;

            Loaded += Window1_Loaded;

            // Установка заголовка с информацией о пользователе
            lblWelcome.Content = $"🌿 Панель администратора - {username}";
            lblRole.Content = $"Роль: {role}";
            lblStatus.Content = $"Статус: Активен";
        }

        private void Window1_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                dbContext = new учебнаяEntities();
                LoadUsersData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadUsersData()
        {
            try
            {
                var users = dbContext.Пользователи.ToList();
                dgUsers.ItemsSource = users;
                lblUserCount.Content = $"Пользователей: {users.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке пользователей: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadUsersData();
            lblStatus.Content = "Статус: Данные обновлены";
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*",
                    DefaultExt = ".csv",
                    FileName = $"users_export_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
                };

                if (dialog.ShowDialog() == true)
                {
                    var users = dbContext.Пользователи.ToList();
                    using (var writer = new StreamWriter(dialog.FileName))
                    {
                        writer.WriteLine("ID;Логин;ФИО;Роль");
                        foreach (var user in users)
                        {
                            writer.WriteLine($"{user.id};{user.логин};{user.фио};{user.роль}");
                        }
                    }
                    MessageBox.Show($"Данные экспортированы в файл: {dialog.FileName}", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnChangePassword_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция смены пароля будет реализована позже", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти?", "Выход",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                this.Close();
            }
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                dgUsers.ItemsSource = dbContext.Пользователи.ToList();
                return;
            }

            string searchText = txtSearch.Text.ToLower();
            var filteredUsers = dbContext.Пользователи
                .Where(u => u.логин.ToLower().Contains(searchText) ||
                           u.фио.ToLower().Contains(searchText) ||
                           u.роль.ToLower().Contains(searchText))
                .ToList();

            dgUsers.ItemsSource = filteredUsers;
            lblStatus.Content = $"Найдено: {filteredUsers.Count} пользователей";
        }

        private void BtnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = "";
            LoadUsersData();
        }

        private void DgUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgUsers.SelectedItem is Пользователи selectedUser)
            {
                lblSelectedUser.Content = $"Выбран: {selectedUser.фио} ({selectedUser.логин})";
            }
            else
            {
                lblSelectedUser.Content = "Выбран: -";
            }
        }

        private void BtnEditUser_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem is Пользователи selectedUser)
            {
                MessageBox.Show($"Редактирование пользователя: {selectedUser.фио}\nФункция будет реализована позже",
                    "Редактирование", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Выберите пользователя для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDeleteUser_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem is Пользователи selectedUser)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить пользователя:\n{selectedUser.фио} ({selectedUser.логин})?",
                    "Удаление пользователя", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        dbContext.Пользователи.Remove(selectedUser);
                        dbContext.SaveChanges();
                        LoadUsersData();
                        MessageBox.Show("Пользователь удален", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите пользователя для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnAddUser_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNewLogin.Text) ||
                string.IsNullOrWhiteSpace(txtNewPassword.Password) ||
                string.IsNullOrWhiteSpace(txtNewFIO.Text) ||
                cmbNewRole.SelectedItem == null)
            {
                MessageBox.Show("Заполните все поля", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var newUser = new Пользователи
                {
                    логин = txtNewLogin.Text,
                    пароль = txtNewPassword.Password,
                    фио = txtNewFIO.Text,
                    роль = (cmbNewRole.SelectedItem as ComboBoxItem)?.Content.ToString()
                };

                dbContext.Пользователи.Add(newUser);
                dbContext.SaveChanges();

                // Очистка полей
                txtNewLogin.Text = "";
                txtNewPassword.Password = "";
                txtNewFIO.Text = "";
                cmbNewRole.SelectedIndex = -1;

                LoadUsersData();
                MessageBox.Show("Новый пользователь добавлен", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении пользователя: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            dbContext?.Dispose();
        }
    }
}