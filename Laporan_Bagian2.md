# BAB III — PROSEDUR KERJA

Bab ini membahas secara komprehensif tahapan dan prosedur implementasi dalam pembangunan aplikasi desktop **"Baji Admin Sneaker"**. Pengembangan dibagi menjadi tiga tahap utama: (1) Pembuatan dan inisialisasi struktur project berbasis Avalonia UI (.NET 10), (2) Pembuatan dan arsitektur database PostgreSQL yang dijalankan di atas kontainer Docker beserta lapisan akses datanya, dan (3) Pembuatan antarmuka pengguna berbasis XAML dengan arsitektur MVVM dan penerapan gaya visual *Neobrutalism*.

---

## 3.1 Pembuatan Project

### 3.1.1 Inisialisasi Project Avalonia UI

Tahap pertama dalam pembuatan aplikasi adalah menginisialisasi project *cross-platform desktop application* menggunakan template **Avalonia UI MVVM Application**. Inisialisasi dilakukan melalui antarmuka baris perintah (*command-line interface / CLI*) dengan menggunakan perintah `dotnet new`:

```bash
# Membuat project baru dari template Avalonia MVVM
dotnet new avalonia.mvvm -o BajiAdminSneaker --interoperability false

# Masuk ke direktori project
cd BajiAdminSneaker
```

Setelah struktur project awal terbentuk, file konfigurasi project yaitu `BajiAdminSneaker.csproj` disesuaikan untuk menggunakan target framework `.NET 10` (`net10.0`). Tipe output project diatur menjadi `WinExe` agar saat dijalankan, aplikasi langsung membuka jendela antarmuka grafis (GUI) tanpa menampilkan jendela konsol terminal di latar belakang. Selain itu, fitur `Nullable` diaktifkan untuk membantu deteksi potensi kesalahan *NullReferenceException* sejak waktu kompilasi (*compile-time*), serta fitur `AvaloniaUseCompiledBindingsByDefault` diatur ke `true` untuk meningkatkan performa *data binding* dan memvalidasi *binding expression* saat kompilasi XAML.

<br>

>[!NOTE]
>[📷 Gambar 3.1: Struktur awal project Baji Admin Sneaker setelah proses inisialisasi menggunakan template Avalonia MVVM]

---

### 3.1.2 Instalasi NuGet Packages

Agar project memiliki kapabilitas antarmuka modern, pengelolaan arsitektur MVVM yang terstruktur, integrasi ke database PostgreSQL, dan utilitas pendukung lainnya, dilakukan instalasi 10 *package* eksternal melalui **NuGet Package Manager**. Berikut adalah daftar paket beserta versi dan fungsinya:

1. **`Avalonia` (v12.0.5)**: Core framework UI utama untuk membangun tampilan lintas platform (*cross-platform UI framework*).
2. **`Avalonia.Desktop` (v12.0.5)**: Modul spesifik platform desktop yang menyediakan integrasi jendela sistem operasi untuk Windows, Linux, dan macOS.
3. **`Avalonia.Themes.Fluent` (v12.0.5)**: Menyediakan sistem tema visual berbasis Microsoft Fluent Design sebagai dasar sebelum ditimpa oleh kustomisasi Neobrutalism.
4. **`Avalonia.Fonts.Inter` (v12.0.5)**: Menyediakan tipografi *Inter Font family* secara tertanam (*embedded*) sehingga tampilan teks konsisten di semua sistem operasi tanpa bergantung pada font bawaan sistem.
5. **`Avalonia.Controls.DataGrid` (v12.0.1)**: Komponen tabel data (*DataGrid*) dengan fitur pengurutan (*sorting*), pengkoloman otomatis/manual, dan kustomisasi baris/sel.
6. **`CommunityToolkit.Mvvm` (v8.4.1)**: Library resmi dari Microsoft yang memanfaatkan *C# Source Generators* untuk menghasilkan kode *boilerplate* MVVM (`ObservableProperty` dan `RelayCommand`) secara otomatis saat waktu kompilasi.
7. **`Dapper` (v2.1.79)**: *Micro-ORM (Object-Relational Mapper)* berkinerja tinggi untuk memetakan hasil query SQL langsung ke objek entitas C#.
8. **`Npgsql` (v10.0.3)**: Driver ADO.NET resmi untuk koneksi dan komunikasi protokol antara aplikasi .NET dengan server database PostgreSQL.
9. **`MessageBox.Avalonia` (v12.0.0)**: Library untuk menampilkan jendela dialog standar modal (*confirmation box, alert, warning*) di dalam lingkungan Avalonia UI.
10. **`AvaloniaUI.DiagnosticsSupport` (v2.2.1)**: Paket pendukung *developer tools* (seperti DevTools F12 di browser) untuk melakukan *debugging* pohon visual (*visual tree*) XAML saat mode konfigurasi `Debug`.

Berikut adalah kutipan dari file `BajiAdminSneaker.csproj` yang merepresentasikan konfigurasi target framework dan daftar dependensi NuGet yang terinstal:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ApplicationManifest>app.manifest</ApplicationManifest>
    <AvaloniaUseCompiledBindingsByDefault>true</AvaloniaUseCompiledBindingsByDefault>
  </PropertyGroup>

  <ItemGroup>
    <Folder Include="Models\" />
    <AvaloniaResource Include="Assets\**" />
  </ItemGroup>

  <ItemGroup>
    <PackageReference Include="Avalonia" Version="12.0.5" />
    <PackageReference Include="Avalonia.Controls.DataGrid" Version="12.0.1" />
    <PackageReference Include="Avalonia.Desktop" Version="12.0.5" />
    <PackageReference Include="Avalonia.Themes.Fluent" Version="12.0.5" />
    <PackageReference Include="Avalonia.Fonts.Inter" Version="12.0.5" />
    <PackageReference Include="AvaloniaUI.DiagnosticsSupport" Version="2.2.1">
      <IncludeAssets Condition="'$(Configuration)' != 'Debug'">None</IncludeAssets>
      <PrivateAssets Condition="'$(Configuration)' != 'Debug'">All</PrivateAssets>
    </PackageReference>
    <PackageReference Include="CommunityToolkit.Mvvm" Version="8.4.1" />
    <PackageReference Include="Dapper" Version="2.1.79" />
    <PackageReference Include="MessageBox.Avalonia" Version="12.0.0" />
    <PackageReference Include="Npgsql" Version="10.0.3" />
  </ItemGroup>
</Project>
```

<br>

>[!NOTE]
>[📷 Gambar 3.2: Konfigurasi NuGet Packages yang terinstal pada project Baji Admin Sneaker di dalam file BajiAdminSneaker.csproj]

---

### 3.1.3 Pembuatan Struktur Folder

Untuk menerapkan *Separation of Concerns* (pemisahan tanggung jawab) yang menjadi prinsip utama dari arsitektur MVVM, direktori project dibagi menjadi beberapa folder fungsional:

```text
BajiAdminSneaker/
├── Assets/                        # File statis dan resource visual
│   └── avalonia-logo.ico          # Ikon aplikasi
├── docker/                        # File konfigurasi infrastruktur database
│   └── init.sql                   # Skema dan seed data awal PostgreSQL
├── Models/                        # Lapisan data dan logika bisnis (7 file)
│   ├── DatabaseHelper.cs          # Helper statis untuk operasi CRUD database via Dapper
│   ├── DetailTransaksi.cs         # Entitas detail item dalam keranjang/transaksi
│   ├── Merek.cs                   # Entitas master data merek sneaker
│   ├── SessionManager.cs          # Pengelola sesi login aktif dan pengecekan role
│   ├── Sneaker.cs                 # Entitas master data inventaris sneaker
│   ├── Transaksi.cs               # Entitas header transaksi penjualan
│   └── User.cs                    # Entitas pengguna sistem (Admin & Kasir)
├── Styles/                        # Sistem desain dan styling antarmuka (1 file)
│   └── NeoBrutalism.axaml         # Resource dictionary untuk tema Neobrutalism
├── ViewModels/                    # Lapisan perantara logika antarmuka (7 file)
│   ├── EqualToIntConverter.cs     # Value converter untuk navigasi tab
│   ├── LoginViewModel.cs          # ViewModel untuk autentikasi pengguna
│   ├── MainWindowViewModel.cs     # ViewModel utama pengelola navigasi dan CRUD Sneaker
│   ├── RiwayatViewModel.cs        # ViewModel untuk riwayat transaksi
│   ├── TransaksiViewModel.cs      # ViewModel untuk keranjang dan transaksi kasir
│   ├── UserManagementViewModel.cs # ViewModel khusus admin untuk kelola akun
│   └── ViewModelBase.cs           # Kelas dasar induk untuk seluruh ViewModel
├── Views/                         # Lapisan presentasi antarmuka pengguna (5 file AXAML + code-behind)
│   ├── LoginWindow.axaml(.cs)     # Jendela login
│   ├── MainWindow.axaml(.cs)      # Jendela utama dashboard aplikasi
│   ├── RiwayatView.axaml(.cs)     # User control tampilan riwayat transaksi
│   ├── TransaksiView.axaml(.cs)   # User control tampilan transaksi dan keranjang belanja
│   └── UserManagementView.axaml(.cs) # User control tampilan kelola akun pengguna
├── .env.example                   # Contoh konfigurasi variabel lingkungan untuk database
├── App.axaml(.cs)                 # Konfigurasi resource global aplikasi dan siklus hidup
├── BajiAdminSneaker.csproj        # Konfigurasi project C# dan dependensi NuGet
├── Program.cs                     # Entry point utama aplikasi
└── ViewLocator.cs                 # Mekanisme resolusi otomatis ViewModel ke View
```

<br>

>[!NOTE]
>[📷 Gambar 3.3: Struktur folder dan hierarki file project Baji Admin Sneaker pada File Explorer / Solution Explorer]

---

### 3.1.4 Konfigurasi Entry Point

Setiap aplikasi C# dimulai dari *entry point* di dalam file **`Program.cs`**. Pada file ini, dilakukan konfigurasi *builder* Avalonia untuk mendeteksi platform sistem operasi secara otomatis, mengaktifkan tipografi *Inter Font*, mengatur *logging* ke *trace trace output*, serta mengaktifkan *Developer Tools* apabila aplikasi dikompilasi pada mode Debug.

Berikut adalah kode lengkap `Program.cs`:

```csharp
using Avalonia;
using System;

namespace BajiAdminSneaker;

sealed class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
#if DEBUG
            .WithDeveloperTools()
#endif
            .WithInterFont()
            .LogToTrace();
}
```

Selanjutnya, pada file **`App.axaml`** dilakukan registrasi *ViewLocator*, pemanggilan tema dasar *FluentTheme*, pemanggilan tema *DataGrid*, serta penggabungan berkas gaya kustom *NeoBrutalism.axaml* ke dalam sumber daya global aplikasi:

```xml
<Application xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             x:Class="BajiAdminSneaker.App"
             xmlns:local="using:BajiAdminSneaker"
             RequestedThemeVariant="Default">

    <Application.DataTemplates>
        <local:ViewLocator/>
    </Application.DataTemplates>
  
    <Application.Styles>
        <FluentTheme />
        <StyleInclude Source="avares://Avalonia.Controls.DataGrid/Themes/Fluent.xaml"/>
        <StyleInclude Source="avares://BajiAdminSneaker/Styles/NeoBrutalism.axaml"/>
    </Application.Styles>
</Application>
```

Pada file *code-behind* **`App.axaml.cs`**, diimplementasikan metode `OnFrameworkInitializationCompleted` untuk menginstansiasi **`LoginWindow`** sebagai jendela awal (`desktop.MainWindow`) yang muncul saat aplikasi diluncurkan:

```csharp
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using BajiAdminSneaker.Views;

namespace BajiAdminSneaker;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new LoginWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
```

---

### 3.1.5 Konfigurasi Environment

Untuk menjaga keamanan kredensial database dan mempermudah pengelolanya di lingkungan yang berbeda (*development, staging, production*), disiapkan file **`.env.example`** yang menjadi acuan bagi pengembang untuk membuat file `.env` lokal. File `.env` ini diabaikan oleh sistem *version control* Git (dicantumkan di dalam `.gitignore`) agar password database tidak ikut terunggah ke repositori publik.

Berikut adalah isi dari file `.env.example`:

```ini
# =============================================
# Contoh Konfigurasi Environment (Baji Admin Sneaker)
# Salin file ini menjadi ".env" lalu sesuaikan nilainya
# =============================================

POSTGRES_USER=baji
POSTGRES_PASSWORD=ganti_dengan_password_aman!@
POSTGRES_DB=db_baji_admin_sneaker

# Format URI koneksi (Port 5433 adalah hasil mapping Docker Compose di Linux)
DATABASE_URL=postgres://baji:ganti_dengan_password_aman!@@localhost:5433/db_baji_admin_sneaker
```

---

## 3.2 Pembuatan Database

### 3.2.1 Setup Docker Compose

Aplikasi Baji Admin Sneaker menggunakan **PostgreSQL 16** sebagai sistem manajemen basis data relasional. Agar instalasi dan eksekusi database berjalan identik tanpa memerlukan setup manual di sistem host Linux, digunakan platform kontainerisasi **Docker** dengan bantuan orkestrasi **Docker Compose**.

Konfigurasi kontainer didefinisikan dalam file `docker-compose.yml` sebagai berikut:

```yaml
services:
  db:
    image: postgres:16-alpine
    container_name: baji-admin-sneaker-db
    restart: unless-stopped
    env_file: .env
    ports:
      - "5433:5432"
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

Pada konfigurasi di atas:
- **`image: postgres:16-alpine`**: Menggunakan image resmi PostgreSQL 16 berbasis Linux Alpine yang berukuran ringan dan aman.
- **`ports: "5433:5432"`**: Memetakan port 5433 di komputer host Linux ke port standar 5432 di dalam container. Hal ini dilakukan untuk menghindari bentrok (*port collision*) apabila di sistem host sudah terdapat layanan PostgreSQL lokal lain yang berjalan di port 5432.
- **`volumes`**: Volume `pgdata` dipetakan ke `/var/lib/postgresql/data` agar data tetap persisten meskipun container dimatikan atau dihapus. Selain itu, file `./docker/init.sql` dipetakan secara *read-only (`:ro`)* ke dalam folder `/docker-entrypoint-initdb.d/init.sql` sehingga skrip tersebut akan dieksekusi secara otomatis oleh kontainer saat pertama kali database diinisialisasi.
- **`healthcheck`**: Melakukan pengecekan status kesiapan database setiap 5 detik menggunakan perintah `pg_isready`.

Untuk menjalankan kontainer database, digunakan perintah terminal:

```bash
docker-compose up -d
```

<br>

>[!NOTE]
>[📷 Gambar 3.4: Eksekusi perintah docker-compose up -d dan status container baji-admin-sneaker-db yang berjalan di terminal]

---

### 3.2.2 Pembuatan Script SQL Inisialisasi

Skrip inisialisasi basis data disimpan dalam file `docker/init.sql`. Skrip ini merancang 5 tabel utama, 2 *sequence* untuk pembuatan kode otomatis, dan penyisipan data awal (*seeding*). Skema relasi antar tabel dirancang untuk menjamin integritas referensial (*referential integrity*).

Berikut adalah representasi teks dari *Entity Relationship Diagram (ERD)* database:

```text
+-------------------+           +-----------------------+
|     TBL_MEREK     |           |       TBL_USER        |
+-------------------+           +-----------------------+
| PK IdMerek (SERIAL) <---+     | PK IdUser (SERIAL)    | <---+
|    NamaMerek      |     |     |    Username           |     |
+-------------------+     |     |    Password (SHA256)  |     |
                          |     |    NamaLengkap        |     |
                          |     |    Role (admin/kasir) |     |
+-------------------+     |     |    CreatedAt          |     |
|    TBL_SNEAKER    |     |     +-----------------------+     |
+-------------------+     |                                   |
| PK KodeSneaker    |     |     +-----------------------+     |
|    NamaModel      |     |     |     TBL_TRANSAKSI     |     |
|    Harga          |     |     +-----------------------+     |
|    Stok           |     |     | PK IdTransaksi(SERIAL)|     |
| FK IdMerek        | ----+     |    KodeTransaksi      |     |
+-------------------+ <----+    |    TanggalTransaksi   |     |
                           |    | FK IdUser             | ----+
+-----------------------+  |    |    TotalHarga         |
| TBL_DETAIL_TRANSAKSI  |  |    +-----------------------+
+-----------------------+  |                ^
| PK IdDetail (SERIAL)  |  |                |
| FK IdTransaksi        | --+---------------+
| FK KodeSneaker        | --+
|    Jumlah             |
|    HargaSatuan        |
|    Subtotal           |
+-----------------------+
```

Berikut adalah skrip lengkap `docker/init.sql` beserta data *seeding*:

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

-- =============================================
-- Multi-Role: Tabel User
-- =============================================
CREATE TABLE IF NOT EXISTS TBL_USER (
    IdUser       SERIAL        PRIMARY KEY,
    Username     VARCHAR(50)   NOT NULL UNIQUE,
    Password     VARCHAR(64)   NOT NULL,
    NamaLengkap  VARCHAR(100)  NOT NULL,
    Role         VARCHAR(10)   NOT NULL CHECK (Role IN ('admin', 'kasir')),
    CreatedAt    TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- =============================================
-- Transaksi Penjualan
-- =============================================
CREATE SEQUENCE IF NOT EXISTS transaksi_seq START 1;

CREATE TABLE IF NOT EXISTS TBL_TRANSAKSI (
    IdTransaksi      SERIAL         PRIMARY KEY,
    KodeTransaksi    VARCHAR(10)    NOT NULL UNIQUE,
    TanggalTransaksi TIMESTAMP      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    IdUser           INTEGER        NOT NULL REFERENCES TBL_USER(IdUser)
                                    ON UPDATE CASCADE ON DELETE RESTRICT,
    TotalHarga       NUMERIC(14,2)  NOT NULL DEFAULT 0
);

CREATE TABLE IF NOT EXISTS TBL_DETAIL_TRANSAKSI (
    IdDetail       SERIAL         PRIMARY KEY,
    IdTransaksi    INTEGER        NOT NULL REFERENCES TBL_TRANSAKSI(IdTransaksi)
                                  ON UPDATE CASCADE ON DELETE CASCADE,
    KodeSneaker    VARCHAR(10)    NOT NULL REFERENCES TBL_SNEAKER(KodeSneaker)
                                  ON UPDATE CASCADE ON DELETE RESTRICT,
    Jumlah         INTEGER        NOT NULL CHECK (Jumlah > 0),
    HargaSatuan    NUMERIC(12,2)  NOT NULL,
    Subtotal       NUMERIC(14,2)  NOT NULL
);

-- =============================================
-- Seed Data
-- =============================================
INSERT INTO TBL_MEREK (NamaMerek) VALUES
('Nike'), ('Adidas'), ('New Balance'), ('Puma'), ('Converse')
ON CONFLICT (NamaMerek) DO NOTHING;

-- Insert seed data for users (Password is 'password123' hashed with SHA256)
INSERT INTO TBL_USER (Username, Password, NamaLengkap, Role) VALUES 
('admin', 'ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f', 'Administrator', 'admin'),
('kasir1', 'ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f', 'Kasir Satu', 'kasir')
ON CONFLICT (Username) DO NOTHING;
```

Penjelasan rancangan tabel dan aturan integritas relasional di atas:
- **`TBL_MEREK`**: Tabel master untuk menyimpan daftar merek sneaker. Menggunakan `IdMerek` sebagai *Primary Key* dengan tipe `SERIAL` (auto-increment) dan `NamaMerek` berindeks `UNIQUE`.
- **`TBL_SNEAKER`**: Tabel master inventaris. Menggunakan `KodeSneaker` bertipe string sebagai *Primary Key* (misal: `SNK001`). Kolom `Harga` dan `Stok` diberi *constraint `CHECK`* untuk mencegah input harga negatif/nol dan stok minus di level database. Relasi ke `TBL_MEREK` menggunakan `ON DELETE RESTRICT` sehingga sebuah merek tidak dapat dihapus apabila masih digunakan oleh data sneaker.
- **`TBL_USER`**: Tabel pengguna dengan dukungan multi-role (`admin` dan `kasir`). Password disimpan dalam bentuk *hash string SHA-256* sepanjang 64 karakter heksadesimal, bukan dalam bentuk teks biasa (*plaintext*).
- **`TBL_TRANSAKSI` & `TBL_DETAIL_TRANSAKSI`**: Mengadopsi pola *Header-Detail*. Pada tabel `TBL_DETAIL_TRANSAKSI`, *Foreign Key* ke `TBL_TRANSAKSI` menggunakan aturan `ON DELETE CASCADE`, artinya apabila sebuah header transaksi dihapus, maka seluruh rincian barang dalam transaksi tersebut akan ikut terhapus secara otomatis oleh database.
- **Sequence (`sneaker_seq` & `transaksi_seq`)**: Generator nomor urut independen yang digunakan untuk menghasilkan kode unik dengan format string bertanda (contoh: `SNK001` dari `sneaker_seq` dan `TRX001` dari `transaksi_seq`).

<br>

>[!NOTE]
>[📷 Gambar 3.5: Verifikasi struktur 5 tabel yang terbentuk serta seed data pada pgAdmin / psql CLI]

---

### 3.2.3 Implementasi Kelas Akses Data (DatabaseHelper)

Seluruh komunikasi antara aplikasi dan database PostgreSQL dikapsulasi dalam satu kelas helper statis yaitu **`Models/DatabaseHelper.cs`**. Kelas ini menggunakan koneksi **`NpgsqlConnection`** yang dibuka secara *asynchronously* pada setiap metode (menggunakan pola `await using var conn = ...` agar koneksi langsung ditutup dan dikembalikan ke *connection pool* setelah query selesai eksekusi). Untuk eksekusi query SQL dan pemetaan hasil ke objek C#, digunakan metode-metode *extension* dari **Dapper** (`conn.QueryAsync<T>` dan `conn.ExecuteAsync`).

Kelas ini menyediakan 13 metode akses data yang terbagi menjadi 4 kelompok fungsionalitas, serta 1 metode *utility* keamanan:

1. **Operasi Master Sneaker**:
   - `GetAllSneakerAsync()`: Melakukan query `SELECT` dengan `JOIN` antara tabel `TBL_SNEAKER` dan `TBL_MEREK` untuk mengambil seluruh data produk beserta nama mereknya.
   - `GetAllMerekAsync()`: Mengambil seluruh master data merek.
   - `InsertSneakerAsync(Sneaker)` & `UpdateSneakerAsync(Sneaker)`: Menambahkan dan memperbarui data sneaker menggunakan *parameterized query* (`@KodeSneaker`, `@NamaModel`, dst.) untuk mencegah risiko bahaya *SQL Injection*.
   - `DeleteSneakerAsync(string)`: Menghapus data sneaker berdasarkan `KodeSneaker`.
   - `GenerateKodeAsync()`: Mengambil nilai berikutnya dari sequence `sneaker_seq` (`SELECT nextval('sneaker_seq')`) dan memformatnya menjadi string dengan 3 digit angka leading zero (`SNK{val:D3}`).

2. **Operasi Autentikasi dan Manajemen User**:
   - `LoginAsync(username, passwordHash)`: Memeriksa apakah terdapat baris di `TBL_USER` yang cocok dengan kombinasi username dan hash password.
   - `GetAllUserAsync()`, `InsertUserAsync(User)`, `UpdateUserAsync(User)`, dan `DeleteUserAsync(int)`: Melakukan operasi CRUD untuk administrasi akun pengguna oleh Admin.
   - `UpdateUserPasswordAsync(idUser, passwordHash)`: Memperbarui password pengguna secara terpisah dari pembaruan profil umum.

3. **Operasi Transaksi Penjualan**:
   - `GenerateKodeTransaksiAsync()`: Mengambil nilai berikutnya dari sequence `transaksi_seq` dan memformatnya menjadi string (`TRX{val:D3}`).
   - `InsertTransaksiAsync(Transaksi, List<DetailTransaksi>)`: **Metode paling kritis** dalam sistem. Metode ini menjalankan eksekusi di dalam **Database Transaction (`conn.BeginTransactionAsync()`)** untuk menjamin sifat **ACID (Atomicity, Consistency, Isolation, Durability)**. Di dalam blok transaksi ini dilakukan 3 operasi berurutan: (1) Menyisipkan data header ke `TBL_TRANSAKSI` dan mengambil `IdTransaksi` baru via perintah `RETURNING idtransaksi`, (2) Menyisipkan seluruh daftar item belanja ke tabel `TBL_DETAIL_TRANSAKSI`, dan (3) **Mengurangi stok barang secara otomatis** pada `TBL_SNEAKER` (`UPDATE tbl_sneaker SET stok = stok - @Jumlah WHERE kodesneaker = @KodeSneaker`). Apabila salah satu dari ketiga operasi tersebut gagal atau mengalami *exception*, maka metode akan memanggil **`transaction.RollbackAsync()`** sehingga seluruh perubahan dibatalkan total dan tidak ada stok yang terkurangi secara salah. Jika semua sukses, dipanggil **`transaction.CommitAsync()`**.
   - `GetAllTransaksiAsync()` & `GetTransaksiByUserAsync(idUser)`: Mengambil riwayat transaksi (Admin melihat semua riwayat transaksi dari semua kasir, sedangkan Kasir hanya melihat riwayat transaksi yang dibuat oleh dirinya sendiri).
   - `GetDetailTransaksiAsync(idTransaksi)`: Mengambil daftar barang yang dibeli pada suatu transaksi tertentu dengan melakukan `JOIN` ke tabel sneaker untuk mendapatkan nama model.

4. **Metode Keamanan (Hashing)**:
   - `HashPassword(string password)`: Menerapkan algoritma *Secure Hash Algorithm 256-bit (SHA-256)* dari namespace `System.Security.Cryptography` untuk mengubah string password *plaintext* menjadi *digest* heksadesimal huruf kecil sepanjang 64 karakter.

Berikut adalah kutipan bagian terpenting dari `DatabaseHelper.cs`, khususnya implementasi transaksi penjualan ACID dan pemrosesan query Dapper:

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Npgsql;

namespace BajiAdminSneaker.Models;

public static class DatabaseHelper
{
    private const string ConnString = "Host=localhost;Port=5433;Database=db_baji_admin_sneaker;Username=baji;Password=baji12!@";

    // =============================================
    // Sneaker CRUD & Sequence
    // =============================================
    public static async Task<List<Sneaker>> GetAllSneakerAsync()
    {
        try
        {
            await using var conn = new NpgsqlConnection(ConnString);
            var result = await conn.QueryAsync<Sneaker>(
                @"SELECT s.kodesneaker AS KodeSneaker, s.namamodel AS NamaModel, s.harga AS Harga, 
                         s.stok AS Stok, s.idmerek AS IdMerek, m.namamerek AS NamaMerek 
                  FROM tbl_sneaker s 
                  JOIN tbl_merek m ON s.idmerek = m.idmerek 
                  ORDER BY s.kodesneaker");
            return result.ToList();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"DB Error GetAllSneaker: {ex.Message}");
            return new List<Sneaker>();
        }
    }

    public static async Task<string> GenerateKodeAsync()
    {
        await using var conn = new NpgsqlConnection(ConnString);
        var val = await conn.ExecuteScalarAsync<long>("SELECT nextval('sneaker_seq')");
        return $"SNK{val:D3}";
    }

    // =============================================
    // Utility: SHA256 Password Hashing
    // =============================================
    public static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexStringLower(bytes);
    }

    // =============================================
    // Transaksi: CRUD & Stok Management (DB Transaction ACID)
    // =============================================
    public static async Task InsertTransaksiAsync(Transaksi transaksi, List<DetailTransaksi> details)
    {
        await using var conn = new NpgsqlConnection(ConnString);
        await conn.OpenAsync();
        await using var transaction = await conn.BeginTransactionAsync();

        try
        {
            // 1. Insert transaksi header dan dapatkan idtransaksi hasil insert
            const string sqlHeader = @"INSERT INTO tbl_transaksi (kodetransaksi, iduser, totalharga) 
                                       VALUES (@KodeTransaksi, @IdUser, @TotalHarga)
                                       RETURNING idtransaksi";
            var idTransaksi = await conn.ExecuteScalarAsync<int>(sqlHeader, transaksi, transaction);

            // 2. Insert detail items & kurangi stok
            foreach (var d in details)
            {
                d.IdTransaksi = idTransaksi;

                const string sqlDetail = @"INSERT INTO tbl_detail_transaksi (idtransaksi, kodesneaker, jumlah, hargasatuan, subtotal) 
                                           VALUES (@IdTransaksi, @KodeSneaker, @Jumlah, @HargaSatuan, @Subtotal)";
                await conn.ExecuteAsync(sqlDetail, d, transaction);

                // 3. Kurangi stok sneaker secara langsung dalam transaksi yang sama
                const string sqlStok = "UPDATE tbl_sneaker SET stok = stok - @Jumlah WHERE kodesneaker = @KodeSneaker";
                await conn.ExecuteAsync(sqlStok, new { d.Jumlah, d.KodeSneaker }, transaction);
            }

            // Commit seluruh perubahan jika semua berhasil
            await transaction.CommitAsync();
        }
        catch
        {
            // Rollback seluruh operasi apabila terjadi error
            await transaction.RollbackAsync();
            throw;
        }
    }
}
```

<br>

>[!NOTE]
>[📷 Gambar 3.6: Struktur kode DatabaseHelper.cs pada editor IDE menunjukkan metode query Dapper dan blok transaksi ACID]

---

### 3.2.4 Implementasi Model Classes

Untuk memfasilitasi pemetaan data dari database dan pengikatan ke antarmuka pengguna, dibuat 5 kelas model entitas (`POCO - Plain Old CLR Objects`) dan 1 kelas pengelola sesi di dalam folder `Models/`:

1. **`Sneaker.cs`**: Memiliki properti `KodeSneaker`, `NamaModel`, `Harga` (`decimal`), `Stok` (`int`), `IdMerek`, serta properti tambahan `NamaMerek` (untuk menampung hasil query `JOIN`).
2. **`Merek.cs`**: Memiliki properti `IdMerek` dan `NamaMerek`. Mengimplementasikan *override method* `ToString() => NamaMerek` agar saat objek Merek ditampilkan di dalam `ComboBox` antarmuka, teks yang muncul adalah nama mereknya secara langsung.
3. **`User.cs`**: Menyimpan data kredensial dan profil pengguna. Mempersiapkan *computed read-only property* `IsAdmin => Role == "admin"` yang sangat memudahkan pengecekan hak akses di lapisan `ViewModel` maupun *binding visibility* di `View`.
4. **`Transaksi.cs` & `DetailTransaksi.cs`**: Representasi header dan rincian transaksi belanja.
5. **`SessionManager.cs`**: Kelas statis bersifaf global yang menyimpan status pengguna aktif yang sedang login (`CurrentUser`). Menyediakan metode `Login(User user)` dan `Logout()`.

Berikut adalah kutipan kode untuk `Sneaker.cs`, `User.cs`, dan `SessionManager.cs`:

```csharp
// Models/Sneaker.cs
namespace BajiAdminSneaker.Models;

public class Sneaker
{
    public string KodeSneaker { get; set; } = string.Empty;
    public string NamaModel   { get; set; } = string.Empty;
    public decimal Harga      { get; set; }
    public int Stok           { get; set; }
    public int IdMerek        { get; set; }
    public string NamaMerek   { get; set; } = string.Empty;
}
```

```csharp
// Models/User.cs
using System;

namespace BajiAdminSneaker.Models;

public class User
{
    public int IdUser          { get; set; }
    public string Username     { get; set; } = string.Empty;
    public string Password     { get; set; } = string.Empty;
    public string NamaLengkap  { get; set; } = string.Empty;
    public string Role         { get; set; } = string.Empty;
    public DateTime CreatedAt  { get; set; }

    public bool IsAdmin => Role == "admin";

    public override string ToString() => $"{NamaLengkap} ({Role})";
}
```

```csharp
// Models/SessionManager.cs
namespace BajiAdminSneaker.Models;

public static class SessionManager
{
    public static User? CurrentUser { get; private set; }

    public static bool IsLoggedIn => CurrentUser != null;
    public static bool IsAdmin => CurrentUser?.IsAdmin ?? false;

    public static void Login(User user) => CurrentUser = user;
    public static void Logout() => CurrentUser = null;
}
```

<br>

>[!NOTE]
>[📷 Gambar 3.7: Berkas-berkas kelas Model dan POCO pada folder Models di Solution Explorer]

---

## 3.3 Pembuatan Antarmuka Pengguna

### 3.3.1 Desain Sistem Style NeoBrutalism

Sesuai dengan tujuan untuk menghadirkan antarmuka visual yang modern, berani, dan estetis, aplikasi ini mengadopsi bahasa desain **Neobrutalism**. Seluruh aturan penataan (*styling*), palet warna, dan efek interaksi visual dikumpulkan di dalam satu file resource dictionary yaitu **`Styles/NeoBrutalism.axaml`**.

Sistem desain ini mendefinisikan palet warna spesifik berbasis `SolidColorBrush`:
- **`NeoYellow` (`#FDC800`)**: Warna kuning cerah sebagai warna primer tombol dan aksen batas.
- **`NeoBlack` (`#1C293C`)**: Warna biru gelap pekat sebagai warna teks utama, latar belakang *header*, dan garis batas (*border*).
- **`NeoWhite` (`#FFFFFF`)**: Warna latar belakang kartu (*card container*) dan input teks.
- **`NeoRed` (`#FF4A4A`)**: Warna merah kontras untuk tombol aksi destruktif (seperti Hapus / Logout).
- **`NeoBlue` (`#3B82F6`)**: Warna biru untuk tombol simpan / konfirmasi positif.
- **`NeoGreen` (`#10B981`)** & **`NeoGray` (`#E5E7EB`)**: Warna aksen pendukung dan tombol pembatalan.

Karakteristik visual Neobrutalism diterapkan pada komponen antarmuka melalui beberapa *Style Classes* utama:
1. **Garis Batas (*Border Thickness*) Tegas**: Seluruh tombol, kotak teks, dan kartu memiliki `BorderThickness="3"` dan `BorderBrush="{DynamicResource NeoBlack}"`.
2. **Tanpa Sudut Melengkung (*Sharp Corners*)**: Seluruh elemen diatur dengan `CornerRadius="0"`.
3. **Bayangan Keras (*Hard Shadow*)**: Elemen kontainer dipercantik dengan bayangan padat tanpa efek kabur (*blur*), misalnya `BoxShadow="5 5 0 0 #1C293C"` pada `Border.neo-card` dan `BoxShadow="6 6 0 0 #FDC800"` pada *Header Bar*.
4. **Interaksi Nyata (*Micro-animations & Tangible Hover/Pressed Effects*)**: Tombol bergaya Neobrutalism memiliki efek perpindahan posisi (*translation*) saat kursor berada di atasnya (`:pointerover`) dan saat ditekan (`:pressed`), memberikan umpan balik taktil dan kesan tombol "terangkat" atau "tertekan" ke permukaan layar.

Berikut adalah kutipan file `Styles/NeoBrutalism.axaml`:

```xml
<Styles xmlns="https://github.com/avaloniaui"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
    
    <Styles.Resources>
        <SolidColorBrush x:Key="NeoYellow">#FDC800</SolidColorBrush>
        <SolidColorBrush x:Key="NeoBlack">#1C293C</SolidColorBrush>
        <SolidColorBrush x:Key="NeoWhite">#FFFFFF</SolidColorBrush>
        <SolidColorBrush x:Key="NeoRed">#FF4A4A</SolidColorBrush>
        <SolidColorBrush x:Key="NeoBlue">#3B82F6</SolidColorBrush>
        <SolidColorBrush x:Key="NeoGreen">#10B981</SolidColorBrush>
        <SolidColorBrush x:Key="NeoGray">#E5E7EB</SolidColorBrush>
    </Styles.Resources>

    <!-- General Button Style Neobrutalism -->
    <Style Selector="Button.neo">
        <Setter Property="Background" Value="{DynamicResource NeoYellow}"/>
        <Setter Property="Foreground" Value="{DynamicResource NeoBlack}"/>
        <Setter Property="BorderBrush" Value="{DynamicResource NeoBlack}"/>
        <Setter Property="BorderThickness" Value="3"/>
        <Setter Property="CornerRadius" Value="0"/>
        <Setter Property="FontWeight" Value="Bold"/>
        <Setter Property="Padding" Value="14,10"/>
        <Setter Property="HorizontalContentAlignment" Value="Center"/>
        <Setter Property="VerticalContentAlignment" Value="Center"/>
    </Style>

    <!-- Hover & Pressed Interactivity -->
    <Style Selector="Button.neo:pointerover">
        <Setter Property="Background" Value="#FFE066"/>
        <Setter Property="BorderBrush" Value="{DynamicResource NeoBlack}"/>
        <Setter Property="Foreground" Value="{DynamicResource NeoBlack}"/>
        <Setter Property="RenderTransform" Value="translate(-2px, -2px)"/>
    </Style>

    <Style Selector="Button.neo:pressed">
        <Setter Property="RenderTransform" Value="translate(2px, 2px)"/>
    </Style>

    <!-- TextBox & ComboBox Neobrutalism -->
    <Style Selector="TextBox.neo, ComboBox.neo">
        <Setter Property="BorderBrush" Value="{DynamicResource NeoBlack}"/>
        <Setter Property="BorderThickness" Value="3"/>
        <Setter Property="CornerRadius" Value="0"/>
        <Setter Property="Background" Value="{DynamicResource NeoWhite}"/>
        <Setter Property="Foreground" Value="{DynamicResource NeoBlack}"/>
        <Setter Property="Padding" Value="10"/>
        <Setter Property="MinHeight" Value="40"/>
    </Style>

    <!-- Card Container Neobrutalism -->
    <Style Selector="Border.neo-card">
        <Setter Property="Background" Value="{DynamicResource NeoWhite}"/>
        <Setter Property="BorderBrush" Value="{DynamicResource NeoBlack}"/>
        <Setter Property="BorderThickness" Value="3"/>
        <Setter Property="CornerRadius" Value="0"/>
        <Setter Property="Padding" Value="20"/>
        <Setter Property="BoxShadow" Value="5 5 0 0 #1C293C"/>
    </Style>
</Styles>
```

<br>

>[!NOTE]
>[📷 Gambar 3.8: Render visual komponen antarmuka, tombol hover, dan kartu berbayangan dengan gaya Neobrutalism]

---

### 3.3.2 Pembuatan Halaman Login (LoginWindow)

Modul autentikasi pengguna diimplementasikan melalui `Views/LoginWindow.axaml`, `Views/LoginWindow.axaml.cs`, dan `ViewModels/LoginViewModel.cs`.

#### 1. Tampilan View (`LoginWindow.axaml`)
Jendela berukuran tetap (`500×520px`, `CanResize="False"`, dan `WindowStartupLocation="CenterScreen"`) ini dibagi menjadi 3 baris (`Grid RowDefinitions="Auto, *, Auto"`):
- **Baris 0 (Header)**: Menampilkan banner gelap bertuliskan "👟 BAJI ADMIN SNEAKER — Sistem Manajemen Inventaris Sneaker" dengan efek bayangan `BoxShadow="6 6 0 0 #FDC800"`.
- **Baris 1 (Login Form)**: Dibungkus dalam kontainer `Border Classes="neo-card"`. Menyediakan dua input: `TextBox` untuk username yang terikat ke properti `{Binding InputUsername}`, dan `TextBox` untuk password dengan enkripsi tampilan `PasswordChar="●"` yang terikat ke `{Binding InputPassword}`. Tombol MASUK (`Classes="neo-blue"`) diikatkan pada perintah `{Binding LoginCommand}`.
- **Baris 2 (Status Bar)**: Bilah bawah berwarna gelap yang memuat indikator status aplikasi (`{Binding StatusMessage}`) serta indikator *loading* (`IsVisible="{Binding IsLoading}"`).

#### 2. Logika ViewModel (`LoginViewModel.cs`)
Menggunakan atribut `[ObservableProperty]` dan `[RelayCommand]` dari *CommunityToolkit.Mvvm*. Saat `LoginAsync()` dijalankan, ViewModel memvalidasi kelengkapan input, mengubah `IsLoading = true`, menghitung nilai hash dari input password via `DatabaseHelper.HashPassword(InputPassword)`, dan mencocokkannya ke database via `DatabaseHelper.LoginAsync()`. Jika pengguna ditemukan, sesi dicatat ke `SessionManager.Login(user)` dan properti *callback delegate* `OnLoginSuccess` dipanggil.

#### 3. Logika Code-Behind (`LoginWindow.axaml.cs`)
Di dalam konstruktor code-behind, delegasi `OnLoginSuccess` dihubungkan (*wired up*) ke tindakan membuka jendela utama (`new MainWindow().Show()`) sekaligus menutup jendela login saat ini (`Close()`).

Berikut adalah kutipan dari `LoginViewModel.cs` dan `LoginWindow.axaml.cs`:

```csharp
// ViewModels/LoginViewModel.cs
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

    public Action<User>? OnLoginSuccess { get; set; }

    [RelayCommand]
    public async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(InputUsername) || string.IsNullOrWhiteSpace(InputPassword))
        {
            StatusMessage = "Username dan Password wajib diisi!";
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

            SessionManager.Login(user);
            StatusMessage = $"Login berhasil! Selamat datang, {user.NamaLengkap}.";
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
```

```csharp
// Views/LoginWindow.axaml.cs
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
```

<br>

>[!NOTE]
>[📷 Gambar 3.9: Tampilan antarmuka LoginWindow saat dijalankan]

---

### 3.3.3 Pembuatan Dashboard Utama (MainWindow)

Jendela utama aplikasi didefinisikan dalam `Views/MainWindow.axaml` dan `ViewModels/MainWindowViewModel.cs`. Jendela ini menjadi pusat navigasi modular dan pengelolaan master data Sneaker.

#### 1. Arsitektur Layout & Navigasi Modular (`MainWindow.axaml`)
Layout utama menggunakan pembagian:
- **Header Bar Atas**: Menampilkan judul aplikasi, sapaan dinamis `{Binding UserDisplayName}`, dan tombol **LOGOUT** (`Classes="neo-red"`).
- **Body Grid 2 Kolom**:
  - **Kolom Kiri (Sidebar Menu, lebar 200px)**: Dibungkus dalam kontainer `neo-card`. Memuat 4 tombol menu navigasi: `📦 SNEAKER`, `🛒 TRANSAKSI`, `📜 RIWAYAT`, dan `👤 KELOLA USER`. Setiap tombol memanggil perintah `{Binding NavigateToCommand}` dengan *CommandParameter* berupa string (`"sneaker"`, `"transaksi"`, `"riwayat"`, `"user"`). Khusus tombol "KELOLA USER", properti keterlihatannya diatur secara dinamis dengan `IsVisible="{Binding IsAdmin}"`, sehingga **kasir tidak akan pernah melihat menu manajemen user ini**.
  - **Kolom Kanan (Content Area, lebar fleksibel `*`)**: Memuat 4 kontainer tampilan yang bergantian muncul sesuai nilai properti `SelectedMenu` (angka 0 sampai 3). Navigasi perpindahan tampilan ini diatur dengan teknik pengikatan *visibility* menggunakan **`EqualToIntConverter`** (`IsVisible="{Binding SelectedMenu, Converter={StaticResource EqualConverter}, ConverterParameter=0}"`). Saat `SelectedMenu == 0`, panel CRUD Sneaker ditampilkan. Saat `SelectedMenu == 1`, disisipkan `<ContentControl Content="{Binding TransaksiVM}"/>`, dan seterusnya.

#### 2. Modul CRUD & Pencarian Sneaker (Tab 0)
Ketika tab Sneaker aktif, area konten dibagi menjadi dua kolom:
- **Form Input Data Sneaker (Kiri, lebar 400px)**: Dibungkus `neo-card` dengan kontrol `IsVisible="{Binding IsAdmin}"` dan properti `IsReadOnly="{Binding IsSneakerReadOnly}"`. Artinya, **kasir dapat melihat daftar barang, namun form input maupun tombol aksi simpan/hapus akan tersembunyi/read-only bagi kasir**. Form memuat: Kode Sneaker (otomatis *generate* dan abu-abu), Nama Model, ComboBox Merek (`ItemsSource="{Binding Mereks}"`), Harga, dan Stok. Dilengkapi tombol `TAMBAH BARU`, `BERSIHKAN`, `SIMPAN`, dan `HAPUS`.
- **Tabel Data & Pencarian (Kanan)**: Kotak pencarian (`TextBox Text="{Binding SearchText}"`) yang terhubung langsung ke metode partial `OnSearchTextChanged` di ViewModel untuk melakukan filter LINQ secara *real-time* (*case-insensitive*) pada Kode, Nama Model, dan Merek. Di bawahnya terdapat komponen `DataGrid ItemsSource="{Binding Sneakers}" SelectedItem="{Binding SelectedSneaker}"` yang menampilkan tabel rapi bergaya garis tegas Neobrutalism.

#### 3. Logika ViewModel (`MainWindowViewModel.cs`) & Code-Behind (`MainWindow.axaml.cs`)
- **`InitializeSession()`**: Membaca `SessionManager.CurrentUser`, mengatur `IsAdmin`, dan menginisialisasi sub-viewmodel (`TransaksiVM`, `RiwayatVM`, dan jika Admin `UserManagementVM`).
- **`AddNewAsync()`**: Mempersiapkan form kosong dan menghasilkan kode baru (`GenerateKodeAsync()` -> misal `SNK006`).
- **`SaveAsync()`**: Melakukan validasi input menyeluruh (nama tidak boleh kosong, harga > 0, stok >= 0, merek wajib dipilih). Selanjutnya melakukan penentuan apakah eksekusi memanggil `InsertSneakerAsync` (jika data baru) atau `UpdateSneakerAsync` (jika `IsEditMode == true`).
- **`DeleteAsync()` & `LogoutAsync()`**: Memanggil fungsi *callback delegate* (`ConfirmDeleteCallback` dan `ConfirmLogoutCallback`) yang telah dihubungkan oleh *code-behind* `MainWindow.axaml.cs` untuk memunculkan jendela dialog konfirmasi **`MessageBoxManager.GetMessageBoxStandard`** sebelum data dihapus atau sesi diakhiri.

Berikut adalah kutipan mekanisme navigasi pada XAML dan implementasi filter/CRUD pada ViewModel:

```xml
<!-- Kutipan Sidebar & Visibility Hiding di MainWindow.axaml -->
<Border Grid.Column="0" Classes="neo-card" Background="#FFFFFF" Margin="0,0,16,0" Padding="12">
    <StackPanel Spacing="8">
        <TextBlock Text="MENU" FontSize="14" FontWeight="Black" Foreground="#1C293C" Margin="4,0,0,8"/>

        <Button Classes="neo" Content="📦 SNEAKER" CommandParameter="sneaker" Command="{Binding NavigateToCommand}" HorizontalAlignment="Stretch" HorizontalContentAlignment="Left"/>
        <Button Classes="neo" Content="🛒 TRANSAKSI" CommandParameter="transaksi" Command="{Binding NavigateToCommand}" HorizontalAlignment="Stretch" HorizontalContentAlignment="Left"/>
        <Button Classes="neo" Content="📜 RIWAYAT" CommandParameter="riwayat" Command="{Binding NavigateToCommand}" HorizontalAlignment="Stretch" HorizontalContentAlignment="Left"/>
        <Button Classes="neo" Content="👤 KELOLA USER" CommandParameter="user" Command="{Binding NavigateToCommand}" HorizontalAlignment="Stretch" HorizontalContentAlignment="Left" IsVisible="{Binding IsAdmin}"/>
    </StackPanel>
</Border>
```

```csharp
// Kutipan MainWindowViewModel.cs (Filter Real-Time & CRUD)
partial void OnSearchTextChanged(string value) => FilterSneakers();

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
    if (value != null) Edit(value);
}
```

<br>

>[!NOTE]
>[📷 Gambar 3.10: Tampilan Dashboard Utama (MainWindow) menampilkan tabel inventaris Sneaker dan Sidebar Menu]

>[!NOTE]
>[📷 Gambar 3.11: Form input data sneaker pada mode Tambah Baru (Generate Kode SNKxxx)]

>[!NOTE]
>[📷 Gambar 3.12: Form edit data sneaker saat salah satu baris di tabel dipilih (Mode Edit)]

---

### 3.3.4 Pembuatan Modul Transaksi (TransaksiView)

Modul transaksi kasir didefinisikan dalam `Views/TransaksiView.axaml` dan `ViewModels/TransaksiViewModel.cs`. Modul ini bertugas menangani pencatatan penjualan sneaker dari pelanggan ke dalam keranjang belanja (*shopping cart*) sebelum disimpan secara permanen.

#### 1. Tampilan View (`TransaksiView.axaml`)
Dibagi menjadi 2 panel sisi kiri dan kanan:
- **Panel Kiri (Form Tambah Item Transaksi, lebar 380px)**:
  - `ComboBox` yang diikat pada `ItemsSource="{Binding AvailableSneakers}"` dan `SelectedItem="{Binding SelectedSneaker}"`. Menampilkan nama model sneaker yang tersedia (*hanya yang stoknya > 0*).
  - **Panel Rincian Terpilih**: Kotak berlatar abu-abu yang otomatis muncul ketika sneaker dipilih (`IsVisible="{Binding SelectedSneaker, Converter={x:Static ObjectConverters.IsNotNull}}"`) menampilkan informasi Kode, Harga Satuan (`Rp xx.xxx,xx`), dan Sisa Stok saat ini.
  - `TextBox` untuk memasukkan kuantitas (`InputJumlah`), disertai tombol **TAMBAH KE KERANJANG**.
  - **Bilah Total**: Menampilkan akumulasi total belanja secara besar dan jelas (`{Binding TotalHarga, StringFormat='Rp {0:N2}'}`) dengan latar belakang biru gelap pekat `#1C293C` dan teks kuning `#FDC800`. Di bawahnya terdapat tombol **SIMPAN** (`Classes="neo-blue"`) dan **BERSIHKAN**.
- **Panel Kanan (Keranjang Belanja `*`)**: Memuat `DataGrid ItemsSource="{Binding CartItems}"` dengan kolom: Nama Sneaker, Qty, Harga Satuan, dan Subtotal.

#### 2. Logika ViewModel (`TransaksiViewModel.cs`)
- **`LoadSneakersAsync()`**: Memuat seluruh data sneaker dari database, namun **melakukan filter secara eksklusif hanya untuk barang yang stoknya di atas nol (`s.Stok > 0`)**.
- **`AddToCart()`**: Melakukan validasi ketat. Selain memeriksa angka input kuantitas, metode ini juga memeriksa **akumulasi kuantitas barang yang sama di dalam keranjang saat ini**. Jika (`jumlah_input + jumlah_di_keranjang > Stok_db`), maka penambahan ditolak dengan pesan peringatan: *"Stok tidak cukup! Tersedia: X, di keranjang: Y"*. Jika lolos, objek `DetailTransaksi` baru dimasukkan ke koleksi `CartItems` dan `TotalHarga` dihitung ulang.
- **`SaveTransaksiAsync()`**: Memeriksa apakah keranjang kosong. Jika ada item, ViewModel memanggil `DatabaseHelper.GenerateKodeTransaksiAsync()` untuk mendapatkan kode transaksi (`TRX001`), membuat objek header `Transaksi` dengan `IdUser` dari `SessionManager.CurrentUser!.IdUser`, lalu memanggil metode transaksi ACID **`DatabaseHelper.InsertTransaksiAsync(transaksi, CartItems.ToList())`**. Setelah transaksi berhasil di-*commit* oleh database, keranjang dikosongkan, `TotalHarga` di-reset ke 0, dan daftar sisa stok sneaker diperbarui otomatis via `LoadSneakersAsync()`.

Berikut adalah kutipan logika `AddToCart()` dan `SaveTransaksiAsync()` pada `TransaksiViewModel.cs`:

```csharp
[RelayCommand]
public void AddToCart()
{
    if (SelectedSneaker == null || !int.TryParse(InputJumlah, out var jumlah) || jumlah <= 0)
    {
        StatusMessage = "Pilih sneaker dan masukkan jumlah angka positif valid!";
        return;
    }

    var existingInCart = CartItems
        .Where(c => c.KodeSneaker == SelectedSneaker.KodeSneaker)
        .Sum(c => c.Jumlah);

    if (jumlah + existingInCart > SelectedSneaker.Stok)
    {
        StatusMessage = $"Stok tidak cukup! Tersedia: {SelectedSneaker.Stok}, di keranjang: {existingInCart}.";
        return;
    }

    CartItems.Add(new DetailTransaksi
    {
        KodeSneaker = SelectedSneaker.KodeSneaker,
        NamaModel = SelectedSneaker.NamaModel,
        Jumlah = jumlah,
        HargaSatuan = SelectedSneaker.Harga,
        Subtotal = SelectedSneaker.Harga * jumlah
    });

    TotalHarga = CartItems.Sum(c => c.Subtotal);
    InputJumlah = string.Empty;
    SelectedSneaker = null;
    StatusMessage = $"Ditambahkan ke keranjang. Total item: {CartItems.Count}.";
}

[RelayCommand]
public async Task SaveTransaksiAsync()
{
    if (CartItems.Count == 0) return;
    IsLoading = true;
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
        await LoadSneakersAsync();
    }
    catch (Exception ex)
    {
        StatusMessage = $"Gagal menyimpan transaksi: {ex.Message}";
    }
    finally { IsLoading = false; }
}
```

<br>

>[!NOTE]
>[📷 Gambar 3.13: Tampilan modul Transaksi Penjualan dan Keranjang Belanja sebelum disimpan]

>[!NOTE]
>[📷 Gambar 3.14: Pesan konfirmasi setelah transaksi berhasil disimpan ke dalam database PostgreSQL]

---

### 3.3.5 Pembuatan Modul Riwayat Transaksi (RiwayatView)

Modul riwayat transaksi diimplementasikan dalam `Views/RiwayatView.axaml` dan `ViewModels/RiwayatViewModel.cs`. Modul ini menerapkan pola antarmuka **Master-Detail Layout** untuk menelusuri catatan penjualan yang telah terjadi di masa lalu.

#### 1. Tampilan View (`RiwayatView.axaml`)
Menggunakan tata letak Grid 3 baris:
- **Baris 0 (Tabel Master Riwayat Transaksi, atas)**: Memuat `DataGrid ItemsSource="{Binding TransaksiList}" SelectedItem="{Binding SelectedTransaksi}"` yang menampilkan header transaksi: Kode Transaksi (`TRXxxx`), Tanggal & Jam (berformat `dd/MM/yyyy HH:mm`), Nama Kasir yang melayani, dan Total Belanja (`Rp`). Dilengkapi tombol `🔄 REFRESH`.
- **Baris 1 (Separator Interaktif)**: Label petunjuk tengah bertuliskan *"👇 Klik transaksi di atas untuk melihat detail"*.
- **Baris 2 (Tabel Detail Barang, bawah)**: Memuat `DataGrid ItemsSource="{Binding DetailList}"` yang menampilkan rincian barang dari transaksi yang sedang dipilih di tabel atas: Kode Sneaker, Nama Model, Qty Belanja, Harga Satuan, dan Subtotal.

#### 2. Logika ViewModel (`RiwayatViewModel.cs`)
- **Pengecekan Hak Akses saat Memuat Data (`LoadDataAsync`)**: Metode ini melakukan pengecekan `SessionManager.IsAdmin`. **Apabila pengguna yang sedang login adalah Admin, query memanggil `GetAllTransaksiAsync()` sehingga seluruh riwayat transaksi dari semua kasir akan ditampilkan. Namun apabila pengguna adalah Kasir biasa, query memanggil `GetTransaksiByUserAsync(SessionManager.CurrentUser!.IdUser)` sehingga kasir hanya bisa melihat riwayat transaksi yang dibuat oleh dirinya sendiri.**
- **Otomatisasi Pemuatan Detail (`OnSelectedTransaksiChanged`)**: Memanfaatkan fitur *partial method* dari *source generator* MVVM Toolkit. Setiap kali pengguna mengklik baris transaksi yang berbeda pada tabel atas, metode ini terpanggil secara otomatis dan memicu eksekusi `LoadDetailAsync(value.IdTransaksi)` untuk mengisi ulang tabel `DetailList` di bagian bawah layar.

Berikut adalah implementasi `RiwayatViewModel.cs`:

```csharp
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
        catch (Exception ex) { StatusMessage = $"Gagal memuat riwayat: {ex.Message}"; }
        finally { IsLoading = false; }
    }

    partial void OnSelectedTransaksiChanged(Transaksi? value)
    {
        if (value != null) _ = LoadDetailAsync(value.IdTransaksi);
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
        catch (Exception ex) { StatusMessage = $"Gagal memuat detail: {ex.Message}"; }
    }
}
```

<br>

>[!NOTE]
>[📷 Gambar 3.15: Tampilan modul Riwayat Transaksi menampilkan pola Master-Detail (Tabel Atas dan Tabel Bawah)]

---

### 3.3.6 Pembuatan Modul Manajemen User (UserManagementView)

Modul terakhir adalah kelola akun pengguna, didefinisikan dalam `Views/UserManagementView.axaml`, `Views/UserManagementView.axaml.cs`, dan `ViewModels/UserManagementViewModel.cs`. Modul ini bersifat **Eksklusif Khusus Admin** untuk mendaftarkan kasir baru, memperbarui nama/role/password, atau menghapus akun kasir.

#### 1. Tampilan View (`UserManagementView.axaml`)
Dibagi menjadi 2 panel kiri dan kanan:
- **Panel Kiri (Form Data User, lebar 380px)**:
  - Input Username (`TextBox Text="{Binding InputUsername}"`).
  - Input Password (`TextBox Text="{Binding InputPassword}" PasswordChar="●"`). Pada mode edit, disediakan placeholder peringatan: *"Kosongkan jika tidak ingin ubah (edit)"*.
  - Input Nama Lengkap (`TextBox Text="{Binding InputNamaLengkap}"`).
  - Pilih Role (`ComboBox ItemsSource="{Binding Roles}" SelectedItem="{Binding SelectedRole}"` dengan pilihan `admin` atau `kasir`).
  - Tombol aksi `SIMPAN`, `BERSIHKAN`, dan tombol merah `HAPUS USER`.
- **Panel Kanan (Daftar User `*`)**: Memuat `DataGrid ItemsSource="{Binding Users}" SelectedItem="{Binding SelectedUser}"` dengan kolom ID, Username, Nama Lengkap, dan Role.

#### 2. Logika ViewModel (`UserManagementViewModel.cs`)
- **`SaveAsync()`**: Memeriksa kelengkapan input username dan nama lengkap. Pada logika penyimpanan, jika `IsEditMode == true`, sistem memanggil `DatabaseHelper.UpdateUserAsync` untuk memperbarui profil tanpa menyentuh hash password lama. Namun apabila kolom `InputPassword` diisi oleh Admin pada mode edit tersebut, sistem akan menghitung hash baru dan memanggil `DatabaseHelper.UpdateUserPasswordAsync(user.IdUser, hash)`. Sebaliknya, apabila membuat user baru (`IsEditMode == false`), pengisian kolom `InputPassword` diwajibkan oleh sistem sebelum disisipkan ke database via `DatabaseHelper.InsertUserAsync`.
- **Proteksi Akun Sendiri (`DeleteAsync`)**: Sebelum melakukan proses penghapusan pengguna, ViewModel melakukan pengecekan pengaman: `if (SelectedUser.IdUser == SessionManager.CurrentUser?.IdUser) return;`. **Pengecekan ini mutlak mencegah seorang Admin menghapus akunnya sendiri yang sedang aktif digunakan saat itu.** Jika lolos, dipanggil delegasi dialog konfirmasi `ConfirmDeleteCallback` dan dijalankan `DatabaseHelper.DeleteUserAsync(id)`.

#### 3. Logika Code-Behind (`UserManagementView.axaml.cs`)
Karena komponen `UserControl` tidak memiliki jendela modal independen seperti `Window`, pada file *code-behind* diimplementasikan penyambungan delegasi `ConfirmDeleteCallback` dengan mengambil referensi jendela induk tertinggi menggunakan fungsi modern **`TopLevel.GetTopLevel(this) as Window`**. Jendela induk ini kemudian digunakan sebagai target *hosting dialog* untuk menampilkan `MessageBoxManager.GetMessageBoxStandard` secara tepat di tengah aplikasi.

Berikut adalah kutipan mekanisme proteksi penghapusan pada ViewModel dan *code-behind* delegasi modal:

```csharp
// Kutipan UserManagementViewModel.cs (Proteksi Hapus Akun Sendiri)
[RelayCommand]
public async Task DeleteAsync()
{
    if (SelectedUser == null) return;

    if (SelectedUser.IdUser == SessionManager.CurrentUser?.IdUser)
    {
        StatusMessage = "Peringatan: Anda tidak bisa menghapus akun Anda sendiri!";
        return;
    }

    if (ConfirmDeleteCallback != null && !await ConfirmDeleteCallback(SelectedUser.Username))
    {
        StatusMessage = "Penghapusan dibatalkan.";
        return;
    }

    IsLoading = true;
    try
    {
        await DatabaseHelper.DeleteUserAsync(SelectedUser.IdUser);
        await LoadDataAsync();
        ClearForm();
        StatusMessage = $"User {SelectedUser?.Username} berhasil dihapus.";
    }
    catch (Exception ex) { StatusMessage = $"Gagal menghapus: {ex.Message}"; }
    finally { IsLoading = false; }
}
```

```csharp
// Views/UserManagementView.axaml.cs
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
```

<br>

>[!NOTE]
>[📷 Gambar 3.16: Tampilan modul Manajemen User (khusus Admin) beserta tabel daftar pengguna sistem]

>[!NOTE]
>[📷 Gambar 3.17: Jendela dialog konfirmasi penghapusan data user yang dimunculkan di tengah aplikasi]

---
