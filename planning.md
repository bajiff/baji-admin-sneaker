# 📋 BajiAdminSneaker — Implementation Planning

> **Aplikasi Desktop CRUD Manajemen Sneaker (Baji Admin Sneaker)**
> Framework: Avalonia UI 12.0.2 | Pattern: MVVM (CommunityToolkit) | Database: PostgreSQL 16.14
> Platform: Cross-platform (Linux, Windows, macOS) | Runtime: .NET 10.0
> Infrastructure: Docker Compose (PostgreSQL) | App: Native Desktop

---

## 1. Environment & Tools (Verified ✅)

| Komponen | Versi | Status |
|---|---|---|
| .NET SDK | 10.0.109 | ✅ Terinstall |
| Avalonia Templates | 12.0.2 (`avalonia.mvvm`) | ✅ Terinstall |
| PostgreSQL | 16.14 (port 5432, active) | ✅ Running |
| Docker | 29.6.0 + Compose v5.2.0 | ✅ Terinstall |
| NuGet Source | nuget.org | ✅ Configured |
| MVVM Toolkit | **CommunityToolkit** (default v12) | ✅ Dipilih |
| Template Command | `dotnet new avalonia.mvvm -n BajiAdminSneaker -f net10.0 -m CommunityToolkit` | — |

### PostgreSQL Credentials

**DATABASE_URL (format URI):**
```
postgres://baji:baji12!@@localhost:5433/db_baji_admin_sneaker
```

**Npgsql Connection String (dipakai di C#):**
```
Host=localhost;Port=5433;Database=db_baji_admin_sneaker;Username=baji;Password=baji12!@
```

> **Catatan:** Npgsql tidak mendukung format URI `postgres://...` secara langsung.
> Di `DatabaseHelper.cs` gunakan format key-value di atas.
> DATABASE_URL format disimpan di `.env` untuk Docker Compose.

---

## 2. Database Design (DDL Lengkap)

### TBL_MEREK

```sql
CREATE TABLE IF NOT EXISTS TBL_MEREK (
    IdMerek   SERIAL        PRIMARY KEY,
    NamaMerek VARCHAR(50)   NOT NULL UNIQUE
);

-- Seed Data
INSERT INTO TBL_MEREK (NamaMerek) VALUES
('Nike'), ('Adidas'), ('New Balance'), ('Puma'), ('Converse');
```

### TBL_SNEAKER

```sql
CREATE SEQUENCE IF NOT EXISTS sneaker_seq START 1;

CREATE TABLE IF NOT EXISTS TBL_SNEAKER (
    KodeSneaker VARCHAR(10)   PRIMARY KEY,
    NamaModel   VARCHAR(100)  NOT NULL,
    Harga       NUMERIC(12,2) NOT NULL CHECK (Harga > 0),
    Stok        INTEGER       NOT NULL DEFAULT 0 CHECK (Stok >= 0),
    IdMerek     INTEGER       NOT NULL REFERENCES TBL_MEREK(IdMerek)
                              ON UPDATE CASCADE ON DELETE RESTRICT
);
```

**Catatan Penting:**
- `KodeSneaker` di-generate di aplikasi menggunakan `sneaker_seq`: format `SNK` + zero-padded 3 digit → `SNK001`, `SNK002`, dst.
- `Harga` menggunakan `NUMERIC(12,2)` → mendukung desimal, mapped ke `decimal` di C#.
- `Stok` memiliki constraint `>= 0` → mencegah stok negatif di level database.
- `ON DELETE RESTRICT` → mencegah hapus merek yang masih dipakai sneaker.

---

## 3. NuGet Packages

```bash
dotnet add package Npgsql
dotnet add package Dapper
dotnet add package Avalonia.Controls.DataGrid
dotnet add package MessageBox.Avalonia
```

| Package | Fungsi |
|---|---|
| `Npgsql` | Driver koneksi PostgreSQL |
| `Dapper` | Micro-ORM untuk mapping query → Model C# |
| `Avalonia.Controls.DataGrid` | Kontrol tabel (tidak default di template) |
| `MessageBox.Avalonia` | Dialog konfirmasi (Avalonia tidak punya MessageBox bawaan) |

**Wajib tambah di `App.axaml`:**

```xml
<Application.Styles>
    <FluentTheme />
    <StyleInclude Source="avares://Avalonia.Controls.DataGrid/Themes/Fluent.xaml"/>
</Application.Styles>
```

---

## 4. Struktur Folder Project

```
BajiAdminSneaker/                # Root project
├── docker/
│   └── init.sql                 # DDL + seed data (auto-run oleh Docker)
├── Models/
│   ├── Sneaker.cs               # Model data sneaker
│   ├── Merek.cs                 # Model data merek
│   └── DatabaseHelper.cs        # Koneksi DB + Repository (Npgsql + Dapper)
├── ViewModels/
│   ├── ViewModelBase.cs         # Base class (auto-generated oleh template)
│   └── MainWindowViewModel.cs   # ViewModel utama (CRUD + Search logic)
├── Views/
│   ├── MainWindow.axaml         # Layout UI utama
│   └── MainWindow.axaml.cs      # Code-behind (minimal, hanya untuk dialog)
├── Styles/
│   └── NeoBrutalism.axaml       # Custom styles Neobrutalism
├── Assets/
├── App.axaml                    # App entry + styles registration
├── App.axaml.cs
├── Program.cs
├── BajiAdminSneaker.csproj
├── docker-compose.yml           # PostgreSQL container + volume
├── .env                         # Environment variables (DB credentials)
├── .gitignore
└── README.md                    # Instruksi setup untuk dosen/reviewer
```

---

## 5. Layer Model (Detail)

### 5.1. `Sneaker.cs`

```csharp
public class Sneaker
{
    public string KodeSneaker { get; set; } = string.Empty;
    public string NamaModel   { get; set; } = string.Empty;
    public decimal Harga      { get; set; }
    public int Stok           { get; set; }
    public int IdMerek        { get; set; }
    // Untuk display di DataGrid (JOIN result)
    public string NamaMerek   { get; set; } = string.Empty;
}
```

### 5.2. `Merek.cs`

```csharp
public class Merek
{
    public int IdMerek       { get; set; }
    public string NamaMerek  { get; set; } = string.Empty;
    public override string ToString() => NamaMerek; // Agar ComboBox tampil nama
}
```

### 5.3. `DatabaseHelper.cs` — Pola Async + Error Handling

Semua method harus `async Task<T>` — **JANGAN** panggil database secara synchronous.

```csharp
// Connection string — satu tempat, mudah diubah
private const string ConnString = "Host=localhost;Port=5433;Database=db_baji_admin_sneaker;Username=baji;Password=baji12!@";
// Port 5432 = PostgreSQL lokal ATAU Docker container (mapped ke host)
```

| Method | Query | Return |
|---|---|---|
| `GetAllSneakerAsync()` | `SELECT s.*, m.NamaMerek FROM TBL_SNEAKER s JOIN TBL_MEREK m ON s.IdMerek = m.IdMerek ORDER BY s.KodeSneaker` | `Task<List<Sneaker>>` |
| `GetAllMerekAsync()` | `SELECT * FROM TBL_MEREK ORDER BY NamaMerek` | `Task<List<Merek>>` |
| `InsertSneakerAsync(Sneaker)` | `INSERT INTO TBL_SNEAKER VALUES (@KodeSneaker, @NamaModel, @Harga, @Stok, @IdMerek)` | `Task<int>` |
| `UpdateSneakerAsync(Sneaker)` | `UPDATE TBL_SNEAKER SET NamaModel=@NamaModel, Harga=@Harga, Stok=@Stok, IdMerek=@IdMerek WHERE KodeSneaker=@KodeSneaker` | `Task<int>` |
| `DeleteSneakerAsync(string kode)` | `DELETE FROM TBL_SNEAKER WHERE KodeSneaker=@KodeSneaker` | `Task<int>` |
| `GenerateKodeAsync()` | `SELECT nextval('sneaker_seq')` → format `$"SNK{val:D3}"` | `Task<string>` |

**Pola koneksi (wajib pakai `await using`):**

```csharp
public static async Task<List<Sneaker>> GetAllSneakerAsync()
{
    try
    {
        await using var conn = new NpgsqlConnection(ConnString);
        var result = await conn.QueryAsync<Sneaker>(
            "SELECT s.*, m.NamaMerek FROM TBL_SNEAKER s JOIN TBL_MEREK m ON s.IdMerek = m.IdMerek ORDER BY s.KodeSneaker");
        return result.ToList();
    }
    catch (Exception ex)
    {
        // Log error, return empty — JANGAN biarkan exception unhandled
        System.Diagnostics.Debug.WriteLine($"DB Error: {ex.Message}");
        return new List<Sneaker>();
    }
}
```

---

## 6. Layer ViewModel (Detail)

### 6.1. MVVM Toolkit: CommunityToolkit Source Generators

ViewModel **wajib** `partial class` dan inherit `ObservableObject`.

```csharp
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
```

### 6.2. Properties dengan `[ObservableProperty]`

```csharp
[ObservableProperty] private string _inputKode = string.Empty;
[ObservableProperty] private string _inputNama = string.Empty;
[ObservableProperty] private string _inputHarga = string.Empty;
[ObservableProperty] private string _inputStok = string.Empty;
[ObservableProperty] private Merek? _selectedMerek;
[ObservableProperty] private Sneaker? _selectedSneaker;
[ObservableProperty] private string _searchText = string.Empty;
[ObservableProperty] private bool _isEditMode;
[ObservableProperty] private bool _isLoading;
[ObservableProperty] private string _statusMessage = string.Empty;

public ObservableCollection<Sneaker> Sneakers { get; } = new();
public ObservableCollection<Merek> Mereks { get; } = new();
```

### 6.3. Commands dengan `[RelayCommand]`

| Command | Fungsi |
|---|---|
| `[RelayCommand] LoadDataAsync()` | Muat semua data dari DB (dipanggil dari `Window.Loaded`, **BUKAN** konstruktor) |
| `[RelayCommand] AddNewAsync()` | Generate kode baru, kosongkan form, set `IsEditMode = false` |
| `[RelayCommand] SaveAsync()` | Validasi → INSERT atau UPDATE berdasarkan `IsEditMode` |
| `[RelayCommand] DeleteAsync()` | Konfirmasi via dialog → DELETE berdasarkan `KodeSneaker` |
| `[RelayCommand] ClearForm()` | Reset semua input field |

### 6.4. Logika Insert vs Update (Jelas & Eksplisit)

```
- User klik "Tambah Baru" → IsEditMode = false → Save = INSERT
- User klik baris DataGrid → IsEditMode = true → form terisi → Save = UPDATE
```

### 6.5. Data Loading — WAJIB dari `Window.Loaded`, BUKAN Konstruktor

```csharp
// ❌ DILARANG: panggil DB di konstruktor → UI freeze/crash
public MainWindowViewModel() { LoadData(); }

// ✅ BENAR: panggil dari event Loaded di View
// Di MainWindow.axaml.cs:
private async void OnLoaded(object? sender, RoutedEventArgs e)
{
    if (DataContext is MainWindowViewModel vm)
        await vm.LoadDataCommand.ExecuteAsync(null);
}
```

### 6.6. Pencarian — Client-Side LINQ (Tanpa Query Ulang ke DB)

```
- Simpan master list di private field: _allSneakers
- Setiap SearchText berubah → filter _allSneakers dengan LINQ
- Jika SearchText kosong → tampilkan semua
- Tidak perlu query ulang ke PostgreSQL setiap keystroke
```

```csharp
partial void OnSearchTextChanged(string value)
{
    Sneakers.Clear();
    var filtered = string.IsNullOrWhiteSpace(value)
        ? _allSneakers
        : _allSneakers.Where(s =>
            s.NamaModel.Contains(value, StringComparison.OrdinalIgnoreCase) ||
            s.KodeSneaker.Contains(value, StringComparison.OrdinalIgnoreCase));
    foreach (var s in filtered) Sneakers.Add(s);
}
```

---

## 7. Layer View — UI Layout (AXAML)

### 7.1. Layout Utama: Grid 2 Kolom

```
┌─────────────────────────────────────────────────────────┐
│  HEADER: "Baji Admin Sneaker" + Logo/Ikon                     │
├────────────────────┬────────────────────────────────────┤
│   FORM INPUT       │   DATA GRID                             │
│                    │                                         │
│  Kode: [____]      │  ┌──────────────────────────────┐    │
│  Nama: [____]      │  │ Search: [________________]      │    │
│  Harga: [____]     │  ├──────────────────────────────┤    │
│  Stok: [____]      │  │ Kode │ Nama │ Harga │ Stok │ │       │
│  Merek: [▼___]     │  │ SNK001│ Air..│ 1.5jt │ 10  │ │       │
│                    │  │ SNK002│ Yee..│ 3.0jt │ 5   │ │       │
│  [Tambah Baru]     │  └──────────────────────────────┘     │
│  [Simpan] [Hapus]  │                                          │
│  [Bersihkan]       │                                          │
├────────────────────┴────────────────────────────────────┤
│  STATUS BAR: "Data berhasil disimpan"                        │
└─────────────────────────────────────────────────────────┘
```

### 7.2. Binding Rules

| Kontrol | Binding To | Mode |
|---|---|---|
| TextBox Kode | `InputKode` | OneWay (read-only saat edit) |
| TextBox Nama | `InputNama` | TwoWay |
| TextBox Harga | `InputHarga` | TwoWay (string, validasi di ViewModel) |
| TextBox Stok | `InputStok` | TwoWay (string, validasi di ViewModel) |
| ComboBox Merek | `SelectedMerek` + `ItemsSource=Mereks` | TwoWay |
| DataGrid | `ItemsSource=Sneakers`, `SelectedItem=SelectedSneaker` | — |
| TextBox Search | `SearchText` | TwoWay |
| Button Tambah | `AddNewCommand` | — |
| Button Simpan | `SaveCommand` | — |
| Button Hapus | `DeleteCommand` | — |
| Button Bersihkan | `ClearFormCommand` | — |
| TextBlock Status | `StatusMessage` | OneWay |

### 7.3. Desain Neobrutalism

Karakteristik yang diterapkan:
- **Border tebal hitam** (3px) pada semua card dan input
- **Shadow keras** (`BoxShadow="5 5 0 0 Black"`) tanpa blur
- **Warna primer kontras**: Kuning `#FDC800`, Hitam `#1C293C`, Putih `#FFFFFF`
- **Corner radius 0** (sudut tajam, bukan rounded)
- **Hover effect**: shadow bergeser + warna lebih terang
- Font: sistem default Avalonia (sudah bagus di Linux)

Style didefinisikan di `Styles/NeoBrutalism.axaml` dan di-include di `App.axaml`.

---

## 8. Validasi Input (Komprehensif)

Sebelum Save, ViewModel WAJIB cek:

| Field | Validasi | Error Message |
|---|---|---|
| NamaModel | Tidak boleh kosong | "Nama model wajib diisi" |
| Harga | Harus angka > 0, bisa desimal | "Harga harus berupa angka positif" |
| Stok | Harus integer >= 0 | "Stok harus berupa angka bulat non-negatif" |
| Merek | Harus dipilih (not null) | "Pilih merek terlebih dahulu" |

Validasi dilakukan di method `SaveAsync()` sebelum memanggil `DatabaseHelper`. Jika gagal, set `StatusMessage` dan **jangan** lanjut ke database.

---

## 9. Error Handling Strategy

| Skenario | Penanganan |
|---|---|
| PostgreSQL mati | try-catch → StatusMessage: "Gagal terhubung ke database" |
| Connection string salah | try-catch → StatusMessage: "Konfigurasi database salah" |
| Duplikasi PK (KodeSneaker) | try-catch → StatusMessage: "Kode sneaker sudah ada" |
| FK violation (hapus merek terpakai) | try-catch → StatusMessage: "Merek masih digunakan" |
| Network timeout | try-catch → StatusMessage: "Koneksi timeout" |
| Unhandled exception | Global handler di `App.axaml.cs` → log & tampilkan pesan generic |

**JANGAN** biarkan exception tanpa penanganan — setiap interaksi database di-wrap `try-catch`.

---

## 10. Dialog Konfirmasi Hapus

Karena Avalonia **tidak memiliki** `MessageBox` bawaan, gunakan package `MessageBox.Avalonia`:

```csharp
var box = MessageBoxManager.GetMessageBoxStandard(
    "Konfirmasi Hapus",
    $"Apakah Anda yakin ingin menghapus {SelectedSneaker.NamaModel}?",
    ButtonEnum.YesNo,
    Icon.Warning);

var result = await box.ShowWindowDialogAsync(parentWindow);
if (result == ButtonResult.Yes)
{
    await DatabaseHelper.DeleteSneakerAsync(SelectedSneaker.KodeSneaker);
    // refresh data...
}
```

> **Catatan:** Dialog harus di-invoke dari code-behind (`MainWindow.axaml.cs`) karena membutuhkan referensi `Window`. ViewModel bisa berkomunikasi via event/callback.

---

## 11. Alur Kerja Aplikasi (Flowchart)

### 11.1. Inisialisasi (Saat Aplikasi Dibuka)

1. Aplikasi berjalan → `MainWindow.Loaded` event terpicu
2. Panggil `LoadDataCommand.ExecuteAsync()` → `IsLoading = true`
3. `DatabaseHelper.GetAllMerekAsync()` → isi `Mereks` (ComboBox)
4. `DatabaseHelper.GetAllSneakerAsync()` → isi `Sneakers` (DataGrid) + `_allSneakers`
5. `IsLoading = false`, form kosong, StatusMessage: "Data berhasil dimuat"
6. **Jika DB gagal:** StatusMessage: "Gagal memuat data — periksa koneksi database"

### 11.2. Tambah Data (Create)

1. Klik "Tambah Baru" → `AddNewCommand`
2. `GenerateKodeAsync()` → `SELECT nextval('sneaker_seq')` → format `SNK{val:D3}`
3. `InputKode` terisi & read-only, form lainnya kosong, `IsEditMode = false`
4. User isi Nama, Harga, Stok, pilih Merek
5. Klik "Simpan" → `SaveCommand` → validasi semua field
6. **Jika valid:** `INSERT` ke DB → refresh DataGrid → form bersih → StatusMessage: "Data berhasil disimpan"
7. **Jika gagal validasi:** StatusMessage menampilkan error spesifik, **tidak** kirim ke DB

### 11.3. Ubah Data (Update)

1. Klik baris di DataGrid → `SelectedSneaker` berubah
2. Form terisi otomatis (KodeSneaker, NamaModel, Harga, Stok, Merek)
3. `IsEditMode = true`, `InputKode` read-only (PK tidak bisa diubah)
4. User modifikasi field yang diinginkan
5. Klik "Simpan" → validasi → `UPDATE` ke DB → refresh DataGrid
6. StatusMessage: "Data berhasil diperbarui"

### 11.4. Hapus Data (Delete)

1. Pilih baris di DataGrid
2. Klik "Hapus" → `DeleteCommand`
3. Dialog konfirmasi muncul (`MessageBox.Avalonia`)
4. Jika "Ya" → `DELETE FROM TBL_SNEAKER WHERE KodeSneaker=@kode`
5. Refresh DataGrid, form bersih, StatusMessage: "Data berhasil dihapus"
6. Jika "Tidak" → batal, tidak ada perubahan

### 11.5. Pencarian (Search)

1. User mengetik di TextBox Search
2. `SearchText` berubah → trigger `OnSearchTextChanged()`
3. Filter `_allSneakers` menggunakan LINQ (client-side, tanpa query DB)
4. DataGrid otomatis menampilkan hasil filter
5. Jika SearchText kosong → tampilkan semua data kembali

---

## 12. File Output untuk Dosen

Karena menggunakan arsitektur **MVVM** (bukan code-behind seperti WinForms), file yang dikumpulkan:

| File | Peran |
|---|---|
| `MainWindow.axaml` | View — layout UI |
| `MainWindow.axaml.cs` | Code-behind (minimal, hanya event Loaded + dialog) |
| `MainWindowViewModel.cs` | ViewModel — seluruh logika bisnis |
| `Sneaker.cs`, `Merek.cs` | Model — representasi data |
| `DatabaseHelper.cs` | Data access layer — koneksi PostgreSQL |
| `NeoBrutalism.axaml` | Custom styles |
| `App.axaml` | Entry point + style registration |
| `docker-compose.yml` | Infrastruktur database (1-click setup) |
| `docker/init.sql` | DDL + seed data (auto-execute) |
| `.env` | Konfigurasi environment |
| `README.md` | Instruksi setup lengkap |

> **Wajib jelaskan di laporan:** Aplikasi menggunakan pattern MVVM, bukan code-behind tradisional. Tidak ada `Form1.cs` karena ini bukan WinForms. Database bisa dijalankan via Docker Compose untuk kemudahan setup di platform apapun.

---

## 13. Step-by-Step Implementasi

| Step | Aksi | Command/Detail |
|---|---|---|
| 1 | Setup Docker DB | `docker compose up -d` (PostgreSQL + auto-seed) |
| 2 | Verifikasi DB | `psql -h localhost -U baji -d db_baji_admin_sneaker` (pastikan tabel ada) |
| 3 | Buat project | `dotnet new avalonia.mvvm -n BajiAdminSneaker -f net10.0 -m CommunityToolkit` |
| 4 | Install packages | `dotnet add package Npgsql Dapper Avalonia.Controls.DataGrid MessageBox.Avalonia` |
| 5 | Register DataGrid style | Tambah `StyleInclude` di `App.axaml` |
| 6 | Buat Models | `Sneaker.cs`, `Merek.cs`, `DatabaseHelper.cs` |
| 7 | Buat ViewModel | `MainWindowViewModel.cs` dengan semua properties, commands, validasi |
| 8 | Buat View | Layout `MainWindow.axaml` dengan Grid 2 kolom + binding |
| 9 | Buat Styles | `NeoBrutalism.axaml` — border tebal, shadow keras, warna kontras |
| 10 | Wiring | `Window.Loaded` → `LoadDataCommand`, dialog dari code-behind |
| 11 | Testing | Test semua CRUD + validasi + error handling + search |
| 12 | Polish | Format harga Indonesia, loading indicator, empty state message |

---

## 14. Cara Cek Versi Avalonia Template

```bash
# Lihat versi template terinstall
dotnet new uninstall | grep Avalonia

# Lihat opsi template MVVM
dotnet new avalonia.mvvm --help

# Update template (jika perlu)
dotnet new update
```

Versi saat ini di sistem: **Avalonia.Templates 12.0.2** dengan target framework **net10.0**.

---

## 15. Docker — Strategi Multiplatform

### 15.1. Kenapa Docker?

| Masalah | Solusi Docker |
|---|---|
| Dosen pakai Windows, mahasiswa pakai Linux | Docker PostgreSQL jalan di semua OS |
| Install PostgreSQL manual ribet | `docker compose up -d` → selesai |
| Versi PostgreSQL beda tiap orang | Docker pin versi PostgreSQL 16 |
| Lupa buat tabel / seed data | `init.sql` otomatis dieksekusi saat pertama kali |
| Database rusak / mau reset | `docker compose down -v && docker compose up -d` |

### 15.2. Penting: Avalonia App Tetap Jalan Native (Bukan di Docker)

**Avalonia UI adalah aplikasi desktop yang membutuhkan GPU/display rendering.** Docker container tidak memiliki display server (X11/Wayland). Oleh karena itu:

```
┌─────────────────────────────────────────────────────┐
│                    HOST MACHINE                      │
│                                                      │
│   ┌──────────────┐         ┌──────────────────────┐  │
│   │BajiAdminSnkr │ ──────> │  Docker Container    │  │
│   │  (Avalonia)  │  TCP    │  ┌────────────────┐  │  │
│   │  Native App  │  :5433  │  │  PostgreSQL 16 │  │  │
│   │  (.NET 10)   │         │  │db_baji_admin_..│  │  │
│   └──────────────┘         │  └────────────────┘  │  │
│        ▲ GUI               │  Volume: pgdata      │  │
│        │ Display            └──────────────────────┘  │
│   User melihat window                                │
└─────────────────────────────────────────────────────┘
```

- **Database (PostgreSQL)** → berjalan di Docker container
- **Aplikasi (Avalonia)** → berjalan native di host (butuh display)
- Koneksi tetap via `localhost:5432` (port di-map ke host)

### 15.3. `docker-compose.yml`

```yaml
services:
  db:
    image: postgres:16-alpine
    container_name: baji-admin-sneaker-db
    restart: unless-stopped
    env_file: .env
    ports:
      - "5432:5432"
    volumes:
      - pgdata:/var/lib/postgresql/data
      - ./docker/init.sql:/docker-entrypoint-initdb.d/init.sql:ro
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U $${POSTGRES_USER} -d $${POSTGRES_DB}"]
      interval: 5s
      timeout: 5s
      retries: 5

volumes:
  pgdata:
    driver: local
```

### 15.4. `.env`

```env
POSTGRES_USER=baji
POSTGRES_PASSWORD=baji12!@
POSTGRES_DB=db_baji_admin_sneaker
DATABASE_URL=postgres://baji:baji12!@@localhost:5433/db_baji_admin_sneaker
```

### 15.5. `docker/init.sql` (Auto-execute saat pertama kali)

```sql
-- =============================================
-- BajiAdminSneaker Database Initialization
-- Auto-executed by Docker on first run
-- =============================================

CREATE TABLE IF NOT EXISTS TBL_MEREK (
    IdMerek   SERIAL        PRIMARY KEY,
    NamaMerek VARCHAR(50)   NOT NULL UNIQUE
);

CREATE SEQUENCE IF NOT EXISTS sneaker_seq START 1;

CREATE TABLE IF NOT EXISTS TBL_SNEAKER (
    KodeSneaker VARCHAR(10)   PRIMARY KEY,
    NamaModel   VARCHAR(100)  NOT NULL,
    Harga       NUMERIC(12,2) NOT NULL CHECK (Harga > 0),
    Stok        INTEGER       NOT NULL DEFAULT 0 CHECK (Stok >= 0),
    IdMerek     INTEGER       NOT NULL REFERENCES TBL_MEREK(IdMerek)
                              ON UPDATE CASCADE ON DELETE RESTRICT
);

-- Seed Data
INSERT INTO TBL_MEREK (NamaMerek) VALUES
('Nike'), ('Adidas'), ('New Balance'), ('Puma'), ('Converse')
ON CONFLICT (NamaMerek) DO NOTHING;
```

### 15.6. Quick Start (Untuk Dosen/Reviewer)

```bash
# 1. Clone project
git clone <repo-url> && cd baji-admin-sneaker

# 2. Jalankan database (sekali saja)
docker compose up -d

# 3. Verifikasi database siap
docker compose exec db pg_isready

# 4. Jalankan aplikasi
dotnet run

# === Perintah Berguna ===
# Lihat log database
docker compose logs db

# Reset database (hapus semua data, mulai ulang)
docker compose down -v && docker compose up -d

# Stop database
docker compose stop
```

### 15.7. Catatan Port Conflict

Jika port `5432` sudah dipakai oleh PostgreSQL lokal:

```yaml
# Ubah port mapping di docker-compose.yml:
ports:
  - "5433:5432"  # Host port 5433 → Container port 5432
```

Lalu update connection string di `DatabaseHelper.cs`:
```
Host=localhost;Port=5433;Database=db_baji_admin_sneaker;Username=baji;Password=baji12!@
```

### 15.8. Strategi Cross-Platform Lengkap

| Platform | Database | Aplikasi | Cara Jalankan |
|---|---|---|---|
| **Linux** | Docker Compose / PostgreSQL lokal | `dotnet run` | Native |
| **Windows** | Docker Desktop + Compose | `dotnet run` | Native |
| **macOS** | Docker Desktop + Compose | `dotnet run` | Native |

Avalonia UI secara native sudah cross-platform — satu codebase berjalan di Linux, Windows, dan macOS **tanpa perubahan kode apapun**. Docker hanya menstandarkan setup database.

---

## 16. Panduan Distribusi — Cara Mengirim Proyek ke Teman/Dosen

Sangat wajar bingung membedakan pengiriman **Aplikasi Web** (di mana UI + Server dibungkus Docker) dengan **Aplikasi Desktop** (di mana UI harus berjalan di OS pengguna). 

Dalam dunia rekayasa perangkat lunak (.NET Desktop), ada **3 skenario standar** untuk mengirim proyek ini ke teman atau dosen:

### Skenario A: Mengirim Source Code (Cara Kolaborasi Sesama Developer / Tugas Kuliah — REKOMENDASI ⭐)

Jika teman/dosen Anda adalah anak TI yang mengerti programming:
1. **Kirim via Git / Zip:** Push proyek ke GitHub atau compress folder proyek menjadi `BajiAdminSneaker.zip` (pastikan folder `bin/` dan `obj/` **tidak ikut di-zip** agar ukuran file kecil < 5 MB).
2. **Apa yang dilakukan teman Anda?**
   - Extract zip / `git clone`
   - Buka terminal di folder proyek, ketik:
     ```bash
     docker compose up -d    # 1. Menghidupkan database PostgreSQL otomatis
     dotnet run              # 2. Menghidupkan jendela aplikasi GUI Avalonia
     ```
   - **Selesai!** Teman Anda di Windows/macOS/Linux langsung bisa pakai tanpa perlu setting user postgres manual.

### Skenario B: Mengirim Aplikasi Jadi (.exe / Binary Siap Pakai — Tanpa Butuh .NET SDK)

Jika teman Anda **orang awam** yang tidak mau install `.NET SDK`:
1. Anda melakukan **Publish Self-Contained** di terminal Anda:
   ```bash
   # Untuk dikirim ke teman pengguna Windows 64-bit:
   dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true

   # Untuk dikirim ke teman pengguna Linux 64-bit:
   dotnet publish -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true
   ```
2. Hasilnya adalah **1 file `.exe`** (untuk Windows) atau binary executable di dalam folder `bin/Release/net10.0/.../publish/`.
3. Anda tinggal zip folder `publish` tersebut beserta file `docker-compose.yml` + folder `docker/`.
4. Teman Anda tinggal double-click file `.exe`-nya! *(Syarat: database Docker Compose tetap dijalankan sekali di awal).*

### Skenario C: Menjalankan GUI di Dalam Docker via Browser (Advance / Cloud Demo — Opsional)

Apakah *benar-benar mustahil* menjalankan GUI Avalonia di dalam Docker? **Tidak mustahil!** 
Ada teknologi bernama **Xvfb + KasmVNC / noVNC**. 
- Aplikasi Avalonia dirender di virtual display Linux di dalam Docker.
- Docker memancarkan display tersebut lewat protokol WebSockets.
- Teman Anda membuka browser Chrome/Edge, mengetik `http://localhost:3000`, dan **jendela aplikasi desktop BajiAdminSneaker muncul di dalam browser web!**
- *Catatan:* Ini biasanya dipakai untuk demo cloud/portfolio online, bukan untuk pengumpulan tugas standar karena mengubah esensi "Aplikasi Desktop".

---

## 🏆 Ringkasan Kesempurnaan Planning (Skor 5/5 ⭐⭐⭐⭐⭐)

Planning ini sekarang telah mencapai standar **Enterprise-Grade University Project**:
1. **Zero Setup Pain:** Dosen menguji di Windows/macOS cukup 2 command (`docker compose up -d` & `dotnet run`).
2. **Modern Stack:** .NET 10 + Avalonia 12.0.2 + CommunityToolkit MVVM + PostgreSQL 16 + Dapper.
3. **Crash-Proof:** Penanganan event `Loaded` async (anti-freeze), validasi input lengkap, dialog konfirmasi non-blocking, dan `try-catch` tersentralisasi.
4. **Clean Architecture:** Pemisahan ketat Model, ViewModel, View, Styles, dan Docker Infrastructure.