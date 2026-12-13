# Mcash — Keuangan Pribadi

Aplikasi desktop Windows Forms untuk mencatat kategori, pemasukan, pengeluaran, dan anggaran pribadi serta meninjau ringkasan dan laporan.

## Teknologi

- VB.NET dan Windows Forms
- .NET 10 (`net10.0-windows`)
- SQL Server LocalDB (`(LocalDB)\MSSQLLocalDB`)
- ADO.NET melalui `Microsoft.Data.SqlClient` 6.1.3

## Fitur

- CRUD kategori dengan pencarian, filter jenis, dan perlindungan foreign key.
- CRUD transaksi dengan filter deskripsi, jenis, kategori, dan rentang tanggal; ringkasan nominal diperbarui sesuai filter.
- CRUD anggaran per kategori pengeluaran dan periode, dengan realisasi transaksi, sisa, persentase, dan status.
- Ringkasan data bulan berjalan dan transaksi terbaru.
- Laporan berfilter dan ekspor CSV UTF-8.
- Pengaturan informasi aplikasi dan uji koneksi McashDB.

## Prasyarat

- Windows yang mendukung .NET 10 Windows Desktop Runtime/SDK.
- Visual Studio 2026 dengan workload .NET desktop development, atau .NET 10 SDK.
- SQL Server LocalDB.

## Menyiapkan database

1. Buka `Database/McashDB.sql` di SQL Server Management Studio atau jalankan memakai `sqlcmd`.
2. Pastikan target koneksi `(LocalDB)\MSSQLLocalDB` dan Windows Integrated Security digunakan.
3. Jalankan skrip. Skrip membuat database/tabel yang belum ada, memasang indeks dan trigger, serta mengisi kategori awal tanpa menghapus database atau data yang ada.

Contoh:

```powershell
sqlcmd -S '(LocalDB)\MSSQLLocalDB' -E -i '.\Database\McashDB.sql'
```

Skrip setup tidak memigrasikan tabel yang sudah ada ke struktur berbeda. Periksa `Documentation/DATABASE.md` sebelum menjalankan pada database yang skemanya pernah dimodifikasi.

## Menjalankan aplikasi

1. Buka `Mcash.slnx` dengan Visual Studio 2026.
2. Pilih konfigurasi Debug atau Release dan pastikan `Mcash` menjadi startup project.
3. Tekan **F5**. Database harus sudah dapat dijangkau.

Command line dari folder project:

```powershell
dotnet build Mcash.slnx -c Release
dotnet run --project Mcash.vbproj
```

## Dokumentasi

- `Documentation/ARCHITECTURE.md` — struktur dan alur modul.
- `Documentation/DATABASE.md` — skema dan cara setup.
- `Documentation/USER_GUIDE.md` — alur penggunaan antarmuka.
- `Documentation/TESTING.md` — hasil pemeriksaan aktual dan batas verifikasi.
