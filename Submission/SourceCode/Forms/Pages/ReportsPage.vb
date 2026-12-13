Imports System.Globalization
Imports System.IO
Imports System.Text
Imports Mcash.Models

Namespace Forms.Pages
    Public NotInheritable Class ReportsPage
        Inherits UserControl
        Implements IWorkspacePage, IRefreshablePage

        Private Shared ReadOnly CanvasColor As Color = Color.FromArgb(248, 250, 252)
        Private Shared ReadOnly TextColor As Color = Color.FromArgb(30, 41, 59)
        Private Shared ReadOnly MutedColor As Color = Color.FromArgb(100, 116, 139)
        Private ReadOnly _transactionService As New TransactionService()
        Private ReadOnly _categoryService As New CategoryService()
        Private ReadOnly _allTransactions As New List(Of Mcash.Models.Transaction)()
        Private ReadOnly _categories As New List(Of Category)()
        Private ReadOnly _start As DateTimePicker
        Private ReadOnly _end As DateTimePicker
        Private ReadOnly _type As ComboBox
        Private ReadOnly _category As ComboBox
        Private ReadOnly _search As TextBox
        Private ReadOnly _grid As DataGridView
        Private ReadOnly _empty As Label
        Private ReadOnly _income As Label
        Private ReadOnly _expense As Label
        Private ReadOnly _net As Label
        Private ReadOnly _exportButton As Button
        Private _filtered As List(Of Mcash.Models.Transaction) = New List(Of Mcash.Models.Transaction)()

        Public Sub New()
            AutoScaleMode = AutoScaleMode.Dpi
            BackColor = CanvasColor
            DoubleBuffered = True
            Dim layout As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 4, .Padding = New Padding(0, 0, 0, 2), .Margin = Padding.Empty, .BackColor = CanvasColor}
            layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 86))
            layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 50))
            layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 42))
            layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
            Dim summary As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 3, .RowCount = 1, .BackColor = CanvasColor, .Margin = New Padding(0, 0, 0, 8)}
            For i = 0 To 2
                summary.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.3333F))
            Next
            summary.Controls.Add(CreateSummaryCard("Total Pemasukan", Color.FromArgb(16, 185, 129), _income), 0, 0)
            summary.Controls.Add(CreateSummaryCard("Total Pengeluaran", Color.FromArgb(245, 158, 11), _expense), 1, 0)
            summary.Controls.Add(CreateSummaryCard("Selisih", Color.FromArgb(99, 102, 241), _net), 2, 0)

            Dim filters As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .WrapContents = True, .AutoScroll = False, .FlowDirection = FlowDirection.LeftToRight, .BackColor = CanvasColor, .Margin = Padding.Empty, .Padding = Padding.Empty}
            _search = New TextBox With {.Width = 180, .Height = 30, .PlaceholderText = "Cari deskripsi...", .Font = New Font("Segoe UI", 9.0F), .Margin = New Padding(0, 4, 7, 4), .AccessibleName = "Cari laporan"}
            _type = New ComboBox With {.Width = 132, .DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 9.0F), .Margin = New Padding(0, 4, 7, 4), .AccessibleName = "Filter jenis laporan"}
            _type.Items.AddRange({"Semua jenis", "Pemasukan", "Pengeluaran"})
            _type.SelectedIndex = 0
            _category = New ComboBox With {.Width = 150, .DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 9.0F), .Margin = New Padding(0, 4, 7, 4), .AccessibleName = "Filter kategori laporan"}
            _start = CreateDateFilter("Tanggal mulai")
            _end = CreateDateFilter("Tanggal akhir")
            Dim reset = CreateButton("Reset", Color.FromArgb(226, 232, 240), TextColor, 78)
            filters.Controls.AddRange({_search, _type, _category, _start, _end, reset})

            Dim actions As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.RightToLeft, .WrapContents = False, .BackColor = CanvasColor, .Margin = Padding.Empty, .Padding = Padding.Empty}
            _exportButton = CreateButton("Ekspor CSV", Color.FromArgb(16, 185, 129), Color.White, 125)
            actions.Controls.Add(_exportButton)

            Dim card As New PlaceholderCard With {.Dock = DockStyle.Fill, .BackColor = Color.White, .Padding = New Padding(10), .Margin = Padding.Empty}
            _grid = BuildGrid()
            _empty = New Label With {.Dock = DockStyle.Fill, .Text = "Belum ada transaksi pada kriteria laporan ini.", .ForeColor = MutedColor, .Font = New Font("Segoe UI", 9.5F), .TextAlign = ContentAlignment.MiddleCenter, .Visible = False}
            card.Controls.Add(_grid)
            card.Controls.Add(_empty)
            _empty.BringToFront()
            layout.Controls.Add(summary, 0, 0)
            layout.Controls.Add(filters, 0, 1)
            layout.Controls.Add(actions, 0, 2)
            layout.Controls.Add(card, 0, 3)
            Controls.Add(layout)

            Dim resizeFilterRow As Action = Sub()
                                                Dim targetWidth = Math.Max(1, layout.ClientSize.Width - layout.Padding.Horizontal)
                                                layout.RowStyles(1).Height = Math.Max(42, filters.GetPreferredSize(New Size(targetWidth, 0)).Height + 4)
                                            End Sub
            AddHandler layout.SizeChanged, Sub(sender, e) resizeFilterRow()
            resizeFilterRow()

            AddHandler _search.TextChanged, AddressOf FilterChanged
            AddHandler _type.SelectedIndexChanged, AddressOf TypeChanged
            AddHandler _category.SelectedIndexChanged, AddressOf FilterChanged
            AddHandler _start.ValueChanged, AddressOf FilterChanged
            AddHandler _end.ValueChanged, AddressOf FilterChanged
            AddHandler reset.Click, AddressOf ResetFilters
            AddHandler _exportButton.Click, AddressOf ExportClicked
            RefreshData()
        End Sub

        Public ReadOnly Property PageTitle As String Implements IWorkspacePage.PageTitle
            Get
                Return "Laporan"
            End Get
        End Property
        Public ReadOnly Property PageDescription As String Implements IWorkspacePage.PageDescription
            Get
                Return "Tinjau dan ekspor aktivitas keuangan sesuai periode."
            End Get
        End Property

        Public Sub RefreshData() Implements IRefreshablePage.RefreshData
            Try
                _categories.Clear()
                _categories.AddRange(_categoryService.GetAll())
                _allTransactions.Clear()
                _allTransactions.AddRange(_transactionService.GetAll())
                PopulateCategories()
                ApplyFilters()
            Catch ex As Exception
                _allTransactions.Clear()
                _filtered.Clear()
                _grid.DataSource = Nothing
                _income.Text = FormatRupiah(0D)
                _expense.Text = FormatRupiah(0D)
                _net.Text = FormatRupiah(0D)
                _exportButton.Enabled = False
                _empty.Text = "Laporan belum dapat dimuat. Pastikan database McashDB tersedia."
                _empty.Visible = True
                _empty.BringToFront()
                MessageBox.Show(FindForm(), "Data laporan tidak dapat dimuat. " & ex.Message, "Mcash - Laporan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub PopulateCategories()
            Dim selected = TryCast(_category.SelectedItem, CategoryFilterItem)
            RemoveHandler _category.SelectedIndexChanged, AddressOf FilterChanged
            _category.Items.Clear()
            _category.Items.Add("Semua kategori")
            Dim selectedType As String = Me.SelectedKind()
            For Each item In _categories.OrderBy(Function(value) value.CategoryName, StringComparer.CurrentCultureIgnoreCase)
                If selectedType Is Nothing OrElse String.Equals(item.CategoryType, selectedType, StringComparison.OrdinalIgnoreCase) Then _category.Items.Add(New CategoryFilterItem(item))
            Next
            _category.SelectedIndex = 0
            If selected IsNot Nothing Then
                For i = 1 To _category.Items.Count - 1
                    If DirectCast(_category.Items(i), CategoryFilterItem).Category.CategoryID = selected.Category.CategoryID Then _category.SelectedIndex = i
                Next
            End If
            AddHandler _category.SelectedIndexChanged, AddressOf FilterChanged
        End Sub

        Private Function SelectedKind() As String
            Select Case _type.SelectedIndex
                Case 1 : Return "Income"
                Case 2 : Return "Expense"
                Case Else : Return Nothing
            End Select
        End Function

        Private Sub TypeChanged(sender As Object, e As EventArgs)
            PopulateCategories()
            ApplyFilters()
        End Sub

        Private Sub FilterChanged(sender As Object, e As EventArgs)
            If _start.Checked AndAlso _end.Checked AndAlso _end.Value.Date < _start.Value.Date Then _start.Value = _end.Value.Date
            ApplyFilters()
        End Sub

        Private Sub ApplyFilters()
            If _type Is Nothing OrElse _category Is Nothing OrElse _start Is Nothing OrElse _end Is Nothing OrElse _search Is Nothing Then Return
            Dim startDate As Date? = If(_start.Checked, _start.Value.Date, CType(Nothing, Date?))
            Dim endDate As Date? = If(_end.Checked, _end.Value.Date, CType(Nothing, Date?))
            Dim kind = SelectedKind()
            Dim category = TryCast(_category.SelectedItem, CategoryFilterItem)
            Dim query = _search.Text.Trim()
            _filtered = _allTransactions.Where(Function(item)
                Dim matchedCategory = _categories.FirstOrDefault(Function(c) c.CategoryID = item.CategoryID)
                Return (Not startDate.HasValue OrElse item.TransactionDate.Date >= startDate.Value) AndAlso
                       (Not endDate.HasValue OrElse item.TransactionDate.Date <= endDate.Value) AndAlso
                       (kind Is Nothing OrElse (matchedCategory IsNot Nothing AndAlso String.Equals(matchedCategory.CategoryType, kind, StringComparison.OrdinalIgnoreCase))) AndAlso
                       (category Is Nothing OrElse category.Category.CategoryID = item.CategoryID) AndAlso
                       (query.Length = 0 OrElse If(item.Description, String.Empty).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
            End Function).OrderByDescending(Function(item) item.TransactionDate).ThenByDescending(Function(item) item.TransactionID).ToList()
            Dim categoryMap = _categories.ToDictionary(Function(item) item.CategoryID)
            Dim totalIncome = _filtered.Where(Function(item) categoryMap.ContainsKey(item.CategoryID) AndAlso String.Equals(categoryMap(item.CategoryID).CategoryType, "Income", StringComparison.OrdinalIgnoreCase)).Sum(Function(item) item.Amount)
            Dim totalExpense = _filtered.Where(Function(item) categoryMap.ContainsKey(item.CategoryID) AndAlso String.Equals(categoryMap(item.CategoryID).CategoryType, "Expense", StringComparison.OrdinalIgnoreCase)).Sum(Function(item) item.Amount)
            _income.Text = FormatRupiah(totalIncome)
            _expense.Text = FormatRupiah(totalExpense)
            _net.Text = FormatRupiah(totalIncome - totalExpense)
            _net.ForeColor = If(totalIncome < totalExpense, Color.FromArgb(185, 28, 28), TextColor)
            _grid.DataSource = _filtered.Select(Function(item) New ReportGridItem(item, If(categoryMap.ContainsKey(item.CategoryID), categoryMap(item.CategoryID), Nothing))).ToList()
            _exportButton.Enabled = _filtered.Count > 0
            _empty.Text = If(_allTransactions.Count = 0, "Belum ada transaksi untuk disusun menjadi laporan.", "Tidak ada transaksi yang sesuai dengan pencarian atau filter.")
            _empty.Visible = _filtered.Count = 0
            If _empty.Visible Then _empty.BringToFront()
        End Sub

        Private Sub ResetFilters(sender As Object, e As EventArgs)
            _search.Clear()
            _type.SelectedIndex = 0
            _start.Checked = False
            _end.Checked = False
            _category.SelectedIndex = 0
            ApplyFilters()
        End Sub

        Private Sub ExportClicked(sender As Object, e As EventArgs)
            If _filtered.Count = 0 Then
                MessageBox.Show(FindForm(), "Tidak ada data untuk diekspor.", "Mcash - Laporan", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Using dialog As New SaveFileDialog With {.Title = "Ekspor Laporan Mcash", .Filter = "CSV UTF-8 (*.csv)|*.csv", .DefaultExt = "csv", .AddExtension = True, .FileName = "Laporan-Mcash-" & Date.Today.ToString("yyyyMMdd", CultureInfo.InvariantCulture), .OverwritePrompt = True}
                If dialog.ShowDialog(FindForm()) <> DialogResult.OK Then Return
                Try
                    WriteCsv(dialog.FileName)
                    MessageBox.Show(FindForm(), "Laporan berhasil diekspor ke:" & Environment.NewLine & dialog.FileName, "Mcash - Laporan", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch ex As Exception
                    MessageBox.Show(FindForm(), "File laporan tidak dapat dibuat. " & ex.Message, "Mcash - Laporan", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Sub

        Private Sub WriteCsv(filePath As String)
            Using writer As New StreamWriter(filePath, False, New UTF8Encoding(True))
                writer.WriteLine("Tanggal,Deskripsi,Kategori,Jenis,Jumlah (IDR)")
                For Each transaction In _filtered
                    Dim category = _categories.FirstOrDefault(Function(item) item.CategoryID = transaction.CategoryID)
                    Dim typeLabel = If(category Is Nothing, "-", If(String.Equals(category.CategoryType, "Income", StringComparison.OrdinalIgnoreCase), "Pemasukan", "Pengeluaran"))
                    Dim name = If(category Is Nothing, "Kategori tidak tersedia", category.CategoryName)
                    writer.WriteLine(String.Join(",", {Csv(transaction.TransactionDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)), Csv(If(transaction.Description, String.Empty)), Csv(name), Csv(typeLabel), Csv(transaction.Amount.ToString("0.00", CultureInfo.InvariantCulture))}))
                Next
            End Using
        End Sub

        Private Shared Function Csv(value As String) As String
            Dim safeValue = If(value, String.Empty)
            Dim firstNonWhitespace = safeValue.FirstOrDefault(Function(character) Not Char.IsWhiteSpace(character))
            Dim formulaPrefix = firstNonWhitespace = "="c OrElse firstNonWhitespace = "+"c OrElse firstNonWhitespace = "-"c OrElse firstNonWhitespace = "@"c OrElse
                                firstNonWhitespace = ChrW(&HFF1D) OrElse firstNonWhitespace = ChrW(&HFF0B) OrElse firstNonWhitespace = ChrW(&HFF0D) OrElse firstNonWhitespace = ChrW(&HFF20)
            Dim startsWithControl = safeValue.Length > 0 AndAlso (safeValue(0) = ControlChars.Tab OrElse safeValue(0) = ControlChars.Cr OrElse safeValue(0) = ControlChars.Lf)

            If formulaPrefix OrElse startsWithControl Then safeValue = "'" & safeValue
            Return """" & safeValue.Replace("""", """""", StringComparison.Ordinal) & """"
        End Function

        Private Shared Function BuildGrid() As DataGridView
            Dim grid As New DataGridView With {.Dock = DockStyle.Fill, .AutoGenerateColumns = False, .AllowUserToAddRows = False, .AllowUserToDeleteRows = False, .AllowUserToResizeRows = False, .ReadOnly = True, .MultiSelect = False, .RowHeadersVisible = False, .BorderStyle = BorderStyle.None, .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal, .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None, .GridColor = Color.FromArgb(226, 232, 240), .BackgroundColor = Color.White, .EnableHeadersVisualStyles = False, .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, .ScrollBars = ScrollBars.Both, .RowTemplate = New DataGridViewRow With {.Height = 38}, .Font = New Font("Segoe UI", 9.0F), .ColumnHeadersHeight = 40, .AccessibleName = "Data laporan"}
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252)
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105)
            grid.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
            grid.DefaultCellStyle.ForeColor = TextColor
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 253, 245)
            grid.DefaultCellStyle.SelectionForeColor = TextColor
            grid.DefaultCellStyle.Padding = New Padding(5, 0, 5, 0)
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 253)
            grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "TransactionDate", .HeaderText = "Tanggal", .DataPropertyName = "TransactionDate", .FillWeight = 78, .MinimumWidth = 100, .DefaultCellStyle = New DataGridViewCellStyle With {.Format = "dd MMM yyyy", .FormatProvider = CultureInfo.GetCultureInfo("id-ID")}})
            grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "Description", .HeaderText = "Deskripsi", .DataPropertyName = "Description", .FillWeight = 145, .MinimumWidth = 120})
            grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "CategoryName", .HeaderText = "Kategori", .DataPropertyName = "CategoryName", .FillWeight = 100, .MinimumWidth = 105})
            grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "Type", .HeaderText = "Jenis", .DataPropertyName = "Type", .FillWeight = 82, .MinimumWidth = 90})
            grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "Amount", .HeaderText = "Jumlah", .DataPropertyName = "Amount", .FillWeight = 110, .MinimumWidth = 125, .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleRight}})
            AddHandler grid.CellFormatting, Sub(sender, e)
                                                If e.RowIndex >= 0 AndAlso grid.Columns(e.ColumnIndex).Name = "Amount" AndAlso e.Value IsNot Nothing Then
                                                    e.Value = FormatRupiah(CDec(e.Value))
                                                    e.FormattingApplied = True
                                                End If
                                            End Sub
            Return grid
        End Function

        Private Shared Function CreateDateFilter(name As String) As DateTimePicker
            Return New DateTimePicker With {.Width = 136, .Format = DateTimePickerFormat.Custom, .CustomFormat = "dd MMM yyyy", .ShowCheckBox = True, .Checked = False, .Font = New Font("Segoe UI", 9.0F), .Margin = New Padding(0, 4, 7, 4), .AccessibleName = name}
        End Function

        Private Shared Function CreateButton(caption As String, back As Color, fore As Color, width As Integer) As Button
            Dim button As New Button With {.Text = caption, .Width = width, .Height = 34, .Margin = New Padding(0, 4, 7, 4), .FlatStyle = FlatStyle.Flat, .BackColor = back, .ForeColor = fore, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Cursor = Cursors.Hand}
            button.FlatAppearance.BorderSize = 0
            Return button
        End Function

        Private Shared Function CreateSummaryCard(title As String, accent As Color, ByRef valueLabel As Label) As Control
            Dim card As New PlaceholderCard With {.Dock = DockStyle.Fill, .BackColor = Color.White, .Padding = New Padding(14, 8, 9, 6), .Margin = New Padding(0, 0, 12, 0)}
            valueLabel = New Label With {.Text = "Rp0,00", .Dock = DockStyle.Fill, .Font = New Font("Segoe UI", 14.0F, FontStyle.Bold), .ForeColor = TextColor, .AutoEllipsis = True, .TextAlign = ContentAlignment.MiddleLeft}
            card.Controls.Add(valueLabel)
            card.Controls.Add(New Label With {.Text = title, .Dock = DockStyle.Top, .Height = 22, .Font = New Font("Segoe UI", 8.25F), .ForeColor = MutedColor, .TextAlign = ContentAlignment.MiddleLeft})
            card.Controls.Add(New Panel With {.Dock = DockStyle.Left, .Width = 3, .BackColor = accent})
            Return card
        End Function

        Private Shared Function FormatRupiah(value As Decimal) As String
            Return "Rp" & value.ToString("#,##0.00;(#,##0.00)", CultureInfo.GetCultureInfo("id-ID"))
        End Function

        Private NotInheritable Class CategoryFilterItem
            Public Sub New(item As Category)
                Category = item
            End Sub
            Public ReadOnly Property Category As Category
            Public Overrides Function ToString() As String
                Return Category.CategoryName
            End Function
        End Class
    End Class

    Friend NotInheritable Class ReportGridItem
        Public Sub New(transaction As Mcash.Models.Transaction, category As Category)
            TransactionDate = transaction.TransactionDate
            Description = If(String.IsNullOrWhiteSpace(transaction.Description), "(Tanpa deskripsi)", transaction.Description)
            CategoryName = If(category Is Nothing, "Kategori tidak tersedia", category.CategoryName)
            Type = If(category Is Nothing, "-", If(String.Equals(category.CategoryType, "Income", StringComparison.OrdinalIgnoreCase), "Pemasukan", "Pengeluaran"))
            Amount = transaction.Amount
        End Sub
        Public ReadOnly Property TransactionDate As DateTime
        Public ReadOnly Property Description As String
        Public ReadOnly Property CategoryName As String
        Public ReadOnly Property Type As String
        Public ReadOnly Property Amount As Decimal
    End Class
End Namespace
