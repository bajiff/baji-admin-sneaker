# 👟 Baji Admin Sneaker

> **Aplikasi Desktop CRUD Manajemen Inventaris & Penjualan Sneaker**
> Dibangun menggunakan **Avalonia UI 12.0.5** dengan arsitektur **MVVM (CommunityToolkit)**, database **PostgreSQL 16**, dan desain **Neobrutalism**.

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat-square&logo=dotnet)](https://dotnet.microsoft.com/)
[![Avalonia](https://img.shields.io/badge/Avalonia_UI-12.0.5-8B44AC?style=flat-square)](https://avaloniaui.net/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16_Alpine-4169E1?style=flat-square&logo=postgresql&logoColor=white)](https://www.postgresql.org/)
[![Docker](https://img.shields.io/badge/Docker_Compose-Ready-2496ED?style=flat-square&logo=docker&logoColor=white)](https://docs.docker.com/compose/)
[![License](https://img.shields.io/badge/License-MIT-green?style=flat-square)](LICENSE)

---

## :ledger: Index

- [Introduction](#-baji-admin-sneaker)
  - [:ledger: Index](#ledger-index)
  - [:beginner: About](#beginner-about)
  - [:zap: Usage](#zap-usage)
    - [:electric\_plug: Installation](#electric_plug-installation)
    - [:package: Commands](#package-commands)
  - [:wrench: Development](#wrench-development)
    - [:notebook: Pre-Requisites](#notebook-pre-requisites)
    - [:nut\_and\_bolt: Development Environment](#nut_and_bolt-development-environment)
    - [:file\_folder: File Structure](#file_folder-file-structure)
    - [:hammer: Build](#hammer-build)
    - [:rocket: Deployment](#rocket-deployment)
  - [:cherry\_blossom: Community](#cherry_blossom-community)
    - [:fire: Contribution](#fire-contribution)
    - [:cactus: Branches](#cactus-branches)
    - [:exclamation: Guideline](#exclamation-guideline)
  - [:question: FAQ](#question-faq)
  - [:page\_facing\_up: Resources](#page_facing_up-resources)
  - [:camera: Gallery](#camera-gallery)
  - [:star2: Credit/Acknowledgment](#star2-creditacknowledgment)
  - [:lock: License](#lock-license)

---

## :beginner: About

**Baji Admin Sneaker** adalah aplikasi desktop **cross-platform** (Linux, Windows, macOS) untuk manajemen inventaris dan penjualan sneaker. Aplikasi ini dibangun sebagai **Tugas Besar Mata Kuliah Pemrograman Visual** Semester 6, Program Studi S1 Teknik Informatika (TI23C).

### Fitur Utama

| No | Modul | Deskripsi | Akses |
|----|-------|-----------|-------|
| 1 | **🔐 Login & Autentikasi** | Sistem login multi-role dengan hashing SHA256 | Semua user |
| 2 | **📦 CRUD Sneaker** | Create, Read, Update, Delete data sneaker dengan validasi lengkap | Admin |
| 3 | **🛒 Transaksi Penjualan** | Keranjang belanja, validasi stok, pengurangan stok otomatis (transactional) | Admin & Kasir |
| 4 | **📜 Riwayat Transaksi** | Histori transaksi dengan detail item (admin: semua, kasir: milik sendiri) | Admin & Kasir |
| 5 | **👤 Manajemen User** | CRUD user, pengaturan role (admin/kasir), reset password | Admin only |
| 6 | **🔍 Pencarian Real-time** | Client-side LINQ filter tanpa query ulang ke database | Semua user |

### Teknologi & Arsitektur

| Komponen | Teknologi | Versi |
|----------|-----------|-------|
| **Framework UI** | Avalonia UI (Cross-platform Desktop) | 12.0.5 |
| **Runtime** | .NET | 10.0 |
| **Pattern** | MVVM (Model-View-ViewModel) | CommunityToolkit.Mvvm 8.4.1 |
| **Database** | PostgreSQL (via Docker) | 16 Alpine |
| **ORM** | Dapper (Micro-ORM) | 2.1.79 |
| **DB Driver** | Npgsql | 10.0.3 |
| **Styling** | Custom Neobrutalism Design System | — |
| **Infrastructure** | Docker Compose | — |

### Arsitektur MVVM

```
┌─────────────────────────────────────────────────────────────┐
│                     LAYER ARCHITECTURE                       │
├─────────────┬──────────────────┬────────────────────────────┤
│    VIEW     │   VIEW MODEL     │          MODEL             │
│  (AXAML)   │    (C# Logic)    │   (Data + Repository)      │
├─────────────┼──────────────────┼────────────────────────────┤
│LoginWindow  │LoginViewModel    │ User.cs                    │
│MainWindow   │MainWindowVM      │ Sneaker.cs                 │
│TransaksiView│TransaksiVM       │ Merek.cs                   │
│RiwayatView  │RiwayatVM         │ Transaksi.cs               │
│UserMgmtView │UserManagementVM  │ DetailTransaksi.cs         │
│             │                  │ SessionManager.cs          │
│             │                  │ DatabaseHelper.cs          │
├─────────────┴──────────────────┴────────────────────────────┤
│             STYLES: NeoBrutalism.axaml                       │
├─────────────────────────────────────────────────────────────┤
│        INFRASTRUCTURE: Docker Compose + PostgreSQL 16        │
└─────────────────────────────────────────────────────────────┘
```

### Database Design (ERD)

```
┌──────────────────┐       ┌──────────────────┐
│   TBL_MEREK      │       │   TBL_USER       │
├──────────────────┤       ├──────────────────┤
│ PK IdMerek       │       │ PK IdUser        │
│    NamaMerek     │       │    Username      │
└────────┬─────────┘       │    Password      │
         │ 1:N             │    NamaLengkap   │
         │                 │    Role           │
┌────────┴─────────┐       │    CreatedAt     │
│  TBL_SNEAKER     │       └────────┬─────────┘
├──────────────────┤                │ 1:N
│ PK KodeSneaker   │       ┌────────┴─────────┐
│    NamaModel     │       │ TBL_TRANSAKSI    │
│    Harga         │       ├──────────────────┤
│    Stok          │       │ PK IdTransaksi   │
│ FK IdMerek       │       │    KodeTransaksi │
└────────┬─────────┘       │    TglTransaksi  │
         │ 1:N             │ FK IdUser        │
         │                 │    TotalHarga    │
         │                 └────────┬─────────┘
         │                          │ 1:N
         │   ┌──────────────────────┴──────┐
         │   │  TBL_DETAIL_TRANSAKSI       │
         │   ├─────────────────────────────┤
         └───│ PK IdDetail                 │
             │ FK IdTransaksi              │
             │ FK KodeSneaker              │
             │    Jumlah                   │
             │    HargaSatuan              │
             │    Subtotal                 │
             └─────────────────────────────┘
```

---

## :zap: Usage

### :electric_plug: Installation

#### Prasyarat Sistem

Pastikan tools berikut sudah terinstall di sistem Anda:

| Tool | Versi Minimum | Cara Install |
|------|---------------|--------------|
| **.NET SDK** | 10.0+ | [Download .NET](https://dotnet.microsoft.com/download) |
| **Docker & Docker Compose** | Docker 20.0+ / Compose v2+ | [Install Docker](https://docs.docker.com/get-docker/) |
| **Git** | 2.0+ | `sudo apt install git` (Linux) |

#### Langkah Instalasi

```bash
# 1. Clone repository
git clone https://github.com/bajiff/baji-admin-sneaker.git
cd baji-admin-sneaker

# 2. Salin konfigurasi environment
cp .env.example .env
# Edit .env sesuai kebutuhan (default sudah bisa dipakai)

# 3. Jalankan database PostgreSQL via Docker
docker compose up -d

# 4. Verifikasi database sudah siap
docker compose exec db pg_isready

# 5. Restore NuGet packages
dotnet restore

# 6. Jalankan aplikasi
dotnet run
```

> **Catatan:** Database akan otomatis ter-inisialisasi (tabel + seed data) saat Docker container pertama kali dijalankan melalui script `docker/init.sql`.

#### Default Login Credentials

| Role | Username | Password |
|------|----------|----------|
| Admin | `admin` | `password123` |
| Kasir | `kasir1` | `password123` |

### :package: Commands

```bash
# Menjalankan aplikasi (development)
dotnet run

# Menjalankan database
docker compose up -d

# Menghentikan database
docker compose stop

# Reset database (hapus semua data, mulai ulang dari awal)
docker compose down -v && docker compose up -d

# Melihat log database
docker compose logs db

# Build aplikasi (release)
dotnet build -c Release

# Publish self-contained (Windows 64-bit)
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true

# Publish self-contained (Linux 64-bit)
dotnet publish -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true
```

---

## :wrench: Development

### :notebook: Pre-Requisites

| No | Tool | Fungsi | Versi |
|----|------|--------|-------|
| 1 | .NET SDK | Runtime & compiler C# | 10.0.109+ |
| 2 | Docker Desktop / Docker CE | Container PostgreSQL | 29.6.0+ |
| 3 | Docker Compose | Orchestration database | v5.2.0+ |
| 4 | IDE (opsional) | Code editor | Visual Studio / Rider / VS Code |

### :nut_and_bolt: Development Environment

1. **Clone repository:**
   ```bash
   git clone https://github.com/bajiff/baji-admin-sneaker.git
   cd baji-admin-sneaker
   ```

2. **Setup environment file:**
   ```bash
   cp .env.example .env
   ```

3. **Jalankan database:**
   ```bash
   docker compose up -d
   ```

4. **Install dependencies (NuGet packages):**
   ```bash
   dotnet restore
   ```

5. **Jalankan aplikasi:**
   ```bash
   dotnet run
   ```

#### NuGet Packages yang Digunakan

| Package | Versi | Fungsi |
|---------|-------|--------|
| `Avalonia` | 12.0.5 | Framework UI desktop cross-platform |
| `Avalonia.Desktop` | 12.0.5 | Desktop platform support |
| `Avalonia.Themes.Fluent` | 12.0.5 | Base theme (Fluent Design) |
| `Avalonia.Fonts.Inter` | 12.0.5 | Font Inter untuk tipografi modern |
| `Avalonia.Controls.DataGrid` | 12.0.1 | Kontrol tabel data |
| `CommunityToolkit.Mvvm` | 8.4.1 | MVVM toolkit (source generators) |
| `Npgsql` | 10.0.3 | PostgreSQL .NET driver |
| `Dapper` | 2.1.79 | Micro-ORM untuk query mapping |
| `MessageBox.Avalonia` | 12.0.0 | Dialog konfirmasi (MessageBox) |

### :file_folder: File Structure

```bash
BajiAdminSneaker/
├── docker/
│   └── init.sql                        # DDL + Seed data (auto-run oleh Docker)
├── Models/
│   ├── DatabaseHelper.cs               # Data Access Layer (Npgsql + Dapper)
│   ├── DetailTransaksi.cs              # Model detail item transaksi
│   ├── Merek.cs                        # Model data merek sneaker
│   ├── SessionManager.cs              # Static session (current logged-in user)
│   ├── Sneaker.cs                      # Model data sneaker
│   ├── Transaksi.cs                    # Model header transaksi
│   └── User.cs                         # Model data user (admin/kasir)
├── ViewModels/
│   ├── EqualToIntConverter.cs          # IValueConverter untuk navigasi tab
│   ├── LoginViewModel.cs              # Logika autentikasi login
│   ├── MainWindowViewModel.cs         # Logika utama: CRUD Sneaker + navigasi
│   ├── RiwayatViewModel.cs            # Logika riwayat transaksi
│   ├── TransaksiViewModel.cs          # Logika transaksi penjualan
│   ├── UserManagementViewModel.cs     # Logika CRUD user management
│   └── ViewModelBase.cs               # Base class (ObservableObject)
├── Views/
│   ├── LoginWindow.axaml              # UI halaman login
│   ├── LoginWindow.axaml.cs           # Code-behind login (callback)
│   ├── MainWindow.axaml               # UI dashboard utama + sidebar
│   ├── MainWindow.axaml.cs            # Code-behind (dialog, logout, event)
│   ├── RiwayatView.axaml              # UI riwayat transaksi (master-detail)
│   ├── RiwayatView.axaml.cs           # Code-behind riwayat
│   ├── TransaksiView.axaml            # UI form transaksi + keranjang
│   ├── TransaksiView.axaml.cs         # Code-behind transaksi
│   ├── UserManagementView.axaml       # UI kelola user
│   └── UserManagementView.axaml.cs    # Code-behind user (dialog konfirmasi)
├── Styles/
│   └── NeoBrutalism.axaml             # Custom design system Neobrutalism
├── Assets/
│   └── avalonia-logo.ico              # Icon aplikasi
├── App.axaml                           # Entry point + style registration
├── App.axaml.cs                        # App initialization (LoginWindow)
├── Program.cs                          # .NET entry point (STAThread)
├── ViewLocator.cs                      # ViewModel ↔ View resolver
├── BajiAdminSneaker.csproj            # Project file (.NET 10.0)
├── docker-compose.yml                  # PostgreSQL 16 container
├── .env                                # Environment variables (DB credentials)
├── .env.example                        # Template konfigurasi environment
├── .gitignore                          # Git ignore rules
├── planning.md                         # Dokumen perencanaan implementasi
└── README.md                           # Dokumentasi project (file ini)
```

| No | File/Folder | Detail |
|----|-------------|--------|
| 1 | `Models/DatabaseHelper.cs` | Data Access Layer — semua query async (356 LOC) |
| 2 | `ViewModels/MainWindowViewModel.cs` | ViewModel utama: CRUD sneaker, navigasi, search (349 LOC) |
| 3 | `ViewModels/UserManagementViewModel.cs` | ViewModel CRUD user + role management (189 LOC) |
| 4 | `ViewModels/TransaksiViewModel.cs` | ViewModel transaksi + keranjang belanja (146 LOC) |
| 5 | `Views/MainWindow.axaml` | Layout UI dashboard dengan sidebar (170 LOC) |
| 6 | `Styles/NeoBrutalism.axaml` | Design system: button, card, input, hover effects (96 LOC) |
| 7 | `docker/init.sql` | DDL 5 tabel + 2 sequence + seed data (71 LOC) |
| 8 | **Total Source Code** | **~1977 LOC** (tanpa config & template) |

### :hammer: Build

```bash
# Build development
dotnet build

# Build release (optimized)
dotnet build -c Release

# Output: bin/Release/net10.0/
```

### :rocket: Deployment

#### Skenario A: Distribusi Source Code (Rekomendasi untuk Tugas Kuliah ⭐)

```bash
# Penerima cukup menjalankan:
docker compose up -d    # 1. Menghidupkan database
dotnet run              # 2. Menghidupkan aplikasi
```

#### Skenario B: Distribusi Binary (Self-Contained .exe)

```bash
# Build untuk Windows 64-bit:
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true

# Build untuk Linux 64-bit:
dotnet publish -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true

# Hasil di: bin/Release/net10.0/<RID>/publish/
# Penerima tidak perlu install .NET SDK
```

#### Diagram Arsitektur Deployment

```
┌─────────────────────────────────────────────────────┐
│                    HOST MACHINE                      │
│                                                      │
│   ┌──────────────┐         ┌──────────────────────┐  │
│   │BajiAdminSnkr │ ──────► │  Docker Container    │  │
│   │  (Avalonia)  │  TCP    │  ┌────────────────┐  │  │
│   │  Native App  │  :5433  │  │  PostgreSQL 16 │  │  │
│   │  (.NET 10)   │         │  │db_baji_admin_..│  │  │
│   └──────────────┘         │  └────────────────┘  │  │
│        ▲ GUI               │  Volume: pgdata      │  │
│        │ Display            └──────────────────────┘  │
│   User melihat window                                │
└─────────────────────────────────────────────────────┘
```

#### Cross-Platform Support

| Platform | Database | Aplikasi | Cara Jalankan |
|----------|----------|----------|---------------|
| **Linux** | Docker Compose / PostgreSQL lokal | `dotnet run` | Native |
| **Windows** | Docker Desktop + Compose | `dotnet run` | Native |
| **macOS** | Docker Desktop + Compose | `dotnet run` | Native |

---

## :cherry_blossom: Community

### :fire: Contribution

Kontribusi selalu diterima dan diapresiasi. Berikut cara berkontribusi:

1. **Report a bug**
   Jika menemukan bug, silakan laporkan di [Issues](https://github.com/bajiff/baji-admin-sneaker/issues).

2. **Request a feature**
   Request fitur baru dapat diajukan di [Issues](https://github.com/bajiff/baji-admin-sneaker/issues).

3. **Create a pull request**
   Fork repository, buat perubahan, dan kirim pull request.

> Jika Anda baru di open-source, pelajari lebih lanjut [di sini](https://www.digitalocean.com/community/tutorial_series/an-introduction-to-open-source) dan cara membuat pull request [di sini](https://www.digitalocean.com/community/tutorials/how-to-create-a-pull-request-on-github).

### :cactus: Branches

| Branch | Fungsi |
|--------|--------|
| `main` | Branch utama (production) |

**Steps to work with feature branch:**

1. Buat branch baru dengan prefix `feat-` (contoh: `feat-export-pdf`).
2. Setelah selesai, buat Pull Request ke `main`.

### :exclamation: Guideline

- Gunakan arsitektur **MVVM** — logika bisnis di ViewModel, bukan di code-behind.
- Semua akses database **harus async** (`async/await`).
- Setiap method database di-wrap `try-catch` — jangan biarkan exception unhandled.
- UI element menggunakan style class dari `NeoBrutalism.axaml` (e.g., `Classes="neo"`, `Classes="neo-blue"`).
- Validasi input dilakukan di ViewModel sebelum memanggil `DatabaseHelper`.

---

## :question: FAQ

**Q: Mengapa tidak menggunakan WinForms / WPF?**
A: Avalonia UI dipilih karena mendukung **cross-platform** (Linux, Windows, macOS) dengan satu codebase. WinForms dan WPF hanya berjalan di Windows.

**Q: Mengapa menggunakan Docker untuk database?**
A: Docker memastikan setup database **konsisten** di semua platform. Dosen/reviewer cukup menjalankan `docker compose up -d` tanpa perlu install PostgreSQL manual.

**Q: Apakah bisa menjalankan tanpa Docker?**
A: Ya, install PostgreSQL 16 secara manual, buat database `db_baji_admin_sneaker`, dan jalankan script `docker/init.sql`. Sesuaikan port di `DatabaseHelper.cs`.

**Q: Kenapa menggunakan port 5433 bukan 5432?**
A: Untuk menghindari konflik dengan PostgreSQL lokal yang mungkin sudah berjalan di port 5432. Port 5433 di host di-mapping ke port 5432 di container Docker.

**Q: Apa perbedaan role Admin dan Kasir?**
A: Admin memiliki akses penuh (CRUD sneaker, manajemen user, semua riwayat). Kasir hanya bisa membuat transaksi dan melihat riwayat transaksi milik sendiri.

**Q: Di mana `Form1.cs`? Kenapa tidak ada?**
A: Aplikasi ini menggunakan pattern **MVVM**, bukan code-behind tradisional seperti WinForms. Logika bisnis ada di folder `ViewModels/`, bukan di file form.

---

## :page_facing_up: Resources

- [Avalonia UI Documentation](https://docs.avaloniaui.net/)
- [CommunityToolkit.Mvvm Documentation](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/)
- [.NET 10 Documentation](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10/)
- [PostgreSQL 16 Documentation](https://www.postgresql.org/docs/16/)
- [Dapper — Simple .NET Object Mapper](https://github.com/DapperLib/Dapper)
- [Npgsql — .NET PostgreSQL Driver](https://www.npgsql.org/)
- [Docker Compose Documentation](https://docs.docker.com/compose/)

---

## :camera: Gallery

> *Screenshot aplikasi akan ditambahkan setelah demo.*

<!-- 
Tambahkan screenshot dengan format:
![Login Window](docs/screenshots/login.png)
![Dashboard Sneaker](docs/screenshots/dashboard.png)
![Transaksi](docs/screenshots/transaksi.png)
![Riwayat](docs/screenshots/riwayat.png)
![User Management](docs/screenshots/user-management.png)
-->

---

## :star2: Credit/Acknowledgment

| Nama | Peran | Kontak |
|------|-------|--------|
| **BajiLinux** | Developer | [mr.baji.smart@gmail.com](mailto:mr.baji.smart@gmail.com) |

### Dibuat untuk:

- **Mata Kuliah:** Pemrograman Visual
- **Semester:** 6 (Genap)
- **Program Studi:** S1 Teknik Informatika — Kelas TI23C
- **Jenis Tugas:** Tugas Besar

---

## :lock: License

Project ini dilisensikan di bawah [MIT License](LICENSE).

```
MIT License

Copyright (c) 2026 BajiLinux

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```
