# Arsitektur Mcash

## Struktur proyek

```text
Mcash/
├── Assets/          # Aset statis
├── Data/            # Koneksi LocalDB dan repository ADO.NET
├── Database/        # Skrip skema serta kategori awal
├── Documentation/   # Dokumentasi proyek
├── Forms/           # Form startup dan dialog modal
│   └── Pages/       # UserControl navigasi
├── Helpers/         # Utilitas umum
├── Models/          # Category, Transaction, Budget
└── Services/        # Validasi dan operasi aplikasi
```

Project tetap menggunakan `Mcash.slnx`, `Mcash.vbproj`, VB.NET, Windows Forms, dan target `net10.0-windows`. File VB diikutkan oleh implicit compile SDK. Startup VB `Sub Main` dan `MyApplication` tetap menjalankan `Form1`; `Form1` menampung `Forms.MainForm` sebagai workspace.

## Alur aplikasi

```text
Form1 → MainForm/sidebar → halaman UserControl → Service → Repository → LocalDB
                                             ↘ Model ↗
```

`MainForm` menyediakan enam menu: Ringkasan, Transaksi, Kategori, Anggaran, Laporan, dan Pengaturan. Halaman dibuat saat dibuka pertama kali, disimpan selama aplikasi hidup, lalu memuat ulang data saat pengguna kembali ke halaman tersebut. Judul dan deskripsi halaman dikelola header; area konten hanya berisi kontrol modul.

- **Kategori**: tambah, baca, ubah, hapus, cari, filter jenis, dan pesan FK.
- **Transaksi**: tambah, baca, ubah, hapus, pencarian deskripsi, filter jenis/kategori/rentang tanggal, serta total pemasukan, pengeluaran dan selisih.
- **Anggaran**: CRUD batas pengeluaran per kategori dan bulan/tahun, filter periode, realisasi dari transaksi aktual, sisa, persentase, status, dan pencegahan duplikasi.
- **Ringkasan**: total bulan berjalan, batas/realisasi/persentase anggaran bulan berjalan dan sepuluh transaksi terbaru.
- **Laporan**: filter tanggal/jenis/kategori/deskripsi, total sesuai hasil filter, dan ekspor CSV UTF-8 dengan nilai numerik invariant.
- **Pengaturan**: informasi versi/format mata uang dan uji koneksi database.

## Model, service, dan repository

Model transaksi serta anggaran menyimpan nilai uang sebagai `Decimal`; SQL memakai `DECIMAL(18,2)`. Service memvalidasi nominal positif, skala maksimal dua desimal, kategori, jenis kategori dan periode. Repository menggunakan query berparameter dan `Using` untuk koneksi, command, serta reader.

`DatabaseStatusService` memeriksa koneksi melalui `DatabaseConnection`; halaman tidak membuka koneksi SQL sendiri. Error UI ditangani pada batas operasi dan diberi pesan berbahasa Indonesia. SQL Server tetap menjaga relasi, constraint unik, check, dan trigger sebagai perlindungan integritas.

## Dependensi

Satu dependensi aplikasi: `Microsoft.Data.SqlClient` 6.1.3 untuk koneksi SQL Server pada .NET modern. Tidak ada paket tambahan untuk UI atau ekspor CSV.
