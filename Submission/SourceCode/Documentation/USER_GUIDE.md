# Panduan Pengguna Mcash

## Menjalankan aplikasi

Pastikan LocalDB aktif dan `McashDB` sudah disiapkan dengan `Database/McashDB.sql`, lalu jalankan aplikasi dari Visual Studio atau `dotnet run --project Mcash.vbproj`. Header menampilkan judul halaman, deskripsi, tanggal, dan profil lokal. Gunakan sidebar untuk berpindah enam modul.

## Kategori

1. Buka **Kategori**.
2. Gunakan kolom pencarian atau filter **Semua jenis / Pemasukan / Pengeluaran**.
3. Tekan **Tambah Kategori**, masukkan nama dan jenis, lalu tekan **Simpan Kategori**.
4. Gunakan **Ubah** pada baris untuk memperbarui nama/jenis.
5. Gunakan **Hapus** dan konfirmasi. Kategori yang masih dipakai transaksi atau anggaran tidak dapat dihapus.

Mengubah jenis kategori juga mengubah pengelompokan transaksi lama karena jenis transaksi diturunkan dari kategori yang dirujuk.

## Transaksi

1. Buka **Transaksi**, lalu tekan **Tambah Transaksi**.
2. Pilih jenis terlebih dahulu; daftar kategori menyesuaikan jenis tersebut.
3. Masukkan jumlah lebih besar dari nol, tanggal, dan deskripsi opsional. Nominal menerima angka seperti `150000`, `150000.01`, `150000,01`, atau `150.000,01`.
4. Tekan **Simpan**. Daftar dan total akan diperbarui.
5. Pakai pencarian, filter jenis/kategori, dan tanggal mulai/akhir. Beberapa filter dapat digunakan bersama. **Reset Filter** mengembalikan tampilan awal.
6. Pilih **Ubah** atau **Hapus** pada baris yang sesuai. Penghapusan meminta konfirmasi.

Tampilan mata uang menggunakan format Indonesia dua angka desimal, misalnya `Rp150.000,01`.

## Anggaran

1. Buka **Anggaran**, lalu tekan **Tambah Anggaran**.
2. Pilih kategori pengeluaran, bulan, tahun, dan batas lebih besar dari nol.
3. Hanya satu anggaran untuk pasangan kategori dan bulan/tahun yang sama yang diperbolehkan.
4. Tabel menunjukkan batas, realisasi aktual transaksi pada bulan tersebut, sisa, persentase penggunaan, dan status. Status **Aman** berarti di bawah 80%, **Mendekati batas** berarti 80–100%, dan **Terlampaui** berarti lebih dari 100%.
5. Filter bulan/tahun dapat dikombinasikan. **Ubah** mengedit batas/periode/kategori; **Hapus** meminta konfirmasi.

## Ringkasan

Ringkasan menampilkan pemasukan, pengeluaran dan selisih bulan berjalan, anggaran aktif/realisasi/persentase bulan berjalan, serta hingga sepuluh transaksi terbaru. Tanpa transaksi, nilai berawal nol dan tabel menampilkan empty state.

## Laporan dan CSV

Gunakan filter tanggal mulai/akhir, jenis, kategori dan deskripsi untuk menyaring transaksi. Tiga kartu ringkasan dihitung ulang berdasarkan data yang tampil. Tekan **Ekspor CSV**, pilih lokasi lewat dialog penyimpanan, dan konfirmasi nama file. CSV memakai UTF-8, tanggal `yyyy-MM-dd`, serta jumlah dalam angka invariant dengan dua desimal supaya mudah dibaca aplikasi spreadsheet.

## Pengaturan

Halaman ini menampilkan versi aplikasi dan format Rupiah. Tekan **Uji Koneksi** untuk membuka koneksi ke McashDB dan membaca nama database. Bila gagal, pastikan LocalDB tersedia dan skrip database sudah dijalankan.
