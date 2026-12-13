Imports System.Globalization
Imports Mcash.Models

Namespace Forms.Pages
    Public NotInheritable Class DashboardPage
        Inherits UserControl
        Implements IWorkspacePage, IRefreshablePage

        Private Shared ReadOnly CanvasColor As Color = Color.FromArgb(248, 250, 252)
        Private Shared ReadOnly TextColor As Color = Color.FromArgb(30, 41, 59)
        Private Shared ReadOnly MutedColor As Color = Color.FromArgb(100, 116, 139)
        Private ReadOnly _transactions As New TransactionService()
        Private ReadOnly _categories As New CategoryService()
        Private ReadOnly _budgets As New BudgetService()
        Private ReadOnly _income As Label
        Private ReadOnly _expense As Label
        Private ReadOnly _balance As Label
        Private ReadOnly _budgetSummary As Label
        Private ReadOnly _grid As DataGridView
        Private ReadOnly _emptyState As Label
        Private ReadOnly _status As Label

        Public Sub New()
            AutoScaleMode = AutoScaleMode.Dpi
            BackColor = CanvasColor
            DoubleBuffered = True
            Dim layout As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3, .Padding = New Padding(0, 0, 0, 2), .BackColor = CanvasColor, .Margin = Padding.Empty}
            layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 96))
            layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 100))
            layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

            Dim monthLabel As New Label With {.Text = Date.Today.ToString("MMMM yyyy", CultureInfo.GetCultureInfo("id-ID")), .Dock = DockStyle.Fill, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .ForeColor = MutedColor, .TextAlign = ContentAlignment.MiddleLeft, .Padding = New Padding(2, 0, 0, 6)}
            _status = New Label With {.Text = String.Empty, .Dock = DockStyle.Right, .Width = 340, .Font = New Font("Segoe UI", 8.5F), .ForeColor = MutedColor, .TextAlign = ContentAlignment.MiddleRight, .Padding = New Padding(0, 0, 6, 6)}
            Dim summaryHeader As New Panel With {.Dock = DockStyle.Fill, .BackColor = CanvasColor, .Margin = Padding.Empty}
            summaryHeader.Controls.Add(monthLabel)
            summaryHeader.Controls.Add(_status)

            Dim summary As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 3, .RowCount = 1, .BackColor = CanvasColor, .Margin = New Padding(0, 0, 0, 10)}
            For i = 0 To 2
                summary.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.3333F))
            Next
            summary.Controls.Add(CreateSummary("Pemasukan bulan ini", Color.FromArgb(16, 185, 129), _income), 0, 0)
            summary.Controls.Add(CreateSummary("Pengeluaran bulan ini", Color.FromArgb(245, 158, 11), _expense), 1, 0)
            summary.Controls.Add(CreateSummary("Selisih bulan ini", Color.FromArgb(99, 102, 241), _balance), 2, 0)

            Dim recentCard As New PlaceholderCard With {.Dock = DockStyle.Fill, .BackColor = Color.White, .Padding = New Padding(14), .Margin = Padding.Empty}
            Dim sectionTitle As New Label With {.Text = "Transaksi Terbaru", .Dock = DockStyle.Top, .Height = 34, .Font = New Font("Segoe UI", 11.0F, FontStyle.Bold), .ForeColor = TextColor, .TextAlign = ContentAlignment.MiddleLeft}
            _budgetSummary = New Label With {.Dock = DockStyle.Bottom, .Height = 48, .Font = New Font("Segoe UI", 9.0F), .ForeColor = MutedColor, .TextAlign = ContentAlignment.MiddleLeft, .Padding = New Padding(0, 4, 0, 0), .AutoEllipsis = True}
            _grid = BuildGrid()
            _emptyState = New Label With {.Dock = DockStyle.Fill, .Text = "Belum ada transaksi. Data akan muncul setelah transaksi dicatat.", .Font = New Font("Segoe UI", 9.5F), .ForeColor = MutedColor, .TextAlign = ContentAlignment.MiddleCenter, .Visible = False}
            recentCard.Controls.Add(_grid)
            recentCard.Controls.Add(_emptyState)
            recentCard.Controls.Add(_budgetSummary)
            recentCard.Controls.Add(sectionTitle)
            _emptyState.BringToFront()
            layout.Controls.Add(summaryHeader, 0, 0)
            layout.Controls.Add(summary, 0, 1)
            layout.Controls.Add(recentCard, 0, 2)
            Controls.Add(layout)
            RefreshData()
        End Sub

        Public ReadOnly Property PageTitle As String Implements IWorkspacePage.PageTitle
            Get
                Return "Ringkasan"
            End Get
        End Property
        Public ReadOnly Property PageDescription As String Implements IWorkspacePage.PageDescription
            Get
                Return "Tinjau gambaran keuangan pribadi Anda."
            End Get
        End Property

        Public Sub RefreshData() Implements IRefreshablePage.RefreshData
            Try
                Dim categories = _categories.GetAll()
                Dim categoryMap = categories.ToDictionary(Function(item) item.CategoryID)
                Dim transactions = _transactions.GetAll()
                Dim today = Date.Today
                Dim currentMonth = transactions.Where(Function(item) item.TransactionDate.Year = today.Year AndAlso item.TransactionDate.Month = today.Month).ToList()
                Dim incomeTotal = currentMonth.Where(Function(item) categoryMap.ContainsKey(item.CategoryID) AndAlso String.Equals(categoryMap(item.CategoryID).CategoryType, "Income", StringComparison.OrdinalIgnoreCase)).Sum(Function(item) item.Amount)
                Dim expenseTotal = currentMonth.Where(Function(item) categoryMap.ContainsKey(item.CategoryID) AndAlso String.Equals(categoryMap(item.CategoryID).CategoryType, "Expense", StringComparison.OrdinalIgnoreCase)).Sum(Function(item) item.Amount)
                _income.Text = FormatRupiah(incomeTotal)
                _expense.Text = FormatRupiah(expenseTotal)
                _balance.Text = FormatRupiah(incomeTotal - expenseTotal)
                _balance.ForeColor = If(incomeTotal < expenseTotal, Color.FromArgb(185, 28, 28), TextColor)
                Dim recent = transactions.OrderByDescending(Function(item) item.TransactionDate).ThenByDescending(Function(item) item.TransactionID).Take(10).Select(Function(item) New DashboardTransaction(item, If(categoryMap.ContainsKey(item.CategoryID), categoryMap(item.CategoryID), Nothing))).ToList()
                _grid.DataSource = recent
                _emptyState.Visible = recent.Count = 0
                If _emptyState.Visible Then _emptyState.BringToFront()
                Dim monthlyBudgets = _budgets.GetAll().Where(Function(item) item.Month = today.Month AndAlso item.Year = today.Year).ToList()
                Dim budgetLimit = monthlyBudgets.Sum(Function(item) item.LimitAmount)
                Dim budgetSpent = monthlyBudgets.Sum(Function(budget) currentMonth.Where(Function(item) item.CategoryID = budget.CategoryID AndAlso categoryMap.ContainsKey(item.CategoryID) AndAlso String.Equals(categoryMap(item.CategoryID).CategoryType, "Expense", StringComparison.OrdinalIgnoreCase)).Sum(Function(item) item.Amount))
                Dim budgetPercent = If(budgetLimit = 0D, 0D, budgetSpent / budgetLimit * 100D)
                _budgetSummary.Text = If(monthlyBudgets.Count = 0, "Belum ada anggaran untuk bulan ini.", "Anggaran aktif: " & FormatRupiah(budgetLimit) & " · Realisasi: " & FormatRupiah(budgetSpent) & " · Penggunaan: " & budgetPercent.ToString("0.0", CultureInfo.GetCultureInfo("id-ID")) & "%")
                _status.Text = If(transactions.Count = 0, "Belum ada data transaksi", transactions.Count.ToString(CultureInfo.InvariantCulture) & " transaksi tersimpan")
            Catch ex As Exception
                _status.Text = "Data tidak dapat dimuat. Periksa koneksi database."
                _emptyState.Text = "Ringkasan belum dapat dimuat. Pastikan database McashDB tersedia, lalu buka kembali menu ini."
                _emptyState.Visible = True
                _emptyState.BringToFront()
                MessageBox.Show(FindForm(), "Ringkasan tidak dapat dimuat. " & ex.Message, "Mcash - Ringkasan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Shared Function CreateSummary(title As String, accent As Color, ByRef value As Label) As Control
            Dim card As New PlaceholderCard With {.Dock = DockStyle.Fill, .BackColor = Color.White, .Padding = New Padding(15, 8, 10, 7), .Margin = New Padding(0, 0, 12, 0)}
            value = New Label With {.Text = "Rp0,00", .Dock = DockStyle.Fill, .Font = New Font("Segoe UI", 15.0F, FontStyle.Bold), .ForeColor = TextColor, .TextAlign = ContentAlignment.MiddleLeft, .AutoEllipsis = True}
            card.Controls.Add(value)
            card.Controls.Add(New Label With {.Text = title, .Dock = DockStyle.Top, .Height = 24, .Font = New Font("Segoe UI", 8.25F), .ForeColor = MutedColor, .TextAlign = ContentAlignment.MiddleLeft})
            card.Controls.Add(New Panel With {.Dock = DockStyle.Left, .Width = 3, .BackColor = accent})
            Return card
        End Function

        Private Shared Function BuildGrid() As DataGridView
            Dim grid As New DataGridView With {.Dock = DockStyle.Fill, .AutoGenerateColumns = False, .AllowUserToAddRows = False, .AllowUserToDeleteRows = False, .AllowUserToResizeRows = False, .ReadOnly = True, .MultiSelect = False, .RowHeadersVisible = False, .BorderStyle = BorderStyle.None, .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal, .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None, .GridColor = Color.FromArgb(226, 232, 240), .BackgroundColor = Color.White, .EnableHeadersVisualStyles = False, .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, .ScrollBars = ScrollBars.Both, .RowTemplate = New DataGridViewRow With {.Height = 36}, .Font = New Font("Segoe UI", 9.0F), .ColumnHeadersHeight = 38, .AccessibleName = "Transaksi terbaru"}
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252)
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105)
            grid.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
            grid.DefaultCellStyle.ForeColor = TextColor
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 253, 245)
            grid.DefaultCellStyle.SelectionForeColor = TextColor
            grid.DefaultCellStyle.Padding = New Padding(5, 0, 5, 0)
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 253)
            grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "TransactionDate", .HeaderText = "Tanggal", .DataPropertyName = "TransactionDate", .FillWeight = 70, .MinimumWidth = 92, .DefaultCellStyle = New DataGridViewCellStyle With {.Format = "dd MMM yyyy", .FormatProvider = CultureInfo.GetCultureInfo("id-ID")}})
            grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "Description", .HeaderText = "Deskripsi", .DataPropertyName = "Description", .FillWeight = 135, .MinimumWidth = 120})
            grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "CategoryName", .HeaderText = "Kategori", .DataPropertyName = "CategoryName", .FillWeight = 100, .MinimumWidth = 100})
            grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "Type", .HeaderText = "Jenis", .DataPropertyName = "Type", .FillWeight = 78, .MinimumWidth = 90})
            grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "Amount", .HeaderText = "Jumlah", .DataPropertyName = "Amount", .FillWeight = 100, .MinimumWidth = 120, .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleRight}})
            AddHandler grid.CellFormatting, Sub(sender, e)
                                                If e.RowIndex >= 0 AndAlso grid.Columns(e.ColumnIndex).Name = "Amount" AndAlso e.Value IsNot Nothing Then
                                                    e.Value = FormatRupiah(CDec(e.Value))
                                                    e.FormattingApplied = True
                                                End If
                                            End Sub
            Return grid
        End Function

        Private Shared Function FormatRupiah(value As Decimal) As String
            Return "Rp" & value.ToString("#,##0.00;(#,##0.00)", CultureInfo.GetCultureInfo("id-ID"))
        End Function

        Private NotInheritable Class DashboardTransaction
            Public Sub New(item As Mcash.Models.Transaction, category As Category)
                TransactionDate = item.TransactionDate
                Description = If(String.IsNullOrWhiteSpace(item.Description), "(Tanpa deskripsi)", item.Description)
                CategoryName = If(category Is Nothing, "(Kategori tidak tersedia)", category.CategoryName)
                Type = If(category Is Nothing, "-", If(String.Equals(category.CategoryType, "Income", StringComparison.OrdinalIgnoreCase), "Pemasukan", "Pengeluaran"))
                Amount = item.Amount
            End Sub
            Public ReadOnly Property TransactionDate As DateTime
            Public ReadOnly Property Description As String
            Public ReadOnly Property CategoryName As String
            Public ReadOnly Property Type As String
            Public ReadOnly Property Amount As Decimal
        End Class
    End Class
End Namespace
