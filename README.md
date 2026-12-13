# Mcash — Keuangan Pribadi

Mcash adalah aplikasi desktop Windows Forms untuk mencatat dan meninjau keuangan pribadi. Aplikasi mengelola kategori, transaksi pemasukan/pengeluaran, anggaran, ringkasan, dan laporan yang tersimpan di SQL Server LocalDB.

## Fitur

- Kelola kategori pemasukan dan pengeluaran, termasuk pencarian dan filter jenis.
- Catat, ubah, cari, dan hapus transaksi dengan filter jenis, kategori, dan rentang tanggal.
- Buat anggaran per kategori pengeluaran dan periode, lalu tinjau realisasi, sisa, persentase, dan statusnya.
- Lihat ringkasan bulanan dan transaksi terbaru.
- Tinjau laporan berfilter dan ekspor laporan sebagai CSV UTF-8.
- Periksa koneksi database melalui halaman Pengaturan.

## Teknologi

- Visual Basic .NET (VB.NET)
- .NET 10 untuk Windows (`net10.0-windows`)
- Windows Forms
- SQL Server LocalDB, instance `(LocalDB)\MSSQLLocalDB`
- ADO.NET melalui paket `Microsoft.Data.SqlClient` 6.1.3

## Persyaratan

- Windows yang mendukung .NET 10 Windows Desktop Runtime. Untuk membangun dari source, pasang .NET 10 SDK.
- Visual Studio 2026 dengan workload **.NET desktop development**, atau .NET 10 SDK untuk menggunakan CLI.
- SQL Server LocalDB dengan instance `(LocalDB)\MSSQLLocalDB`.

## Menyiapkan database

Dari folder `Submission`, jalankan `Database/McashDB.sql` melalui SQL Server Management Studio, atau gunakan:

```powershell
sqlcmd -S '(LocalDB)\MSSQLLocalDB' -E -i '.\Database\McashDB.sql'
```

Skrip menggunakan Windows Integrated Security. Skrip membuat database dan objek yang belum ada serta menambahkan kategori awal yang belum tercatat; skrip tidak menghapus database, tabel, atau data yang sudah ada. Skrip bukan migrasi untuk skema lama yang berbeda.

## Menjalankan aplikasi

1. Buka `SourceCode/Mcash.slnx` di Visual Studio 2026.
2. Pastikan project `Mcash` dipilih sebagai startup project.
3. Pilih konfigurasi Debug atau Release, lalu tekan **F5**.

Untuk CLI, jalankan perintah berikut dari folder `Submission/SourceCode`:

```powershell
dotnet restore Mcash.slnx
dotnet build Mcash.slnx -c Release
dotnet run --project Mcash.vbproj
```

Jika koneksi gagal, pastikan LocalDB aktif dan skrip database telah dijalankan pada instance yang sama.

## Struktur paket

```text
Submission/
├── Database/                 Skrip setup database
├── Documentation/            Panduan, arsitektur, hasil uji, dan laporan PDF
├── Screenshots/              Screenshot enam halaman aplikasi
└── SourceCode/
    ├── Data/                 Koneksi dan repository ADO.NET
    ├── Database/             Salinan skrip database untuk source project
    ├── Forms/                 Form utama, dialog, dan halaman aplikasi
    ├── Helpers/              Utilitas bersama
    ├── Models/               Model kategori, transaksi, dan anggaran
    ├── Services/              Validasi dan aturan bisnis
    ├── My Project/            Konfigurasi aplikasi VB.NET
    ├── Mcash.slnx             Solution Visual Studio
    └── Mcash.vbproj           Konfigurasi project Windows Forms
```

Panduan pengguna dan skema database lebih rinci tersedia di `Documentation/USER_GUIDE.md` dan `Documentation/DATABASE.md`. Hasil pemeriksaan aktual tersedia di `Documentation/TESTING.md`.
