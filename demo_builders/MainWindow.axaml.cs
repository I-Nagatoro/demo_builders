using Avalonia.Controls;
using demo_builders.Models;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System.Linq;

namespace demo_builders
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new User();
        }

        private void Enter_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            // Создаём пользователя из введённых клиентом полей
            var userForLogin = DataContext as User;
            var context = new PostgresContext();
            // Проверяем, существует ли такой пользователь в бд
            var exUser = context.Users
                                .Where(x => x.Login == userForLogin.Login 
                                        && x.Password == userForLogin.Password).FirstOrDefault();
            // Если да, то переходим на следующее окно
            if (exUser != null)
            {
                var win = new CatalogWindow(exUser);
                win.Show();
                Close();
            }
            // Если нет, возвращаем ошибку
            else
            {
                var msg = MessageBoxManager.GetMessageBoxStandard("Ошибка!",
                    "Указан неверный логин или пароль",
                    ButtonEnum.Ok);
                msg.ShowWindowDialogAsync(this);
            }
        }

        private void Guest_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            User guest = new User
            {
                RoleId = 1
            };
            var win = new CatalogWindow(guest);
            win.Show();
            Close();
        }
    }
}