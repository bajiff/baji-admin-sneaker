using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using BajiAdminSneaker.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BajiAdminSneaker.ViewModels;

public partial class TransaksiViewModel : ViewModelBase
{
    [ObservableProperty] private string _kodeTransaksi = string.Empty;
    [ObservableProperty] private Sneaker? _selectedSneaker;
    [ObservableProperty] private string _inputJumlah = string.Empty;
    [ObservableProperty] private decimal _totalHarga;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private string _statusMessage = "Siap membuat transaksi baru.";

    public ObservableCollection<Sneaker> AvailableSneakers { get; } = new();
    public ObservableCollection<DetailTransaksi> CartItems { get; } = new();

    [RelayCommand]
    public async Task LoadSneakersAsync()
    {
        IsLoading = true;
        try
        {
            var sneakers = await DatabaseHelper.GetAllSneakerAsync();
            AvailableSneakers.Clear();
            foreach (var s in sneakers.Where(s => s.Stok > 0))
                AvailableSneakers.Add(s);
            StatusMessage = $"{AvailableSneakers.Count} sneaker tersedia.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Gagal memuat sneaker: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public void AddToCart()
    {
        if (SelectedSneaker == null)
        {
            StatusMessage = "Pilih sneaker terlebih dahulu!";
            return;
        }

        if (!int.TryParse(InputJumlah, out var jumlah) || jumlah <= 0)
        {
            StatusMessage = "Jumlah harus berupa angka positif!";
            return;
        }

        // Cek stok: hitung jumlah yang sudah di cart untuk sneaker ini
        var existingInCart = CartItems
            .Where(c => c.KodeSneaker == SelectedSneaker.KodeSneaker)
            .Sum(c => c.Jumlah);

        if (jumlah + existingInCart > SelectedSneaker.Stok)
        {
            StatusMessage = $"Stok tidak cukup! Tersedia: {SelectedSneaker.Stok}, di keranjang: {existingInCart}.";
            return;
        }

        var detail = new DetailTransaksi
        {
            KodeSneaker = SelectedSneaker.KodeSneaker,
            NamaModel = SelectedSneaker.NamaModel,
            Jumlah = jumlah,
            HargaSatuan = SelectedSneaker.Harga,
            Subtotal = SelectedSneaker.Harga * jumlah
        };

        CartItems.Add(detail);
        TotalHarga = CartItems.Sum(c => c.Subtotal);
        InputJumlah = string.Empty;
        SelectedSneaker = null;
        StatusMessage = $"Ditambahkan ke keranjang. Total item: {CartItems.Count}.";
    }

    [RelayCommand]
    public void RemoveFromCart(DetailTransaksi? item)
    {
        if (item == null) return;
        CartItems.Remove(item);
        TotalHarga = CartItems.Sum(c => c.Subtotal);
        StatusMessage = "Item dihapus dari keranjang.";
    }

    [RelayCommand]
    public async Task SaveTransaksiAsync()
    {
        if (CartItems.Count == 0)
        {
            StatusMessage = "Keranjang masih kosong! Tambahkan item dulu.";
            return;
        }

        IsLoading = true;
        StatusMessage = "Menyimpan transaksi...";

        try
        {
            var kode = await DatabaseHelper.GenerateKodeTransaksiAsync();
            var transaksi = new Transaksi
            {
                KodeTransaksi = kode,
                IdUser = SessionManager.CurrentUser!.IdUser,
                TotalHarga = TotalHarga
            };

            await DatabaseHelper.InsertTransaksiAsync(transaksi, CartItems.ToList());

            StatusMessage = $"Transaksi {kode} berhasil disimpan! Total: Rp {TotalHarga:N2}";
            CartItems.Clear();
            TotalHarga = 0;

            // Refresh sneaker list
            await LoadSneakersAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Gagal menyimpan transaksi: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public void ClearCart()
    {
        CartItems.Clear();
        TotalHarga = 0;
        SelectedSneaker = null;
        InputJumlah = string.Empty;
        StatusMessage = "Keranjang dibersihkan.";
    }
}
