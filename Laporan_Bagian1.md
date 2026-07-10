# LAPORAN TUGAS BESAR

# PEMROGRAMAN VISUAL

# APLIKASI DESKTOP CRUD MANAJEMEN INVENTARIS & PENJUALAN SNEAKER

# "BAJI ADMIN SNEAKER"

**Menggunakan Avalonia UI (MVVM) dan PostgreSQL**

---

Disusun Oleh:

| Keterangan | Isi |
|---|---|
| Nama Lengkap | [...] |
| NIM / NPM | [...] |
| Kelas | S1 TI23C |
| Mata Kuliah | Pemrograman Visual |
| Dosen Pengampu | [...] |
| Program Studi | [...] |
| Perguruan Tinggi | [...] |
| Tahun Akademik | [...] |

---

\newpage

# KATA PENGANTAR

Puji syukur kehadirat Tuhan Yang Maha Esa atas segala rahmat dan karunia-Nya sehingga laporan Tugas Besar mata kuliah Pemrograman Visual ini dapat diselesaikan dengan baik. Laporan ini disusun sebagai dokumentasi proses pengembangan aplikasi desktop **"Baji Admin Sneaker"** — sebuah sistem manajemen inventaris dan penjualan sneaker berbasis teknologi modern.

Aplikasi ini dibangun menggunakan framework **Avalonia UI 12.0.5** dengan arsitektur **MVVM (Model-View-ViewModel)** yang didukung oleh library **CommunityToolkit.Mvvm 8.4.1**, database **PostgreSQL 16** yang di-deploy melalui **Docker Compose**, serta mengadopsi gaya desain **Neobrutalism** untuk antarmuka pengguna. Seluruh kode ditulis dalam bahasa **C#** di atas platform **.NET 10**.

Penulis menyadari bahwa laporan ini masih jauh dari kesempurnaan. Oleh karena itu, kritik dan saran yang membangun sangat diharapkan demi perbaikan di masa mendatang.

Akhir kata, semoga laporan ini dapat memberikan manfaat dan kontribusi positif bagi pembaca.

<br>

<p align="right">[...], Juli 2026</p>
<p align="right">Penulis</p>

---

\newpage

# DAFTAR ISI

- [Cover](#laporan-tugas-besar)
- [Kata Pengantar](#kata-pengantar)
- [Daftar Isi](#daftar-isi)
- [Daftar Gambar](#daftar-gambar)
- [BAB I — Pendahuluan](#bab-i--pendahuluan)
  - [1.1 Latar Belakang](#11-latar-belakang)
  - [1.2 Tujuan](#12-tujuan)
  - [1.3 Tinjauan Pustaka](#13-tinjauan-pustaka)
- [BAB II — Alat dan Bahan](#bab-ii--alat-dan-bahan)
  - [2.1 Alat](#21-alat)
  - [2.2 Bahan](#22-bahan)
- [BAB III — Prosedur Kerja](#bab-iii--prosedur-kerja)
  - [3.1 Pembuatan Project](#31-pembuatan-project)
  - [3.2 Pembuatan Database](#32-pembuatan-database)
  - [3.3 Pembuatan Antarmuka Pengguna](#33-pembuatan-antarmuka-pengguna)
- [BAB IV — Hasil dan Pembahasan](#bab-iv--hasil-dan-pembahasan)
  - [4.1 Hasil Praktikum](#41-hasil-praktikum)
  - [4.2 Pembahasan](#42-pembahasan)
- [BAB V — Penutup](#bab-v--penutup)
  - [5.1 Kesimpulan](#51-kesimpulan)
  - [5.2 Saran](#52-saran)
- [Daftar Pustaka](#daftar-pustaka)

---

\newpage

# DAFTAR GAMBAR

| No | Keterangan | Halaman |
|---|---|---|
| Gambar 3.1 | Struktur folder project Baji Admin Sneaker | [...] |
| Gambar 3.2 | Konfigurasi NuGet Packages pada file .csproj | [...] |
| Gambar 3.3 | File docker-compose.yml dan Docker container berjalan | [...] |
| Gambar 3.4 | Skema database — Entity Relationship Diagram (ERD) | [...] |
| Gambar 3.5 | Tabel-tabel database di PostgreSQL | [...] |
| Gambar 3.6 | Style Neobrutalism pada komponen UI | [...] |
| Gambar 3.7 | Tampilan halaman Login | [...] |
| Gambar 3.8 | Dashboard utama dengan DataGrid Sneaker | [...] |
| Gambar 3.9 | Form input data sneaker (mode tambah baru) | [...] |
| Gambar 3.10 | Form edit data sneaker (mode edit) | [...] |
| Gambar 3.11 | Modul transaksi dengan keranjang belanja | [...] |
| Gambar 3.12 | Modul riwayat transaksi — daftar dan detail | [...] |
| Gambar 3.13 | Halaman manajemen user (khusus Admin) | [...] |
| Gambar 3.14 | Dialog konfirmasi hapus data | [...] |
| Gambar 4.1 | Hasil keseluruhan tampilan aplikasi | [...] |

---

\newpage

# BAB I — PENDAHULUAN

## 1.1 Latar Belakang

Perkembangan industri sneaker di Indonesia menunjukkan pertumbuhan yang signifikan dalam beberapa tahun terakhir. Bisnis penjualan sneaker, baik dalam skala besar maupun ritel, memerlukan sistem pengelolaan inventaris yang efisien dan terkomputerisasi. Pengelolaan data produk, pencatatan transaksi penjualan, serta manajemen stok secara manual tidak hanya memakan waktu, tetapi juga rentan terhadap kesalahan manusia (*human error*) yang dapat berdampak pada kerugian bisnis.

Di sisi lain, perkembangan teknologi pemrograman visual (*visual programming*) telah memungkinkan pengembangan aplikasi desktop dengan antarmuka pengguna (*GUI — Graphical User Interface*) yang modern, interaktif, dan *user-friendly*. Framework seperti **Avalonia UI** hadir sebagai solusi *cross-platform* yang memungkinkan satu kode sumber (*codebase*) dapat berjalan di berbagai sistem operasi — Windows, Linux, dan macOS — tanpa perlu modifikasi signifikan. Hal ini menjadi keunggulan tersendiri dibandingkan framework tradisional seperti Windows Forms atau WPF yang terbatas pada ekosistem Windows.

Arsitektur **MVVM (Model-View-ViewModel)** merupakan pola desain arsitektur perangkat lunak yang secara efektif memisahkan logika bisnis dari antarmuka pengguna. Pemisahan ini menghasilkan kode yang lebih terstruktur, mudah dipelihara (*maintainable*), dan mudah diuji (*testable*). Library **CommunityToolkit.Mvvm** dari Microsoft menyederhanakan implementasi pola MVVM melalui fitur *source generator* yang secara otomatis menghasilkan kode *boilerplate* seperti `INotifyPropertyChanged` dan `IRelayCommand`.

Dalam konteks basis data, **PostgreSQL** dikenal sebagai sistem manajemen basis data relasional (*RDBMS — Relational Database Management System*) bersifat *open-source* yang memiliki reputasi kuat dalam hal reliabilitas, integritas data, dan skalabilitas. Penggunaan **Docker** sebagai platform kontainerisasi memudahkan proses *deployment* dan konfigurasi server database secara konsisten di berbagai lingkungan pengembangan.

Berdasarkan latar belakang tersebut, penulis mengembangkan aplikasi desktop bernama **"Baji Admin Sneaker"** sebagai Tugas Besar mata kuliah Pemrograman Visual. Aplikasi ini dirancang sebagai sistem CRUD (*Create, Read, Update, Delete*) yang komprehensif untuk manajemen inventaris dan penjualan sneaker, dilengkapi dengan fitur autentikasi multi-role (Admin dan Kasir), modul transaksi penjualan dengan manajemen stok otomatis, riwayat transaksi, serta manajemen pengguna. Desain antarmuka mengadopsi gaya **Neobrutalism** — sebuah tren desain modern yang ditandai dengan border tebal, warna kontras, dan bayangan keras (*hard shadow*) — untuk menghasilkan tampilan yang unik dan menarik.

## 1.2 Tujuan

Tujuan dari pembuatan aplikasi "Baji Admin Sneaker" dalam Tugas Besar ini adalah sebagai berikut:

1. **Menerapkan konsep pemrograman visual** dalam pengembangan aplikasi desktop menggunakan framework **Avalonia UI 12.0.5** dan bahasa pemrograman **C#** di atas platform **.NET 10**.
2. **Mengimplementasikan arsitektur MVVM** (*Model-View-ViewModel*) menggunakan library **CommunityToolkit.Mvvm 8.4.1** untuk memisahkan logika bisnis dari tampilan antarmuka pengguna secara terstruktur.
3. **Mengembangkan sistem CRUD** (*Create, Read, Update, Delete*) yang lengkap untuk manajemen data sneaker, meliputi penambahan, pembacaan, pembaruan, dan penghapusan data produk.
4. **Mengintegrasikan database PostgreSQL 16** sebagai penyimpanan data persisten melalui library **Npgsql 10.0.3** (PostgreSQL driver untuk .NET) dan **Dapper 2.1.79** (micro-ORM) untuk operasi query yang efisien.
5. **Mengimplementasikan fitur autentikasi dan otorisasi multi-role** yang membedakan hak akses antara pengguna dengan role **Admin** (akses penuh) dan **Kasir** (akses terbatas pada transaksi dan riwayat).
6. **Membangun modul transaksi penjualan** dengan fitur keranjang belanja (*shopping cart*), pengelolaan stok otomatis, dan pencatatan riwayat transaksi.
7. **Menerapkan kontainerisasi database** menggunakan **Docker Compose** untuk memudahkan proses *deployment* dan konfigurasi lingkungan pengembangan.
8. **Mengimplementasikan desain antarmuka Neobrutalism** sebagai eksplorasi tren desain UI modern yang unik dan berbeda dari desain konvensional.

## 1.3 Tinjauan Pustaka

### 1.3.1 Avalonia UI

**Avalonia UI** adalah framework antarmuka pengguna (*UI framework*) bersifat *open-source* untuk platform .NET yang memungkinkan pengembangan aplikasi desktop *cross-platform*. Berbeda dengan WPF (*Windows Presentation Foundation*) yang hanya berjalan di Windows, Avalonia UI mendukung sistem operasi Windows, Linux, macOS, serta platform mobile (iOS, Android) dan web (WebAssembly) melalui satu *codebase* tunggal (AvaloniaUI, 2024).

Avalonia UI menggunakan bahasa markup **AXAML** (*Avalonia XAML*) — varian dari XAML (*eXtensible Application Markup Language*) — untuk mendefinisikan tampilan antarmuka secara deklaratif. Framework ini mendukung fitur modern seperti *compiled bindings*, *data templates*, *styles*, *animations*, dan *reactive extensions*. Versi 12.x yang digunakan dalam project ini menghadirkan peningkatan performa signifikan, dukungan *compiled bindings by default*, serta integrasi yang lebih baik dengan ekosistem .NET terkini (AvaloniaUI, 2024).

Keunggulan utama Avalonia UI meliputi: (a) *cross-platform* tanpa abstraksi tambahan, (b) sintaks XAML yang familiar bagi pengembang WPF/UWP, (c) *rendering engine* berbasis Skia yang performan, (d) dukungan komunitas aktif dan ekosistem *package* yang berkembang, dan (e) kompatibilitas penuh dengan arsitektur MVVM.

### 1.3.2 Arsitektur MVVM (Model-View-ViewModel)

**MVVM** (*Model-View-ViewModel*) adalah pola arsitektur perangkat lunak yang dikembangkan oleh Microsoft sebagai evolusi dari pola MVC (*Model-View-Controller*) dan MVP (*Model-View-Presenter*). Pola ini secara spesifik dirancang untuk pengembangan aplikasi dengan antarmuka pengguna berbasis *data binding* (Microsoft, 2023).

Arsitektur MVVM terdiri dari tiga komponen utama:

- **Model**: Representasi data dan logika bisnis. Bertanggung jawab atas akses data, validasi, dan aturan bisnis. Dalam konteks project ini, Model mencakup kelas entitas (`Sneaker`, `Merek`, `User`, `Transaksi`, `DetailTransaksi`) serta kelas akses data (`DatabaseHelper`).
- **View**: Lapisan presentasi yang mendefinisikan struktur dan tampilan antarmuka pengguna. Ditulis dalam AXAML dan bertanggung jawab atas rendering visual. View tidak mengandung logika bisnis dan hanya berkomunikasi dengan ViewModel melalui mekanisme *data binding*.
- **ViewModel**: Lapisan perantara yang mengekspos data dari Model dalam format yang mudah dikonsumsi oleh View. ViewModel mengimplementasikan *observable properties* dan *commands* yang di-*bind* oleh View. Pemisahan ini memungkinkan pengujian unit (*unit testing*) pada logika bisnis tanpa ketergantungan pada komponen UI.

Keuntungan MVVM: (a) *separation of concerns* yang jelas, (b) kemudahan *unit testing*, (c) *reusability* kode, (d) kolaborasi paralel antara pengembang UI dan logika bisnis, dan (e) *maintainability* jangka panjang.

### 1.3.3 CommunityToolkit.Mvvm

**CommunityToolkit.Mvvm** (sebelumnya dikenal sebagai *Microsoft MVVM Toolkit*) adalah library resmi dari Microsoft yang menyediakan implementasi MVVM ringan (*lightweight*), *platform-agnostic*, dan modern untuk .NET. Library ini memanfaatkan fitur *source generator* dari C# untuk secara otomatis menghasilkan kode *boilerplate* yang biasanya dibutuhkan dalam implementasi MVVM (Microsoft, 2024).

Fitur utama yang digunakan dalam project ini:
- **`[ObservableProperty]`**: Atribut yang secara otomatis men-generate properti publik dengan notifikasi perubahan (`INotifyPropertyChanged`) dari sebuah *backing field* privat.
- **`[RelayCommand]`**: Atribut yang secara otomatis men-generate implementasi `IRelayCommand` dari sebuah method, mendukung method *async* (`Task`).
- **`ObservableObject`**: Kelas dasar yang mengimplementasikan `INotifyPropertyChanged` dan `INotifyPropertyChanging`.
- **Partial methods**: Seperti `OnPropertyNameChanged()` yang dipanggil otomatis saat properti berubah.

### 1.3.4 PostgreSQL

**PostgreSQL** adalah sistem manajemen basis data relasional-objek (*Object-Relational Database Management System / ORDBMS*) bersifat *open-source* yang telah dikembangkan selama lebih dari 35 tahun. PostgreSQL dikenal karena reliabilitas tinggi, kekayaan fitur, dan kepatuhan terhadap standar SQL (The PostgreSQL Global Development Group, 2024).

Fitur PostgreSQL yang dimanfaatkan dalam project ini meliputi: (a) tipe data `SERIAL` untuk *auto-increment* primary key, (b) `SEQUENCE` untuk pembuatan kode unik secara berurutan, (c) *constraint* `CHECK` untuk validasi data di level database, (d) *referential integrity* melalui `FOREIGN KEY` dengan opsi `ON UPDATE CASCADE` dan `ON DELETE RESTRICT/CASCADE`, (e) transaksi ACID (*Atomicity, Consistency, Isolation, Durability*) untuk menjamin konsistensi data pada operasi multi-tabel, dan (f) fungsi *hashing* untuk keamanan password.

### 1.3.5 Npgsql dan Dapper

**Npgsql** adalah *data provider* ADO.NET untuk PostgreSQL yang bersifat *open-source*. Npgsql menyediakan koneksi langsung dari aplikasi .NET ke database PostgreSQL dan mendukung fitur-fitur PostgreSQL secara komprehensif termasuk operasi *asynchronous*, *prepared statements*, dan *connection pooling* (Npgsql Development Team, 2024).

**Dapper** adalah *micro-ORM* (*Object-Relational Mapper*) yang dikembangkan oleh tim Stack Overflow. Berbeda dengan ORM *full-featured* seperti Entity Framework, Dapper berfokus pada performa tinggi dan kesederhanaan. Dapper memetakan hasil query SQL langsung ke objek C# melalui *convention-based mapping*, tanpa overhead tambahan dari *change tracking* atau *lazy loading* (Stack Overflow, 2024). Metode utama yang digunakan: `QueryAsync<T>` (SELECT), `ExecuteAsync` (INSERT/UPDATE/DELETE), dan `ExecuteScalarAsync<T>` (SELECT scalar).

### 1.3.6 Docker dan Docker Compose

**Docker** adalah platform kontainerisasi yang memungkinkan pengemasan aplikasi beserta seluruh dependensinya ke dalam unit terisolasi yang disebut *container*. **Docker Compose** adalah alat untuk mendefinisikan dan menjalankan aplikasi Docker multi-container melalui file konfigurasi YAML (Docker Inc., 2024).

Dalam project ini, Docker Compose digunakan untuk menjalankan server PostgreSQL 16 (image: `postgres:16-alpine`) dalam container terisolasi. Pendekatan ini memberikan keuntungan: (a) konsistensi lingkungan pengembangan, (b) kemudahan *setup* tanpa instalasi PostgreSQL secara manual, (c) isolasi dari sistem host, (d) portabilitas konfigurasi, dan (e) kemudahan *cleanup*.

### 1.3.7 Desain Neobrutalism

**Neobrutalism** (atau *Neo-Brutalism*) adalah tren desain antarmuka pengguna yang terinspirasi dari gerakan arsitektur Brutalisme (*Brutalist Architecture*). Gaya ini ditandai dengan karakteristik visual yang khas (Dribbble, 2023):

- **Border tebal dan keras**: Garis pembatas dengan ketebalan menonjol (umumnya 2–4px), tanpa *border-radius* (sudut tajam / *sharp corners*).
- **Bayangan keras (*hard shadow*)**: Box shadow tanpa *blur*, menciptakan efek 3D yang tegas (contoh: `5px 5px 0 0 #000`).
- **Warna kontras tinggi**: Penggunaan warna primer yang cerah dan berani, dikombinasikan dengan latar belakang netral.
- **Tipografi tebal (*bold typography*)**: Penggunaan font weight *Bold* atau *Black* yang dominan.
- **Interaksi nyata (*tangible interactions*)**: Efek hover dan *pressed* yang memberikan feedback visual jelas, seperti pergeseran posisi elemen.

---

\newpage

# BAB II — ALAT DAN BAHAN

## 2.1 Alat

Berikut adalah perangkat keras dan perangkat lunak yang digunakan dalam pengembangan aplikasi "Baji Admin Sneaker":

### 2.1.1 Perangkat Keras

| No | Komponen | Spesifikasi |
|---|---|---|
| 1 | Komputer / Laptop | Sistem operasi Linux |
| 2 | Prosesor | [...] |
| 3 | RAM | Minimal 4 GB (rekomendasi 8 GB) |
| 4 | Penyimpanan | Minimal 10 GB ruang kosong |
| 5 | Koneksi Internet | Untuk mengunduh dependencies dan Docker images |

### 2.1.2 Perangkat Lunak

| No | Software | Versi | Fungsi |
|---|---|---|---|
| 1 | .NET SDK | 10.0 | Platform runtime dan compiler C# |
| 2 | IDE / Code Editor | JetBrains Rider / VS Code | Lingkungan pengembangan terintegrasi |
| 3 | Docker Desktop / Docker Engine | Latest | Kontainerisasi database PostgreSQL |
| 4 | Docker Compose | v2.x | Orkestrasi container |
| 5 | Git | Latest | Version control system |
| 6 | Terminal / Shell | Bash / Zsh | Eksekusi perintah command-line |
| 7 | pgAdmin / psql | Latest | Manajemen dan monitoring database |

## 2.2 Bahan

Berikut adalah library, framework, dan dependensi yang digunakan sebagai bahan pengembangan:

### 2.2.1 Framework dan Library Utama

| No | Package | Versi | Fungsi |
|---|---|---|---|
| 1 | Avalonia | 12.0.5 | Framework UI utama (*cross-platform*) |
| 2 | Avalonia.Desktop | 12.0.5 | Target platform desktop |
| 3 | Avalonia.Themes.Fluent | 12.0.5 | Tema visual Fluent Design |
| 4 | Avalonia.Fonts.Inter | 12.0.5 | Font Inter sebagai *default typeface* |
| 5 | Avalonia.Controls.DataGrid | 12.0.1 | Komponen tabel data (*DataGrid*) |
| 6 | CommunityToolkit.Mvvm | 8.4.1 | Library MVVM dengan *source generator* |
| 7 | Npgsql | 10.0.3 | ADO.NET driver untuk PostgreSQL |
| 8 | Dapper | 2.1.79 | Micro-ORM untuk mapping query-to-object |
| 9 | MessageBox.Avalonia | 12.0.0 | Dialog box (konfirmasi, peringatan) |
| 10 | AvaloniaUI.DiagnosticsSupport | 2.2.1 | Developer tools (hanya mode Debug) |

### 2.2.2 Database dan Infrastruktur

| No | Komponen | Versi | Fungsi |
|---|---|---|---|
| 1 | PostgreSQL | 16 (Alpine) | Sistem manajemen basis data relasional |
| 2 | Docker Image | postgres:16-alpine | Image container PostgreSQL ringan |

### 2.2.3 Bahasa Pemrograman dan Markup

| No | Bahasa | Kegunaan |
|---|---|---|
| 1 | C# (.NET 10) | Logika bisnis, ViewModel, Model, dan data access |
| 2 | AXAML (Avalonia XAML) | Definisi layout dan antarmuka pengguna |
| 3 | SQL (PostgreSQL) | Definisi skema database, query data, dan seed data |
| 4 | YAML | Konfigurasi Docker Compose |

---

\newpage
