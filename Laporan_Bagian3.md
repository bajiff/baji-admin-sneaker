# BAB IV — HASIL DAN PEMBAHASAN

## 4.1 Hasil Praktikum

Setelah melalui keseluruhan tahapan prosedur kerja dari inisialisasi project, pembuatan skema database relasional di dalam kontainer Docker, hingga implementasi antarmuka pengguna berbasis XAML dan arsitektur MVVM, aplikasi desktop **"Baji Admin Sneaker"** telah berhasil dibangun dan dijalankan dengan sempurna pada lingkungan sistem operasi Linux.

Aplikasi ini berhasil merealisasikan seluruh kebutuhan fungsionalitas manajemen inventaris dan transaksi penjualan ritel sneaker dalam satu antarmuka yang kohesif, cepat, serta responsif. Berikut adalah rekapitulasi spesifikasi hasil implementasi teknis project:

| Aspek Teknis | Detail Implementasi |
|---|---|
| **Nama Aplikasi** | Baji Admin Sneaker |
| **Platform Target** | Desktop Cross-Platform (.NET 10 WinExe — Linux, Windows, macOS) |
| **UI Framework** | Avalonia UI v12.0.5 dengan tipe markup AXAML |
| **Arsitektur Kode** | MVVM (Model-View-ViewModel) via CommunityToolkit.Mvvm v8.4.1 |
| **Penyimpanan Data** | PostgreSQL v16 Alpine (diorkestrasi via Docker Compose) |
| **Akses Data & ORM** | Npgsql v10.0.3 (Driver) & Dapper v2.1.79 (Micro-ORM) |
| **Total Berkas Kode** | 25 berkas C#, AXAML, SQL, dan YAML (~1.977 Baris Kode) |
| **Sistem Desain UI** | Kustom Neobrutalism (Palet warna kontras, batas tebal 3px, sudut tajam 0px) |
| **Manajemen Peran** | Multi-Role (Admin — Akses Penuh; Kasir — Akses Terbatas) |

<br>

>[!NOTE]
>[📷 Gambar 4.1: Hasil keseluruhan tampilan aplikasi Baji Admin Sneaker saat berjalan di sistem operasi Linux]

Secara fungsional, hasil praktikum terbagi menjadi 5 modul operasi utama yang telah diuji keandalannya:

### 1. Hasil Pengujian Modul Autentikasi (`LoginWindow`)
- **Pemeriksaan Kredensial**: Sistem berhasil memverifikasi input `Username` dan `Password` terhadap tabel `TBL_USER` di PostgreSQL setelah password dienkripsi secara *on-the-fly* menggunakan algoritma `SHA-256`.
- **Manajemen Sesi (`SessionManager`)**: Saat login berhasil, data pengguna aktif langsung disimpan dalam memori statis. Jika login sebagai **Admin**, properti `IsAdmin` bernilai `true` dan sistem memberikan hak akses penuh. Jika login sebagai **Kasir**, properti `IsAdmin` bernilai `false` dan sistem secara otomatis menyembunyikan fungsi administrasi.
- **Validasi & Error Handling**: Apabila kolom input dikosongkan atau kombinasi username/password salah, sistem tidak mengalami *crash*, melainkan menampilkan pesan status peringatan warna merah/kuning pada bagian *Status Bar* bawah layar.

### 2. Hasil Pengujian Modul Inventaris Sneaker (`MainWindow` — Tab 0)
- **Tampilan Tabel DataGrid**: Menampilkan secara rapi daftar inventaris dari tabel `TBL_SNEAKER` yang telah di-`JOIN` dengan `TBL_MEREK`. Seluruh kolom (Kode, Nama Model, Merek, Harga berformat Rupiah `N2`, dan Stok) ter-render dengan jelas bergaris tegas tebal.
- **Pencarian Real-Time**: Ketika karakter diketikkan pada kolom pencarian (`TextBox Text="{Binding SearchText}"`), daftar pada `DataGrid` langsung tersaring secara seketika (*case-insensitive*) baik berdasarkan Nama Model, Kode, maupun Merek tanpa ada jeda atau pemuatan ulang dari database (*in-memory LINQ filtering*).
- **Pembatasan Hak Akses (*Role-Based Read-Only*)**: Pada saat pengguna dengan role **Kasir** mengakses halaman ini, form di sebelah kiri secara otomatis dalam kondisi `IsReadOnly="True"` dan seluruh tombol aksi (`TAMBAH BARU`, `SIMPAN`, `HAPUS`) disembunyikan. Sebaliknya, saat diakses oleh **Admin**, seluruh form dapat disunting untuk melakukan operasi penambahan (*Insert*) dengan pembuatan kode otomatis `SNKxxx`, penyuntingan (*Update*), serta penghapusan (*Delete*) disertai dialog konfirmasi modal dari `MessageBox.Avalonia`.

### 3. Hasil Pengujian Modul Transaksi Penjualan (`TransaksiView` — Tab 1)
- **Seleksi Barang & Rincian**: `ComboBox` pemilihan sneaker berhasil menampilkan eksklusif daftar sepatu yang memiliki stok di atas nol (`Stok > 0`). Ketika sepatu dipilih, kotak rincian abu-abu seketika memunculkan Kode, Harga Satuan, dan Sisa Stok.
- **Logika Keranjang Belanja (*Shopping Cart*)**: Saat tombol "TAMBAH KE KERANJANG" ditekan, sistem berhasil memvalidasi apakah kuantitas input ditambah kuantitas barang yang sudah ada di keranjang melebihi sisa stok database. Jika tidak melebihi, item berhasil masuk ke tabel kanan (`DataGrid CartItems`) dan `TotalHarga` langsung mengakumulasikan seluruh `Subtotal` item. Item dalam keranjang juga dapat dihapus sewaktu-waktu sebelum disimpan.
- **Penyimpanan Transaksi & Manajemen Stok**: Saat tombol **SIMPAN** ditekan, sistem berhasil menghasilkan kode transaksi unik `TRXxxx`, menyisipkan header transaksi dan seluruh baris detail item ke database, sekaligus **memotong kuantitas stok barang (`Stok - Jumlah`) di tabel `TBL_SNEAKER` secara sinkron**.

### 4. Hasil Pengujian Modul Riwayat Transaksi (`RiwayatView` — Tab 2)
- **Tata Letak Master-Detail**: Bagian atas menampilkan daftar riwayat transaksi lengkap dengan format tanggal `dd/MM/yyyy HH:mm`. Ketika pengguna mengklik salah satu baris transaksi pada tabel atas, metode partial `OnSelectedTransaksiChanged` secara otomatis mengambil `IdTransaksi` dan menampilkan daftar barang yang dibeli pada tabel di bagian bawah layar.
- **Isolasi Riwayat Multi-Role**: Pengujian menunjukkan bahwa Admin dapat memantau riwayat penjualan dari semua kasir yang bertugas, sementara Kasir yang login hanya dapat melihat catatan riwayat transaksi yang dilayaninya sendiri.

### 5. Hasil Pengujian Modul Manajemen User (`UserManagementView` — Tab 3)
- **Menu Rahasia Admin**: Tombol navigasi menu "KELOLA USER" pada *Sidebar* sama sekali tidak muncul apabila sesi aktif berstatus Kasir (`IsVisible="{Binding IsAdmin}"`).
- **Eksekusi CRUD Akun**: Admin berhasil menambahkan pengguna baru dengan role `admin` maupun `kasir`, menyunting profil/password pengguna yang sudah ada, serta menghapus akun yang tidak lagi aktif.
- **Proteksi Hapus Akun Sendiri**: Ketika Admin mencoba menekan tombol `HAPUS USER` pada baris data miliknya sendiri, sistem langsung menolak perintah tersebut dengan pesan status: *"Peringatan: Anda tidak bisa menghapus akun Anda sendiri!"*, sehingga mencegah insiden akun Admin tunggal terhapus dari sistem.

---

## 4.2 Pembahasan

### 4.2.1 Analisis Penerapan Arsitektur MVVM dengan CommunityToolkit.Mvvm

Penerapan pola desain **MVVM (Model-View-ViewModel)** pada project Baji Admin Sneaker terbukti memberikan keuntungan arsitektural yang signifikan dibandingkan gaya pemrograman GUI konvensional berbasis *event-driven code-behind*. 

Melalui penggunaan **`CommunityToolkit.Mvvm` (v8.4.1)**, pengembang tidak perlu lagi menulis secara manual implementasi antarmuka `INotifyPropertyChanged` pada setiap properti maupun pembungkus `ICommand` pada setiap aksi tombol. Fitur *C# Source Generators* bekerja di balik layar saat waktu kompilasi untuk mengubah atribut seperti `[ObservableProperty]` dan `[RelayCommand]` menjadi kode yang lengkap dan teroptimasi. 

Sebagai contoh, pada `MainWindowViewModel.cs`, deklarasi ringkas:
```csharp
[ObservableProperty] private string _searchText = string.Empty;
```
secara otomatis menghasilkan properti publik `SearchText` yang dilengkapi pemanggilan `OnPropertyChanged()` serta memicu eksekusi metode kait (*hook method*) `OnSearchTextChanged(string value)`. Hal ini secara drastis mengurangi ukuran *boilerplate code*, meminimalkan risiko *human error* (seperti kesalahan mengetik nama string properti pada notifikasi), dan menjadikan kode jauh lebih bersih (*clean code*).

Pemisahan yang tegas antara berkas presentasi visual (`.axaml`) dan logika bisnis (`.cs`) juga membuat antarmuka pengguna dapat disesuaikan secara total tanpa merusak alur pengolahan data. Seluruh interaksi dari antarmuka dikendalikan murni melalui mekanisme **Compiled Bindings XAML** (`x:DataType="vm:...ViewModel"`), yang menjamin bahwa kesalahan pengikatan data akan langsung terdeteksi sebagai *compiler error* di IDE sebelum aplikasi sempat dijalankan.

---

### 4.2.2 Analisis Efisiensi Lapisan Akses Data dengan Dapper Micro-ORM

Untuk komunikasi antara aplikasi .NET dan database PostgreSQL, project ini sengaja tidak menggunakan ORM kelas berat (*full-fledged ORM*) seperti Entity Framework Core, melainkan mengadopsi **Dapper (v2.1.79)** sebagai *Micro-ORM*. 

Pemilihan Dapper memberikan beberapa keunggulan teknis yang sangat krusial bagi aplikasi desktop yang menuntut responsivitas tinggi:
1. **Performa Mendekati ADO.NET Murni**: Dapper bekerja hanya dengan melakukan pemetaan (*mapping*) dari pembaca baris data (`IDataReader`) langsung ke dalam properti objek C# (`Sneaker`, `Transaksi`, `User`) melalui mekanisme *reflection emit* yang disimpan di *cache*. Dapper tidak memiliki beban (*overhead*) dari *Change Tracking*, *Lazy Loading proxy*, maupun pembentukan *Abstract Syntax Tree (AST)* yang sering membuat ORM berat menjadi lambat pada eksekusi query sederhana.
2. **Kendali Penuh atas SQL (*Raw SQL Mastery*)**: Pengembang memiliki kebebasan penuh untuk merancang query SQL yang paling optimal, seperti penggunaan `JOIN` antar tabel `TBL_SNEAKER` dan `TBL_MEREK` pada `GetAllSneakerAsync()`. Hal ini memungkinkan pemanfaatan fitur asli PostgreSQL secara maksimal.
3. **Pencegahan Mutlak terhadap SQL Injection**: Seluruh eksekusi query pada `DatabaseHelper.cs` menggunakan **Parameterized Queries**. Sebagai contoh, pada metode `InsertSneakerAsync(Sneaker sneaker)`:
   ```csharp
   const string sql = @"INSERT INTO tbl_sneaker (kodesneaker, namamodel, harga, stok, idmerek) 
                        VALUES (@KodeSneaker, @NamaModel, @Harga, @Stok, @IdMerek)";
   await conn.ExecuteAsync(sql, sneaker);
   ```
   Dapper secara otomatis mengekstrak properti dari objek `sneaker` dan meneruskannya ke driver `Npgsql` sebagai parameter terikat (*bound parameters*). Dengan demikian, input berbahaya dari pengguna (seperti tanda kutip tunggal `' OR '1'='1`) akan selalu diperlakukan sebagai literal data biasa oleh *query planner* PostgreSQL, menutup rapat celah eksploitasi *SQL Injection*.

---

### 4.2.3 Analisis Keandalan Mekanisme Database Transaction ACID

Salah satu tantangan terbesar dalam aplikasi manajemen penjualan dan inventaris adalah menjaga konsistensi data saat terjadi transaksi belanja yang melibatkan banyak barang sekaligus. Apabila aplikasi menyimpan header transaksi terlebih dahulu lalu menyisipkan detail barang satu per satu tanpa mekanisme pengaman, maka kegagalan jaringan, putus listrik, atau kesalahan sistem di tengah proses dapat menyebabkan data korup — misalnya transaksi tercatat di riwayat, tetapi stok barang di gudang tidak berkurang, atau sebaliknya.

Untuk mengeliminasi risiko tersebut, metode `DatabaseHelper.InsertTransaksiAsync` menerapkan mekanisme **Database Transaction berbasis ACID (Atomicity, Consistency, Isolation, Durability)** menggunakan pembungkus:
```csharp
await using var transaction = await conn.BeginTransactionAsync();
```

Analisis penerapan sifat ACID pada alur transaksi Baji Admin Sneaker:
- **Atomicity (Keutuhan)**: Seluruh rangkaian operasi (1 kali `INSERT` ke `TBL_TRANSAKSI`, *N* kali `INSERT` ke `TBL_DETAIL_TRANSAKSI`, dan *N* kali `UPDATE` pemotongan stok pada `TBL_SNEAKER`) diperlakukan sebagai satu satuan kerja yang tidak dapat dipisahkan (*all-or-nothing*). Apabila terjadi *exception* pada item barang ke-3 dari 5 item di keranjang, blok `catch` akan mengeksekusi `await transaction.RollbackAsync()`. Hasilnya, database seketika mengembalikan tabel `TBL_TRANSAKSI`, `TBL_DETAIL_TRANSAKSI`, dan `TBL_SNEAKER` ke kondisi tepat sebelum tombol "SIMPAN" ditekan. Tidak ada transaksi "setengah jadi" yang tersisa di database.
- **Consistency (Konsistensi)**: Pemotongan stok langsung diverifikasi oleh *constraint* database (`CHECK (Stok >= 0)` pada tabel `TBL_SNEAKER`). Apabila karena suatu *race condition* (misalnya dua kasir menekan tombol beli di detik yang sama untuk barang yang stoknya tinggal 1) pemotongan stok menghasilkan angka minus, PostgreSQL akan langsung melemparkan *check constraint violation error*. Error ini ditangkap oleh blok `try-catch`, memicu `RollbackAsync()`, dan konsistensi stok gudang tetap terjaga.
- **Isolation (Isolasi)**: Operasi transaksi dilakukan dalam sesi isolasi khusus sehingga proses hitung dan potong stok tidak terganggu oleh pembacaan query dari koneksi pengguna lain sebelum transaksi di-`CommitAsync()`.
- **Durability (Ketahanan)**: Setelah `await transaction.CommitAsync()` berhasil dieksekusi, perubahan data langsung ditulis secara permanen ke *Write-Ahead Log (WAL)* PostgreSQL yang terhubung ke volume `pgdata` Docker, sehingga data tidak akan hilang meskipun server dimatikan secara mendadak sesaat setelah transaksi selesai.

---

### 4.2.4 Analisis Keamanan Autentikasi dan Isolasi Multi-Role

Dari aspek keamanan dan manajemen hak akses pengguna, aplikasi Baji Admin Sneaker menerapkan dua lapisan kontrol utama:

1. **Keamanan Kredensial dengan Cryptographic Hashing**:
   Menyimpan password dalam bentuk *plaintext* merupakan pelanggaran fatal standar keamanan informasi. Pada aplikasi ini, metode `DatabaseHelper.HashPassword(string password)` memanfaatkan kelas `SHA256` dari namespace `System.Security.Cryptography` (.NET 10) untuk mengonversi string masukan menjadi *hash digest* 64 karakter heksadesimal:
   ```csharp
   public static string HashPassword(string password)
   {
       var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
       return Convert.ToHexStringLower(bytes);
   }
   ```
   Karena sifat fungsi *cryptographic hash* yang satu arah (*one-way function*), nilai hash ini tidak dapat dikembalikan lagi menjadi teks asli. Ketika pengguna login, input password di-hash terlebih dahulu dan dibandingkan dengan nilai hash yang tersimpan di kolom `Password` tabel `TBL_USER`. Dengan demikian, seandainya ada pihak yang berhasil meretas atau mengakses tabel database, mereka tetap tidak dapat membaca password asli pengguna.

2. **Isolasi Tampilan dan Data Berbasis Peran (*Role-Based Access Control / RBAC*)**:
   Manajemen peran (`admin` dan `kasir`) diterapkan secara konsisten di tingkat antarmuka maupun tingkat *data access layer*:
   - Di tingkat antarmuka (*UI Level*), properti `User.IsAdmin` digunakan sebagai pengontrol *visibility binding* dan *read-only binding* pada XAML. Menu navigasi "KELOLA USER" dan form penambahan/penghapusan Sneaker secara otomatis disembunyikan dari layar Kasir.
   - Di tingkat lapisan data (*Data Access Level*), keamanan tidak hanya bergantung pada penyembunyian tombol UI. Pada `RiwayatViewModel.cs`, sistem melakukan pengecekan logis sebelum menjalankan query SQL ke PostgreSQL:
     ```csharp
     var list = SessionManager.IsAdmin
         ? await DatabaseHelper.GetAllTransaksiAsync()
         : await DatabaseHelper.GetTransaksiByUserAsync(SessionManager.CurrentUser!.IdUser);
     ```
     Dengan arsitektur ini, seorang Kasir tidak hanya dilarang mengedit data, tetapi memang **secara fisik tidak pernah menerima aliran data transaksi milik kasir lain dari database**, menjaga kerahasiaan dan integritas operasional masing-masing staf.

---

### 4.2.5 Analisis Portabilitas Infrastruktur dengan Kontainerisasi Docker

Pemanfaatan **Docker Compose** dan image **`postgres:16-alpine`** memberikan kemudahan serta keandalan infrastruktur yang luar biasa selama proses pengembangan dan pengujian Tugas Besar ini.

Secara tradisional, pengembangan aplikasi database memerlukan tahapan instalasi server database secara manual di sistem operasi host, pengaturan *service systemd*, konfigurasi *port firewall*, pembuatan *user* dan *role* melalui terminal, hingga eksekusi *script DD/DML* satu per satu. Proses konvensional ini sangat rentan terhadap *environment discrepancy* — yaitu fenomena "jalan di laptop saya, tetapi error saat dijalankan di komputer dosen penguji" karena perbedaan versi atau konfigurasi PostgreSQL di komputer host yang berbeda.

Melalui pendekatan kontainerisasi yang diterapkan pada berkas `docker-compose.yml`, seluruh infrastruktur database beserta dependensinya dikemas dalam satu lingkungan terisolasi. Ketika perintah `docker-compose up -d` dijalankan di mesin manapun yang memiliki Docker Engine:
1. Docker mengunduh image `postgres:16-alpine` berukuran sangat ringan (~80 MB).
2. Kontainer langsung membuat *instance* database `db_baji_admin_sneaker` dengan kredensial dari file `.env`.
3. Skrip `docker/init.sql` otomatis dieksekusi oleh mekanisme `docker-entrypoint-initdb.d/` untuk membangun 5 tabel, 2 sequence, dan menyisipkan data awal.
4. Volume lokal `pgdata` dipetakan ke host, memastikan data persisten meskipun kontainer di-restart berulang kali.

Arsitektur ini menjamin portabilitas 100%. Aplikasi Baji Admin Sneaker dapat langsung dikompilasi dan diuji di lingkungan Linux, Windows, maupun macOS tanpa perlu khawatir akan masalah konfigurasi database lokal.

---

### 4.2.6 Analisis Estetika dan Usability Desain UI Neobrutalism

Pemilihan gaya desain visual **Neobrutalism** pada XAML (`Styles/NeoBrutalism.axaml`) terbukti tidak hanya memberikan estetika visual yang unik dan menonjol, tetapi juga meningkatkan nilai *usability* (kebolehgerakan) antarmuka secara keseluruhan.

Gaya desain konvensional modern seringkali didominasi oleh elemen-elemen minimalis yang tipis, bayangan yang sangat halus (*ultra-soft drop shadows*), dan sudut melengkung besar (*rounded corners*). Meskipun terlihat bersih, desain seperti itu terkadang membuat batas antar elemen interaktif (seperti tombol dan kotak input) menjadi kurang tegas di mata pengguna, terutama saat aplikasi digunakan di lingkungan kerja kasir toko ritel yang membutuhkan kecepatan dan ketepatan klik kursor tinggi.

Penerapan Neobrutalism pada Baji Admin Sneaker memecahkan masalah tersebut dengan karakteristik visual yang tegas:
- **Garis Batas (`BorderThickness="3" BorderBrush="#1C293C"`)**: Memberikan pemisahan visual yang sangat jelas antara area tabel data, form input, dan tombol aksi. Pengguna tidak akan pernah ragu di mana batas sebuah tombol berada.
- **Palet Warna Kontras & Fungsional**: Penggunaan warna kuning cerah (`#FDC800`) sebagai tombol aksi utama menarik perhatian mata ke alur utama aplikasi (misalnya tombol "TAMBAH KE KERANJANG"). Warna biru (`#3B82F6`) secara konsisten digunakan untuk menyimpan data, sedangkan merah kontras (`#FF4A4A`) secara eksklusif menandakan aksi destruktif (seperti "HAPUS" atau "LOGOUT"). Pewarnaan fungsional ini mempercepat *cognitive load* pengguna dalam mengenali fungsi tombol.
- **Feedback Taktil Nyata (`translate(-2px, -2px)` & `translate(2px, 2px)`)**: Ketika kursor diarahkan ke tombol (`:pointerover`), tombol sedikit tergeser ke atas kiri seolah-olah "terangkat" dari bayangannya. Ketika tombol ditekan (`:pressed`), tombol bergeser ke bawah kanan seolah-olah "tertekan" menempel ke layar. Umpan balik mikro-animasi (*micro-interaction*) ini memberikan respons visual seketika yang mengonfirmasi bahwa input klik pengguna telah berhasil diterima oleh sistem.

---

\newpage

# BAB V — PENUTUP

## 5.1 Kesimpulan

Berdasarkan hasil analisa, implementasi prosedural, dan pengujian mendalam yang telah dilakukan dalam pembuatan aplikasi **"Baji Admin Sneaker"** sebagai Tugas Besar mata kuliah Pemrograman Visual, dapat ditarik 5 poin kesimpulan utama sebagai berikut:

1. **Keberhasilan Implementasi Pemrograman Visual Cross-Platform**: Framework **Avalonia UI v12.0.5** dengan platform .NET 10 terbukti sangat andal dan efisien untuk membangun aplikasi desktop bernuansa modern yang berkinerja tinggi serta mampu berjalan lintas platform di lingkungan Linux, Windows, dan macOS melalui satu *codebase* tunggal.
2. **Efektivitas Arsitektur MVVM & C# Source Generators**: Penerapan pola arsitektur **MVVM (Model-View-ViewModel)** dengan dukungan library **`CommunityToolkit.Mvvm` v8.4.1** berhasil memisahkan secara sempurna antara lapisan presentasi XAML (`View`) dan logika pengolahan data (`ViewModel` & `Model`). Penggunaan atribut `[ObservableProperty]` dan `[RelayCommand]` secara drastis mengeliminasi penulisan kode *boilerplate* manual, menjadikan struktur kode lebih bersih, mudah dipelihara (*maintainable*), dan mudah diperluas (*extensible*).
3. **Keandalan Akses Data & Integritas Transaksi ACID**: Kombinasi **PostgreSQL 16** dan Micro-ORM **Dapper v2.1.79** menghasilkan eksekusi query SQL yang sangat cepat, efisien, dan aman dari ancaman *SQL Injection* berkat implementasi *Parameterized Queries*. Khusus pada modul penjualan, penerapan mekanisme **Database Transaction ACID (`BeginTransactionAsync`)** terbukti sukses menjaga konsistensi data secara mutlak saat melakukan 3 operasi berurutan (pencatatan header transaksi, penyimpanan detail item, dan pemotongan stok gudang), di mana kegagalan pada satu titik akan langsung memicu *Rollback* otomatis.
4. **Isolasi Keamanan & Manajemen Multi-Role yang Kokoh**: Aplikasi berhasil mengintegrasikan enkripsi *cryptographic hashing* **SHA-256** untuk pengamanan password pengguna, serta menerapkan kontrol hak akses berbasis peran (*RBAC*) yang secara efektif membedakan hak akses **Admin** (akses penuh ke manajemen user dan inventaris) dan **Kasir** (akses terbatas pada pencatatan transaksi dan pembatasan riwayat penjualan pribadi).
5. **Portabilitas Infrastruktur dengan Kontainerisasi & Estetika Neobrutalism**: Penggunaan **Docker Compose** (`postgres:16-alpine` dan `init.sql`) menjamin proses instalasi dan konfigurasi database berjalan konsisten tanpa kendala *environment discrepancy*. Di sisi presentasi visual, penerapan bahasa desain **Neobrutalism** menghasilkan antarmuka aplikasi yang unik, berkarakter tegas, dengan kontras tinggi dan interaktivitas taktil yang memudahkan navigasi operasional pengguna sehari-hari.

---

## 5.2 Saran

Meskipun aplikasi Baji Admin Sneaker telah berfungsi dengan baik dan memenuhi seluruh persyaratan Tugas Besar, masih terdapat berbagai ruang pengembangan yang dapat dieksplorasi untuk menyempurnakan aplikasi ini menjadi sistem berstandar industri (*enterprise-ready*). Berikut adalah 5 saran pengembangan di masa mendatang:

1. **Integrasi Ekspor Laporan dan Cetak Struk (PDF / Excel)**:
   Disarankan untuk menambahkan fitur pencetakan struk bukti transaksi untuk pelanggan, serta fitur ekspor laporan penjualan mingguan/bulanan dalam format PDF atau Excel. Hal ini dapat direalisasikan dengan mengintegrasikan library pembuatan dokumen modern di ekosistem .NET seperti **QuestPDF** (untuk desain PDF deklaratif berkinerja tinggi) atau **ClosedXML** (untuk ekspor spreadsheet Excel berformat rapi).
2. **Dukungan Perangkat Keras POS (Barcode Scanner & Thermal Printer)**:
   Untuk mempercepat proses pencatatan barang di meja kasir (*Point of Sale*), aplikasi dapat dikembangkan agar mendukung pembacaan kode sepatu (`KodeSneaker`) langsung melalui **Barcode / QR Code Scanner** USB/Bluetooth. Selain itu, integrasi dengan printer termal (*Thermal Receipt Printer*) via perintah *ESC/POS command* akan membuat transaksi di kasir menjadi jauh lebih praktis dan otomatis.
3. **Dashboard Analitik Visual dan Grafik Penjualan**:
   Halaman utama (*MainWindow*) saat ini berfokus pada CRUD inventaris. Ke depannya, dapat ditambahkan satu tab baru khusus berupa **Dashboard Analitik Eksekutif** yang menampilkan visualisasi data statistik, seperti grafik garis tren pendapatan harian, diagram batang sepatu terlaris (*Top Selling Sneakers*), dan diagram lingkaran proporsi penjualan per merek. Fitur ini dapat dibangun dengan memanfaatkan library grafik interaktif untuk Avalonia UI seperti **LiveCharts2**.
4. **Optimasi Performa dengan Pagination dan Virtualisasi DataGrid**:
   Saat ini, metode pemuatan data (`GetAllSneakerAsync` dan `GetAllTransaksiAsync`) mengambil seluruh baris data dari database secara sekaligus ke dalam memori aplikasi (`ObservableCollection`). Apabila di masa depan volume data berkembang hingga mencapai puluhan ribu atau ratusan ribu baris, pendekatan ini dapat membebani memori RAM dan memperlambat waktu muat UI. Disarankan untuk menerapkan mekanisme **Server-Side Pagination (LIMIT & OFFSET pada SQL)** atau teknik **Infinite Scrolling / Data Virtualization** pada `DataGrid` agar data dimuat secara bertahap sesuai porsi layar yang sedang dilihat pengguna.
5. **Implementasi Pengujian Otomatis (Unit Testing & Automated UI Testing)**:
   Untuk menjamin keandalan sistem dalam jangka panjang serta mempermudah proses *refactoring* kode tanpa khawatir merusak logika yang sudah ada (*regression error*), disarankan untuk membuat project terpisah khusus pengujian (*Test Project*). Pengujian dapat mencakup **Unit Testing** pada lapisan `ViewModel` dan kelas helper menggunakan framework seperti **xUnit** atau **NUnit** yang dikombinasikan dengan library *mocking* **Moq**, serta **Automated UI Testing** menggunakan framework **Headless Avalonia Testing** untuk menguji alur klik interaksi visual secara otomatis di pipeline *Continuous Integration (CI/CD)*.

---

\newpage

# DAFTAR PUSTAKA

AvaloniaUI. (2024). *Avalonia UI Documentation — The Cross-Platform .NET UI Framework*. Retrieved from https://docs.avaloniaui.net/

Docker Inc. (2024). *Docker Compose Overview & PostgreSQL Official Image Reference*. Retrieved from https://docs.docker.com/compose/

Dribbble. (2023). *Neobrutalism in UI Design: Bold, Raw, and Unapologetic Design Trend*. Retrieved from https://dribbble.com/resources/neobrutalism-ui-design

Microsoft. (2023). *Model-View-ViewModel (MVVM) Design Pattern Architecture for .NET Applications*. Microsoft Learn Documentation. Retrieved from https://learn.microsoft.com/en-us/dotnet/architecture/maui/mvvm

Microsoft. (2024). *CommunityToolkit.Mvvm (MVVM Toolkit) Official Documentation & Source Generators Guide*. Microsoft Learn Documentation. Retrieved from https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/

Npgsql Development Team. (2024). *Npgsql — .NET Access to PostgreSQL Official Documentation (v10.x)*. Retrieved from https://www.npgsql.org/doc/

Stack Overflow. (2024). *Dapper — A Simple Object Mapper for .NET (v2.x Reference)*. Retrieved from https://github.com/DapperLib/Dapper

The PostgreSQL Global Development Group. (2024). *PostgreSQL 16 Official Manual — Database Transaction & Check Constraints*. Retrieved from https://www.postgresql.org/docs/16/index.html
