using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using BajiAdminSneaker.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BajiAdminSneaker.ViewModels;

public partial class RiwayatViewModel : ViewModelBase
{
    [ObservableProperty] private Transaksi? _selectedTransaksi;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private string _statusMessage = "Memuat riwayat transaksi...";

    public ObservableCollection<Transaksi> TransaksiList { get; } = new();
    public ObservableCollection<DetailTransaksi> DetailList { get; } = new();

    [RelayCommand]
    public async Task LoadDataAsync()
    {
        IsLoading = true;
        try
        {
            var list = SessionManager.IsAdmin
                ? await DatabaseHelper.GetAllTransaksiAsync()
                : await DatabaseHelper.GetTransaksiByUserAsync(SessionManager.CurrentUser!.IdUser);

            TransaksiList.Clear();
            DetailList.Clear();
            foreach (var t in list) TransaksiList.Add(t);
            StatusMessage = $"{TransaksiList.Count} transaksi ditemukan.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Gagal memuat riwayat: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    partial void OnSelectedTransaksiChanged(Transaksi? value)
    {
        if (value != null)
        {
            _ = LoadDetailAsync(value.IdTransaksi);
        }
    }

    private async Task LoadDetailAsync(int idTransaksi)
    {
        try
        {
            var details = await DatabaseHelper.GetDetailTransaksiAsync(idTransaksi);
            DetailList.Clear();
            foreach (var d in details) DetailList.Add(d);
            StatusMessage = $"Detail transaksi: {DetailList.Count} item.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Gagal memuat detail: {ex.Message}";
        }
    }
}
