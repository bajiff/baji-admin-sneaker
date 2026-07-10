using System;
using System.Threading.Tasks;
using BajiAdminSneaker.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BajiAdminSneaker.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    [ObservableProperty] private string _inputUsername = string.Empty;
    [ObservableProperty] private string _inputPassword = string.Empty;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private string _statusMessage = "Silakan login untuk masuk.";

    // Callback: dipanggil saat login sukses, membawa User yang login
    public Action<User>? OnLoginSuccess { get; set; }

    [RelayCommand]
    public async Task LoginAsync()
    {
        // Validasi input
        if (string.IsNullOrWhiteSpace(InputUsername))
        {
            StatusMessage = "Username wajib diisi!";
            return;
        }

        if (string.IsNullOrWhiteSpace(InputPassword))
        {
            StatusMessage = "Password wajib diisi!";
            return;
        }

        IsLoading = true;
        StatusMessage = "Memverifikasi kredensial...";

        try
        {
            var passwordHash = DatabaseHelper.HashPassword(InputPassword);
            var user = await DatabaseHelper.LoginAsync(InputUsername.Trim(), passwordHash);

            if (user == null)
            {
                StatusMessage = "Login gagal! Username atau password salah.";
                return;
            }

            // Set session
            SessionManager.Login(user);
            StatusMessage = $"Login berhasil! Selamat datang, {user.NamaLengkap}.";

            // Panggil callback ke View untuk buka MainWindow
            OnLoginSuccess?.Invoke(user);
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error koneksi: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
