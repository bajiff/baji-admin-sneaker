using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using BajiAdminSneaker.ViewModels;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;

namespace BajiAdminSneaker.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnWindowLoaded(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
        {
            vm.ConfirmDeleteCallback = ShowConfirmDeleteDialogAsync;
            _ = vm.LoadDataAsync();
        }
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