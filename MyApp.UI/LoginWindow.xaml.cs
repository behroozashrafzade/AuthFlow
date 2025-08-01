using Microsoft.Extensions.DependencyInjection;
using MyApp.Application.DTOs;
using MyApp.Application.Interfaces;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MyApp.UI
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private readonly IUserService _userService;

        public LoginWindow()
        {
            InitializeComponent();
            _userService = App.ServiceProvider.GetRequiredService<IUserService>();
        }

        private void ButtonBase_OnClick(object sender, RoutedEventArgs e)
        {
            var username = UsernameBox.Text;
            var password = PasswordBox.Password;

            var result = _userService.Login(new LoginRequest
            {
                Username = username,
                Password = password
            });

            if (result.IsSuccess)
            {
                MessageBox.Show("Successful login!");

                var mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();

               
            }
            else
            {
                MessageBox.Show(result.Error);
            }
        }


        private void ButtonRegister_OnClick(object sender, RoutedEventArgs e)
        {
            
            var registerWindow = new RegisterWindow();
            registerWindow.Show();
            this.Close();
            
        }
    }
}

