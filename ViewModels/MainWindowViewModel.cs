using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using BajiAdminSneaker.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BajiAdminSneaker.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty] private string _inputKode = string.Empty;
    [ObservableProperty] private string _inputNama = string.Empty;
    [ObservableProperty] private string _inputHarga = string.Empty;
    [ObservableProperty] private string _inputStok = string.Empty;
    [ObservableProperty] private Merek? _selectedMerek;
    [ObservableProperty] private Sneaker? _selectedSneaker;
    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private bool _isEditMode;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private string _statusMessage = "Aplikasi siap dijalankan.";

    public ObservableCollection<Sneaker> Sneakers { get; } = new();
    public ObservableCollection<Merek> Mereks { get; } = new();

    private readonly List<Sneaker> _allSneakers = new();

    // Callback untuk memanggil dialog konfirmasi dari UI (Code-Behind)
    public Func<string, Task<bool>>? ConfirmDeleteCallback { get; set; }

    [RelayCommand]
    public async Task LoadDataAsync()
    {
        IsLoading = true;
        StatusMessage = "Memuat data dari PostgreSQL...";

        try
        {
            var merekList = await DatabaseHelper.GetAllMerekAsync();
            Mereks.Clear();
            foreach (var m in merekList) Mereks.Add(m);

            var sneakerList = await DatabaseHelper.GetAllSneakerAsync();
            _allSneakers.Clear();
            _allSneakers.AddRange(sneakerList);

            FilterSneakers();
            StatusMessage = $"Data berhasil dimuat ({_allSneakers.Count} item).";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Gagal memuat data: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public async Task AddNewAsync()
    {
        if (IsEditMode)
        {
            ClearFormInputs();
        }
        IsEditMode = false;
        IsLoading = true;
        StatusMessage = "Membuat kode baru...";

        try
        {
            InputKode = await DatabaseHelper.GenerateKodeAsync();
            StatusMessage = $"Mode Tambah Baru (Kode: {InputKode})";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Gagal generate kode: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public async Task SaveAsync()
    {
        // Validasi Input
        if (string.IsNullOrWhiteSpace(InputNama))
        {
            StatusMessage = "Validasi Gagal: Nama model wajib diisi!";
            return;
        }

        if (!decimal.TryParse(InputHarga, out var harga) || harga <= 0)
        {
            StatusMessage = "Validasi Gagal: Harga harus berupa angka positif (> 0)!";
            return;
        }

        if (!int.TryParse(InputStok, out var stok) || stok < 0)
        {
            StatusMessage = "Validasi Gagal: Stok harus berupa angka bulat non-negatif (>= 0)!";
            return;
        }

        if (SelectedMerek == null)
        {
            StatusMessage = "Validasi Gagal: Pilih merek terlebih dahulu!";
            return;
        }

        if (string.IsNullOrWhiteSpace(InputKode))
        {
            try
            {
                InputKode = await DatabaseHelper.GenerateKodeAsync();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Gagal generate kode otomatis: {ex.Message}";
                return;
            }
        }

        IsLoading = true;
        StatusMessage = "Menyimpan data ke database...";

        var sneaker = new Sneaker
        {
            KodeSneaker = InputKode,
            NamaModel = InputNama.Trim(),
            Harga = harga,
            Stok = stok,
            IdMerek = SelectedMerek.IdMerek
        };

        try
        {
            string successMsg;
            if (IsEditMode)
            {
                await DatabaseHelper.UpdateSneakerAsync(sneaker);
                successMsg = $"Data {sneaker.NamaModel} berhasil diperbarui.";
            }
            else
            {
                await DatabaseHelper.InsertSneakerAsync(sneaker);
                successMsg = $"Data {sneaker.NamaModel} berhasil disimpan.";
            }

            await LoadDataAsync();
            ClearFormInputs();
            IsEditMode = false;
            StatusMessage = successMsg;
        }
        catch (Exception ex)
        {
            StatusMessage = $"Gagal menyimpan: {ex.Message}";
            IsLoading = false;
        }
    }

    [RelayCommand]
    public async Task DeleteAsync()
    {
        if (SelectedSneaker == null)
        {
            StatusMessage = "Pilih data sneaker di tabel yang ingin dihapus.";
            return;
        }

        if (ConfirmDeleteCallback != null)
        {
            bool confirmed = await ConfirmDeleteCallback(SelectedSneaker.NamaModel);
            if (!confirmed)
            {
                StatusMessage = "Penghapusan dibatalkan.";
                return;
            }
        }

        IsLoading = true;
        StatusMessage = $"Menghapus {SelectedSneaker.NamaModel}...";

        try
        {
            await DatabaseHelper.DeleteSneakerAsync(SelectedSneaker.KodeSneaker);
            string successMsg = $"Data {SelectedSneaker.NamaModel} berhasil dihapus.";
            await LoadDataAsync();
            ClearFormInputs();
            IsEditMode = false;
            StatusMessage = successMsg;
        }
        catch (Exception ex)
        {
            StatusMessage = $"Gagal menghapus: {ex.Message}";
            IsLoading = false;
        }
    }

    [RelayCommand]
    public void ClearForm()
    {
        ClearFormInputs();
        SelectedSneaker = null;
        IsEditMode = false;
        StatusMessage = "Form dibersihkan.";
    }

    private void ClearFormInputs()
    {
        InputKode = string.Empty;
        InputNama = string.Empty;
        InputHarga = string.Empty;
        InputStok = string.Empty;
        SelectedMerek = null;
    }

    partial void OnSearchTextChanged(string value)
    {
        FilterSneakers();
    }

    private void FilterSneakers()
    {
        Sneakers.Clear();
        var filtered = string.IsNullOrWhiteSpace(SearchText)
            ? _allSneakers
            : _allSneakers.Where(s =>
                s.NamaModel.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                s.KodeSneaker.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                s.NamaMerek.Contains(SearchText, StringComparison.OrdinalIgnoreCase));

        foreach (var s in filtered) Sneakers.Add(s);
    }

    partial void OnSelectedSneakerChanged(Sneaker? value)
    {
        if (value != null)
        {
            InputKode = value.KodeSneaker;
            InputNama = value.NamaModel;
            InputHarga = value.Harga.ToString("G");
            InputStok = value.Stok.ToString();
            SelectedMerek = Mereks.FirstOrDefault(m => m.IdMerek == value.IdMerek);
            IsEditMode = true;
            StatusMessage = $"Mode Edit: {value.NamaModel}";
        }
    }
}
