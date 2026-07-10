using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using BajiAdminSneaker.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BajiAdminSneaker.ViewModels;

public partial class UserManagementViewModel : ViewModelBase
{
    [ObservableProperty] private string _inputUsername = string.Empty;
    [ObservableProperty] private string _inputPassword = string.Empty;
    [ObservableProperty] private string _inputNamaLengkap = string.Empty;
    [ObservableProperty] private string _selectedRole = "kasir";
    [ObservableProperty] private User? _selectedUser;
    [ObservableProperty] private bool _isEditMode;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private string _statusMessage = "Kelola akun pengguna.";

    public ObservableCollection<User> Users { get; } = new();
    public ObservableCollection<string> Roles { get; } = new() { "admin", "kasir" };

    // Callback untuk dialog konfirmasi hapus
    public Func<string, Task<bool>>? ConfirmDeleteCallback { get; set; }

    [RelayCommand]
    public async Task LoadDataAsync()
    {
        IsLoading = true;
        try
        {
            var list = await DatabaseHelper.GetAllUserAsync();
            Users.Clear();
            foreach (var u in list) Users.Add(u);
            StatusMessage = $"{Users.Count} user ditemukan.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Gagal memuat user: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(InputUsername))
        {
            StatusMessage = "Username wajib diisi!";
            return;
        }
        if (string.IsNullOrWhiteSpace(InputNamaLengkap))
        {
            StatusMessage = "Nama lengkap wajib diisi!";
            return;
        }

        IsLoading = true;
        try
        {
            if (IsEditMode && SelectedUser != null)
            {
                // Update user (tanpa password)
                var user = new User
                {
                    IdUser = SelectedUser.IdUser,
                    Username = InputUsername.Trim(),
                    NamaLengkap = InputNamaLengkap.Trim(),
                    Role = SelectedRole
                };
                await DatabaseHelper.UpdateUserAsync(user);

                // Update password jika diisi
                if (!string.IsNullOrWhiteSpace(InputPassword))
                {
                    var hash = DatabaseHelper.HashPassword(InputPassword);
                    await DatabaseHelper.UpdateUserPasswordAsync(user.IdUser, hash);
                }

                StatusMessage = $"User {user.Username} berhasil diperbarui.";
            }
            else
            {
                // Insert user baru
                if (string.IsNullOrWhiteSpace(InputPassword))
                {
                    StatusMessage = "Password wajib diisi untuk user baru!";
                    IsLoading = false;
                    return;
                }

                var user = new User
                {
                    Username = InputUsername.Trim(),
                    Password = DatabaseHelper.HashPassword(InputPassword),
                    NamaLengkap = InputNamaLengkap.Trim(),
                    Role = SelectedRole
                };
                await DatabaseHelper.InsertUserAsync(user);
                StatusMessage = $"User {user.Username} berhasil ditambahkan.";
            }

            await LoadDataAsync();
            ClearForm();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Gagal menyimpan: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public async Task DeleteAsync()
    {
        if (SelectedUser == null)
        {
            StatusMessage = "Pilih user yang ingin dihapus.";
            return;
        }

        if (SelectedUser.IdUser == SessionManager.CurrentUser?.IdUser)
        {
            StatusMessage = "Tidak bisa menghapus akun sendiri!";
            return;
        }

        if (ConfirmDeleteCallback != null)
        {
            bool confirmed = await ConfirmDeleteCallback(SelectedUser.Username);
            if (!confirmed)
            {
                StatusMessage = "Penghapusan dibatalkan.";
                return;
            }
        }

        IsLoading = true;
        try
        {
            await DatabaseHelper.DeleteUserAsync(SelectedUser.IdUser);
            string msg = $"User {SelectedUser.Username} berhasil dihapus.";
            await LoadDataAsync();
            ClearForm();
            StatusMessage = msg;
        }
        catch (Exception ex)
        {
            StatusMessage = $"Gagal menghapus: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public void ClearForm()
    {
        InputUsername = string.Empty;
        InputPassword = string.Empty;
        InputNamaLengkap = string.Empty;
        SelectedRole = "kasir";
        SelectedUser = null;
        IsEditMode = false;
        StatusMessage = "Form dibersihkan.";
    }

    partial void OnSelectedUserChanged(User? value)
    {
        if (value != null)
        {
            InputUsername = value.Username;
            InputNamaLengkap = value.NamaLengkap;
            InputPassword = string.Empty;  // Jangan tampilkan password
            SelectedRole = value.Role;
            IsEditMode = true;
            StatusMessage = $"Mode Edit: {value.Username}";
        }
    }
}
