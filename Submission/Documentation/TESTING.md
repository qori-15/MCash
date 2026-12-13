# Hasil Pengujian Mcash

**Tanggal verifikasi aktual:** 13 Desember 2026  
**Target:** .NET 10 Windows Forms  
**Database uji:** LocalDB (LocalDB)\MSSQLLocalDB, McashDB

Status di bawah hanya berdasarkan langkah yang benar-benar dijalankan. Dokumen rubrik/instruksi UAS dari dosen tidak ditemukan di workspace atau folder proyek; checklist UAS di bagian akhir hanya merujuk pada daftar kebutuhan yang diberikan pengguna.

## Gerbang verifikasi akhir

| Area | Status | Bukti dan batas verifikasi |
|---|---|---|
| Visual Studio dan F5 | PASS | Mcash.slnx terbuka di Visual Studio. Startup target pada toolbar adalah Mcash. F5 membuka aplikasi; jendela aplikasi ditutup melalui tombol tutup, lalu sesi debugger dihentikan. Tidak ada pesan error runtime. |
| Navigasi dan koneksi database UI | PASS | Keenam menu Ringkasan, Transaksi, Kategori, Anggaran, Laporan, dan Pengaturan dibuka. Tombol Uji Koneksi menampilkan “Koneksi berhasil. Database aktif: McashDB.” |
| CRUD kategori melalui UI | PASS | Kategori uji ID 22 ditambahkan, diubah, dicari, lalu dihapus melalui UI. MessageBox konfirmasi penghapusan tampil dan disetujui. UI menyatakan kategori berhasil dihapus; query akhir memastikan ID 22 tidak ada. |
| CRUD transaksi melalui UI | NOT VERIFIED | Dialog tambah transaksi terbuka, tetapi Computer Use tidak dapat memasukkan nilai ke kontrol modal; set_value tidak tersedia untuk elemen dialog dan klik/ketik tidak mengubah nilai. Tidak ada operasi simpan/edit/hapus transaksi yang diklaim sebagai uji UI. |
| CRUD anggaran melalui UI | NOT VERIFIED | Dialog tambah anggaran terbuka. Pengisian jumlah melalui Computer Use tidak mengubah field; dialog dibatalkan tanpa menyimpan. Edit dan hapus anggaran melalui UI belum diuji. |
| Ekspor CSV melalui UI setelah hardening | PASS | UI membuat Submission/Laporan-Mcash-20261213.csv dan menampilkan pesan sukses. Berkas dibaca langsung dan berisi header serta tiga baris laporan. Berkas uji dihapus setelah pemeriksaan. |
| Netralisasi formula CSV | PASS | Deskripsi uji berawalan tanda sama dengan diekspor sebagai "'=QA_UI_CSV_20261213_01" di field CSV ber-quote. Nilai file tidak diawali tanda sama dengan mentah. CSV tidak dibuka di Excel atau aplikasi spreadsheet, sehingga perilaku render di aplikasi tersebut belum diverifikasi. |
| Service/repository dan persistensi | PASS (verifikasi sebelumnya) | Harness sebelumnya meluluskan 48 assertion, termasuk pemasukan/pengeluaran, CRUD pada lapisan service/repository, nominal 150000.01, filter rentang tanggal dan kombinasi, total, serta baca ulang data setelah proses dimulai kembali. Pengujian ini bukan CRUD UI dan tidak diulang pada sprint akhir ini. |
| Build Release paket Submission | PASS | Perintah dotnet build Submission\SourceCode\Mcash.slnx -c Release berhasil dengan 0 error dan 2 warning NU1900. Peringatan hanya menyebut metadata audit kerentanan NuGet tidak dapat diakses dari nuget.org. MSBuild server tidak tersedia dan build melanjutkan proses in-process. |
| Paritas source paket | PASS | 37 file source/dokumentasi yang dibandingkan memiliki hash SHA-256 sama antara source utama dan Submission/SourceCode; tidak ditemukan file hilang, tambahan, atau berbeda pada cakupan perbandingan. |
| Isi paket pengumpulan | PASS | README, solution/project, SQL, dokumentasi, PDF laporan, dan enam screenshot tersedia. Folder bin dan obj hasil build dibersihkan dari Submission/SourceCode setelah build. |
| Pembersihan data uji | PASS | Kategori UI ID 22 dan transaksi CSV uji ID 27 tidak ada. Kondisi database kembali ke 14 kategori, 2 transaksi, 0 anggaran. |

## Rincian pengujian UI

### Kategori

Penanda kategori yang dibuat: __QA_UI_20261213_01_INCOME, kemudian diubah menjadi __QA_UI_20261213_01_INCOME_EDITED. ID yang diberikan database adalah 22.

UI berhasil menambah, mengedit, dan mencari kategori tersebut. Saat Hapus dipilih, aplikasi menampilkan konfirmasi yang menyebut nama kategori dan menjelaskan bahwa transaksi/anggaran terkait tidak ikut dihapus. Setelah konfirmasi, aplikasi menampilkan “Kategori berhasil dihapus.” Query akhir memastikan ID 22 telah hilang. Jumlah kategori kembali ke baseline 14 (5 pemasukan, 9 pengeluaran).

### Transaksi dan anggaran

Dialog Tambah Transaksi dan Tambah Anggaran dapat dibuka. Computer Use tidak berhasil menulis ke field dialog tersebut. Untuk anggaran, nilai uji tidak masuk ke field batas anggaran, lalu dialog dibatalkan; anggaran database tetap 0.

Karena input tidak dapat diberikan melalui dialog, operasi simpan, edit, dan hapus transaksi maupun anggaran tidak diberi status PASS UI. Hasil harness service/repository sebelumnya dicatat terpisah dan tidak menggantikan verifikasi UI.

### Ekspor CSV dan data formula

Untuk menyiapkan satu baris laporan formula secara terisolasi, baris transaksi uji dibuat melalui SQL, bukan melalui UI atau service/repository: ID 27, deskripsi =QA_UI_CSV_20261213_01, kategori 1, tanggal 13 Desember 2026, nominal 1.23. Halaman Laporan menampilkan baris tersebut dan total sementara pemasukan Rp1.500.001,23, pengeluaran Rp500.000,00, selisih Rp1.000.001,23.

Ekspor kemudian dijalankan melalui tombol UI. Isi berkas yang diperiksa:

    Tanggal,Deskripsi,Kategori,Jenis,Jumlah (IDR)
    "2026-12-13","'=QA_UI_CSV_20261213_01","Gaji","Pemasukan","1.23"

Apostrof berada sebelum karakter formula untuk menetralkan nilai spreadsheet. Transaksi uji ID 27 dibersihkan melalui SQL dengan guard ID, deskripsi unik, nominal, dan kategori; satu baris terhapus. Pemeriksaan akhir menunjukkan ID 27 dan ID kategori 22 tidak ada. Data kategori/transaksi lain tidak dihapus.

## Build dan paket

Source parity diperiksa secara terpisah. Build Release paket dijalankan dengan perintah berikut:

    dotnet build Submission\SourceCode\Mcash.slnx -c Release

Hasil aktual: build succeeded, 0 error, 2 warning NU1900. Warning berasal dari ketidakmampuan mengambil indeks nuget.org untuk metadata audit paket; tidak ada error kompilasi. Setelah build, folder output bin dan obj di Submission/SourceCode dihapus setelah path-nya dipastikan berada di dalam folder source paket.

File pengumpulan yang diperiksa:

- Submission/README.md
- Submission/Database/McashDB.sql
- Submission/Documentation/Laporan-Akhir-Mcash.pdf
- Submission/Documentation/TESTING.md
- Submission/Screenshots/01-Ringkasan.png
- Submission/Screenshots/02-Transaksi.png
- Submission/Screenshots/03-Kategori.png
- Submission/Screenshots/04-Anggaran.png
- Submission/Screenshots/05-Laporan.png
- Submission/Screenshots/06-Pengaturan.png
- Submission/SourceCode/Mcash.slnx
- Submission/SourceCode/Mcash.vbproj

## Checklist kebutuhan UAS dari daftar pengguna

| Persyaratan | Status | Catatan |
|---|---|---|
| Minimal tiga form yang saling terhubung | PASS* | Form utama dan dialog kategori/transaksi/anggaran ada. Penghitungan form sesuai rubrik dosen belum dapat dipastikan tanpa rubriknya. |
| Kontrol input Windows Forms | PASS | TextBox, ComboBox, DateTimePicker, tombol, dan kontrol tabel terdapat pada aplikasi. |
| CRUD lengkap | NOT VERIFIED | Kategori CRUD UI lulus. CRUD transaksi dan anggaran UI belum terverifikasi; service/repository diuji terpisah. |
| DataGridView mengambil data database | PASS | Halaman aplikasi memuat daftar melalui service/repository dan LocalDB. |
| Database relasional minimal dua tabel dan relasi | PASS | Skrip database mencakup kategori, transaksi, anggaran, dan relasi foreign key. |
| Validasi input | PASS (lapisan service) | Validasi domain diuji oleh harness sebelumnya; validasi seluruh jalur input UI belum terverifikasi. |
| Pencarian dan filter | PASS (verifikasi sebelumnya) | Pencarian/filter/reset UI dan kombinasi filter pada service/repository sebelumnya diuji. |
| Konfirmasi penghapusan dengan MessageBox | PASS sebagian | Konfirmasi dan penghapusan kategori uji diverifikasi melalui UI. Penghapusan transaksi/anggaran melalui UI belum terverifikasi. |
| Persistensi setelah aplikasi ditutup | PASS (service/repository) | Baca ulang setelah proses baru diuji sebelumnya. Persistensi perubahan CRUD transaksi/anggaran dari UI belum diverifikasi. |
| Source code lengkap dan SQL | PASS | Solution, project, source VB.NET, dan SQL tersedia pada Submission. |
| Dokumentasi PDF dan petunjuk menjalankan | PASS | PDF, README, dan panduan pengguna tersedia. |
| Screenshot aplikasi | PASS | Enam screenshot modul tersedia. |

\* Rubrik dosen tidak tersedia; status ini hanya menilai struktur yang tampak pada proyek.

## Hasil akhir sprint

| PASS | FAIL | NOT VERIFIED |
|---|---|---|
| F5 Visual Studio, navigasi keenam menu, uji koneksi UI, CRUD kategori UI, ekspor CSV UI dan netralisasi formula pada isi file, service/repository dan persistensi pada verifikasi sebelumnya, build Release paket (dengan warning NU1900), paritas source paket, kelengkapan artefak, serta pembersihan data uji. | Tidak ada kegagalan implementasi yang teramati pada langkah yang berhasil dijalankan. | CRUD transaksi UI, CRUD anggaran UI, membuka hasil CSV di aplikasi spreadsheet, dan pencocokan dengan rubrik dosen yang tidak tersedia. |


