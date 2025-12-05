using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Практика
{
    public partial class MainWindow : Window
    {
        // Контекст базы данных
        private учебнаяEntities dbContext;
        private int failedLoginAttempts = 0;
        private const int MAX_LOGIN_ATTEMPTS = 3;

        public object MainGrid { get; private set; }

        public MainWindow()
        {
            InitializeComponent();

            // Инициализация контекста БД
            InitializeDatabase();

            // Устанавливаем фокус на поле логина при загрузке окна
            Loaded += (s, e) => txtUsername.Focus();

            // Обработка нажатия клавиш
            this.KeyDown += Window_KeyDown;
        }

        private void InitializeDatabase()
        {
            try
            {
                dbContext = new учебнаяEntities();

                // Проверка подключения к БД
                int userCount = dbContext.Пользователи.Count();
                Console.WriteLine($"В БД найдено {userCount} пользователей");

                // Если БД пуста, показываем предупреждение
                if (userCount == 0)
                {
                    ShowWarning("База данных пуста. Обратитесь к администратору.");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка подключения к базе данных: {ex.Message}");
                // В случае ошибки БД, разрешаем только гостевой вход
                SetLoginControlsEnabled(false);
            }
        }

        private void SetLoginControlsEnabled(bool enabled)
        {
            btnLogin.IsEnabled = enabled;
            txtUsername.IsEnabled = enabled;
            txtPassword.IsEnabled = enabled;
        }

        // Обработчик кнопки входа
        private void btnLogin_Click_1(object sender, RoutedEventArgs e)
        {
            string login = txtUsername.Text.Trim();

            // Проверка заполнения полей
            if (string.IsNullOrWhiteSpace(login))
            {
                ShowWarning("Введите логин", "Поле не заполнено");
                txtUsername.Focus();
                return;
            }

            if (txtPassword.Password.Length == 0)
            {
                ShowWarning("Введите пароль", "Поле не заполнено");
                txtPassword.Focus();
                return;
            }

            // Проверка блокировки входа
            if (failedLoginAttempts >= MAX_LOGIN_ATTEMPTS)
            {
                ShowError($"Превышено количество попыток входа ({MAX_LOGIN_ATTEMPTS}).\nПопробуйте позже или войдите как гость.",
                    "Доступ заблокирован");
                return;
            }

            try
            {
                // Временное отключение кнопки для предотвращения повторных нажатий
                btnLogin.IsEnabled = false;
                Mouse.OverrideCursor = Cursors.Wait;

                // Поиск пользователя в БД
                Пользователи user = dbContext.Пользователи
                    .FirstOrDefault(u => u.логин == login && u.пароль == txtPassword.Password);

                if (user != null)
                {
                    // Сброс счетчика неудачных попыток
                    failedLoginAttempts = 0;

                    // Обновление времени последнего входа (если поле существует)
                    try
                    {
                        var property = user.GetType().GetProperty("последний_вход");
                        if (property != null && property.CanWrite)
                        {
                            property.SetValue(user, DateTime.Now);
                            dbContext.SaveChanges();
                        }
                    }
                    catch
                    {
                        // Игнорируем ошибку обновления времени входа
                    }

                    // Успешная авторизация
                    ShowInfo($"Добро пожаловать, {user.фио}!\nРоль: {user.роль}",
                        "Успешный вход");

                    // Логирование успешного входа
                    LogAccess(login, true, user.роль);

                    // Для обычного входа открываем Window2
                    OpenWindow2(user.фио, user.id, user.роль);
                }
                else
                {
                    // Увеличение счетчика неудачных попыток
                    failedLoginAttempts++;

                    // Неверные учетные данные
                    int attemptsLeft = MAX_LOGIN_ATTEMPTS - failedLoginAttempts;
                    string message = "Неверный логин или пароль";

                    if (attemptsLeft > 0)
                    {
                        message += $"\nОсталось попыток: {attemptsLeft}";
                    }
                    else
                    {
                        message += $"\nДоступ заблокирован. Попробуйте позже.";
                    }

                    ShowError(message, "Ошибка авторизации");

                    // Логирование неудачной попытки
                    LogAccess(login, false, null);

                    // Анимация при ошибке входа
                    ShakeLoginForm();

                    // Очистка пароля и установка фокуса на логин
                    txtPassword.Password = "";
                    txtUsername.Focus();
                    txtUsername.SelectAll();
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при проверке учетных данных: {ex.Message}",
                    "Ошибка системы");
                LogError($"Ошибка авторизации: {ex.Message}");
            }
            finally
            {
                btnLogin.IsEnabled = true;
                Mouse.OverrideCursor = null;
            }
        }

        private void ShakeLoginForm()
        {
            throw new NotImplementedException();
        }




        // Обработчик кнопки входа как гостя
        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "Гостевой доступ предоставляет ограниченные возможности.\n\n" +
                "Вы уверены, что хотите войти как гость?",
                "Гостевой вход",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question,
                MessageBoxResult.No);

            if (result == MessageBoxResult.Yes)
            {
                LogAccess("Гость", true, "Гость");
                ShowInfo("Добро пожаловать, Гость!\nВы вошли с ограниченными правами.",
                    "Гостевой доступ");

                // Для гостя открываем Window3
                OpenWindow3("Гость", 0, "Гость");
            }
        }

        // Метод для открытия Window2 (для обычного входа)
        private void OpenWindow2(string username, int userId, string role)
        {
            try
            {
                // Скрываем текущее окно авторизации
                this.Hide();

                // Создаем и открываем Window2
                Window2 window2 = new Window2(username, userId, role);

                // Подписываемся на событие закрытия окна
                window2.Closed += (s, args) =>
                {
                    // Когда окно закрывается, показываем окно авторизации
                    this.Show();
                    ResetLoginForm();
                };

                window2.Show();
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при открытии Window2: {ex.Message}", "Ошибка системы");
                this.Show();
            }
        }

        // Метод для открытия Window3 (для гостя)
        private void OpenWindow3(string username, int userId, string role)
        {
            try
            {
                // Скрываем текущее окно авторизации
                this.Hide();

                // Создаем и открываем Window1
                Window1 window1 = new Window1(username, userId, role);

                // Подписываемся на событие закрытия окна
                window1.Closed += (s, args) =>
                {
                    // Когда окно закрывается, показываем окно авторизации
                    this.Show();
                    ResetLoginForm();
                };

                window1.Show();
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при открытии Window3: {ex.Message}", "Ошибка системы");
                this.Show();
            }
        }

        private void ResetLoginForm()
        {
            // Очищаем поля формы
            txtUsername.Text = "";
            txtPassword.Password = "";

            // Устанавливаем фокус
            txtUsername.Focus();

            // Сбрасываем счетчик попыток
            failedLoginAttempts = 0;
        }

        // Обработка нажатия клавиш
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    if (txtUsername.IsFocused || txtPassword.IsFocused)
                    {
                        btnLogin_Click_1(sender, e);
                    }
                    break;

                case Key.Escape:
                    BtnGuest_Click(sender, e);
                    break;

                case Key.F1:
                    ShowHelp();
                    break;
            }
        }

        // Обработчик кнопки помощи
        private void BtnHelp_Click(object sender, RoutedEventArgs e)
        {
            ShowHelp();
        }

        private void ShowHelp()
        {
            MessageBox.Show(
                "Справка по авторизации:\n\n" +
                "• Введите логин и пароль для входа в систему\n" +
                "• Нажмите Enter для быстрого входа\n" +
                "• Нажмите Escape для гостевого входа\n" +
                "• Нажмите F1 для вызова справки\n\n" +
                "Для восстановления пароля обратитесь к администратору.",
                "Справка",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        // Обработчик кнопки "О программе"
        private void BtnAbout_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Система управления v2.0\n\n" +
                "Версия: 2.0.0\n" +
                "Дата сборки: 2024\n" +
                "© Все права защищены\n\n" +
                "Для технической поддержки:\n" +
                "support@system.com\n" +
                "+7 (XXX) XXX-XX-XX",
                "О программе",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        // Вспомогательные методы для отображения сообщений
        private void ShowError(string message, string title = "Ошибка")
        {
            MessageBox.Show(message, title,
                MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void ShowWarning(string message, string title = "Внимание")
        {
            MessageBox.Show(message, title,
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void ShowInfo(string message, string title = "Информация")
        {
            MessageBox.Show(message, title,
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Методы для логирования
        private void LogAccess(string login, bool success, string role)
        {
            string status = success ? "УСПЕХ" : "НЕУДАЧА";
            string roleInfo = role != null ? $" (роль: {role})" : "";
            Console.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - Вход: {login} - {status}{roleInfo}");
        }

        private void LogError(string error)
        {
            Console.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - ОШИБКА: {error}");
        }

        // Обработка закрытия окна
        protected override void OnClosed(EventArgs e)
        {
            try
            {
                // Логирование закрытия приложения
                Console.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - Приложение закрыто");

                // Освобождение ресурсов БД
                dbContext?.Dispose();
            }
            finally
            {
                base.OnClosed(e);
                Application.Current.Shutdown();
            }
        }
    }
}