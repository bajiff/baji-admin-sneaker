using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using BajiAdminSneaker.ViewModels;
using BajiAdminSneaker.Views;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;

namespace BajiAdminSneaker.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var vm = new MainWindowViewModel();
        DataContext = vm;
    }

    private void OnWindowLoaded(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
        {
            vm.ConfirmDeleteCallback = ShowConfirmDeleteDialogAsync;
            vm.ConfirmLogoutCallback = ShowConfirmLogoutDialogAsync;
            vm.InitializeSession();
            vm.OnLogoutRequested = HandleLogout;
            _ = vm.LoadDataAsync();
        }
    }

    private void HandleLogout()
    {
        var loginWindow = new LoginWindow();
        loginWindow.Show();
        Close();
    }

    private async Task<bool> ShowConfirmLogoutDialogAsync()
    {
        var box = MessageBoxManager.GetMessageBoxStandard(
            "Konfirmasi Logout",
            "Apakah Anda yakin ingin keluar dari akun saat ini?",
            ButtonEnum.YesNo,
            MsBox.Avalonia.Enums.Icon.Info);

        var result = await box.ShowWindowDialogAsync(this);
        return result == ButtonResult.Yes;
    }

    private async Task<bool> ShowConfirmDeleteDialogAsync(string namaModel)
    {
        var box = MessageBoxManager.GetMessageBoxStandard(
            "Konfirmasi Hapus",
            $"Apakah Anda yakin ingin menghapus data sneaker '{namaModel}'?\n\nTindakan ini tidak dapat dibatalkan.",
            ButtonEnum.YesNo,
            MsBox.Avalonia.Enums.Icon.Warning);

        var result = await box.ShowWindowDialogAsync(this);
        return result == ButtonResult.Yes;
    }
}