using System.Threading.Tasks;
using Avalonia.Controls;
using BajiAdminSneaker.ViewModels;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;

namespace BajiAdminSneaker.Views;

public partial class UserManagementView : UserControl
{
    public UserManagementView()
    {
        InitializeComponent();

        // Wire up confirm delete callback ketika DataContext tersedia
        DataContextChanged += (_, _) =>
        {
            if (DataContext is UserManagementViewModel vm)
            {
                vm.ConfirmDeleteCallback = async (username) =>
                {
                    var parentWindow = TopLevel.GetTopLevel(this) as Window;
                    var box = MessageBoxManager.GetMessageBoxStandard(
                        "Konfirmasi Hapus",
                        $"Apakah Anda yakin ingin menghapus user '{username}'?\n\nTindakan ini tidak dapat dibatalkan.",
                        ButtonEnum.YesNo,
                        MsBox.Avalonia.Enums.Icon.Warning);

                    var result = parentWindow != null
                        ? await box.ShowWindowDialogAsync(parentWindow)
                        : await box.ShowAsync();
                    return result == ButtonResult.Yes;
                };
            }
        };
    }
}
