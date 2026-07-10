using Avalonia.Controls;
using BajiAdminSneaker.ViewModels;

namespace BajiAdminSneaker.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();

        var vm = new LoginViewModel();
        DataContext = vm;

        vm.OnLoginSuccess = user =>
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        };
    }
}
