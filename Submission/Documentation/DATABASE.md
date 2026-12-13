# Database McashDB

## Membuat database

Pastikan SQL Server LocalDB terpasang. Jalankan file `Database/McashDB.sql` menggunakan SQL Server Management Studio, Azure Data Studio dengan dukungan SQL Server, atau `sqlcmd` yang terhubung ke `(LocalDB)\MSSQLLocalDB`. Skrip membuat database bila belum ada, membuat tabel dan indeks bila belum ada, memasang trigger, lalu menambahkan kategori awal yang belum tercatat. Menjalankan skrip kembali tidak menduplikasi kategori awal.

Contoh PowerShell bila `sqlcmd` tersedia:

```powershell
sqlcmd -S '(LocalDB)\MSSQLLocalDB' -E -i '.\Database\McashDB.sql'
```

Aplikasi memakai koneksi Windows Integrated Security ke database `McashDB`; tidak ada username/password aplikasi.

## Tabel dan kolom

### `dbo.Categories`

| Kolom | Tipe | Aturan |
|---|---|---|
| `CategoryID` | `INT IDENTITY` | Primary key |
| `CategoryName` | `NVARCHAR(100)` | Wajib, tidak boleh kosong |
| `CategoryType` | `NVARCHAR(20)` | Wajib: `Income` atau `Expense` |
| `CreatedAt` | `DATETIME2` | Default `SYSDATETIME()` |

Pasangan nama dan tipe unik. Data awal berisi Gaji, Freelance, Bonus, Investasi, Pendapatan Lainnya, Makanan, Transportasi, Belanja, Pendidikan, Kesehatan, Hiburan, Tagihan, dan Kebutuhan Lainnya.

### `dbo.Transactions`

| Kolom | Tipe | Aturan |
|---|---|---|
| `TransactionID` | `INT IDENTITY` | Primary key |
| `CategoryID` | `INT` | FK ke `Categories.CategoryID` |
| `Amount` | `DECIMAL(18,2)` | Wajib, lebih besar dari nol |
| `Description` | `NVARCHAR(500)` | Opsional |
| `TransactionDate` | `DATE` | Wajib |
| `CreatedAt` | `DATETIME2` | Default `SYSDATETIME()` |

Jenis transaksi didapat dari kategori yang direferensikan; kolom jenis terpisah tidak dibuat.

### `dbo.Budgets`

| Kolom | Tipe | Aturan |
|---|---|---|
| `BudgetID` | `INT IDENTITY` | Primary key |
| `CategoryID` | `INT` | FK ke kategori Expense |
| `Month` | `INT` | 1 sampai 12 |
| `Year` | `INT` | 1 sampai 9999 |
| `LimitAmount` | `DECIMAL(18,2)` | Wajib, lebih besar dari nol |
| `CreatedAt` | `DATETIME2` | Default `SYSDATETIME()` |

## Relasi, constraint, dan indeks

- `Transactions.CategoryID` dan `Budgets.CategoryID` mereferensikan `Categories.CategoryID`; penghapusan kategori yang masih digunakan ditolak oleh FK.
- Check constraint menjaga nama dan tipe kategori, nominal transaksi, bulan/tahun dan nominal anggaran.
- Trigger `TR_Budgets_RequireExpenseCategory` menolak anggaran untuk kategori selain Expense.
- Trigger `TR_Categories_KeepBudgetCategoryExpense` menolak perubahan kategori Expense menjadi Income selama kategori itu masih memiliki anggaran.
- Service menolak kategori dan anggaran duplikat dengan pesan yang dapat dipahami. Unique constraint pada `(CategoryName, CategoryType)` dan `(CategoryID, Year, Month)` menjadi perlindungan integritas pada tingkat database.
- `IX_Transactions_Date_Category` mendukung laporan berdasarkan tanggal dan kategori serta menyertakan Amount.
- Unique constraint budget mendukung pencarian periode per kategori; `IX_Budgets_Year_Month` mendukung laporan semua anggaran per periode.

Skrip menggunakan `CREATE OR ALTER TRIGGER` dan fitur SQL Server yang tersedia pada LocalDB modern. Tabel yang sudah ada tidak dimigrasikan otomatis; bila skema lama telah dibuat berbeda, lakukan migrasi terencana sebelum menjalankan ulang skrip.
