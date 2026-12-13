Imports System.Globalization
Imports Microsoft.Data.SqlClient
Imports Mcash.Models

Namespace Forms.Pages
    Public NotInheritable Class CategoriesPage
        Inherits UserControl
        Implements IWorkspacePage, IRefreshablePage

        Private Shared ReadOnly CanvasColor As Color = Color.FromArgb(248, 250, 252)
        Private Shared ReadOnly PrimaryColor As Color = Color.FromArgb(16, 185, 129)
        Private Shared ReadOnly MainTextColor As Color = Color.FromArgb(30, 41, 59)
        Private Shared ReadOnly MutedTextColor As Color = Color.FromArgb(100, 116, 139)

        Private ReadOnly _service As CategoryService
        Private ReadOnly _allCategories As New List(Of Category)()
        Private ReadOnly _grid As DataGridView
        Private ReadOnly _searchBox As TextBox
        Private ReadOnly _typeFilter As ComboBox
        Private ReadOnly _emptyState As Label
        Private ReadOnly _totalValue As Label
        Private ReadOnly _incomeValue As Label
        Private ReadOnly _expenseValue As Label

        Public Sub New()
            Me.New(New CategoryService())
        End Sub

        Public Sub New(service As CategoryService)
            If service Is Nothing Then Throw New ArgumentNullException(NameOf(service))
            _service = service
            AutoScaleMode = AutoScaleMode.Dpi
            BackColor = CanvasColor
            DoubleBuffered = True

            Dim layout As New TableLayoutPanel With {
                .Dock = DockStyle.Fill,
                .ColumnCount = 1,
                .RowCount = 3,
                .Padding = Padding.Empty,
                .Margin = Padding.Empty,
                .BackColor = CanvasColor
            }
            layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 94))
            layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 62))
            layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

            Dim summary As New TableLayoutPanel With {
                .Dock = DockStyle.Fill,
                .ColumnCount = 3,
                .RowCount = 1,
                .Padding = Padding.Empty,
                .Margin = New Padding(0, 0, 0, 10),
                .BackColor = CanvasColor
            }
            For column = 0 To 2
                summary.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.3333F))
            Next
            summary.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
            summary.Controls.Add(CreateSummaryCard("Total kategori", Color.FromArgb(99, 102, 241), _totalValue), 0, 0)
            summary.Controls.Add(CreateSummaryCard("Kategori pemasukan", Color.FromArgb(16, 185, 129), _incomeValue), 1, 0)
            summary.Controls.Add(CreateSummaryCard("Kategori pengeluaran", Color.FromArgb(245, 158, 11), _expenseValue), 2, 0)

            Dim toolbar As New TableLayoutPanel With {
                .Dock = DockStyle.Fill,
                .ColumnCount = 4,
                .RowCount = 1,
                .Padding = Padding.Empty,
                .Margin = New Padding(0, 0, 0, 8),
                .BackColor = CanvasColor
            }
            toolbar.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 42))
            toolbar.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 27))
            toolbar.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 3))
            toolbar.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 28))
            toolbar.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

            _searchBox = New TextBox With {
                .Dock = DockStyle.Fill,
                .PlaceholderText = "Cari nama kategori...",
                .Font = New Font("Segoe UI", 9.0F),
                .ForeColor = MainTextColor,
                .BackColor = Color.White,
                .BorderStyle = BorderStyle.FixedSingle,
                .Margin = New Padding(0, 4, 14, 4),
                .AccessibleName = "Cari nama kategori"
            }
            _typeFilter = New ComboBox With {
                .Dock = DockStyle.Fill,
                .DropDownStyle = ComboBoxStyle.DropDownList,
                .Font = New Font("Segoe UI", 9.0F),
                .ForeColor = MainTextColor,
                .BackColor = Color.White,
                .Margin = New Padding(0, 4, 12, 4),
                .AccessibleName = "Filter jenis kategori"
            }
            _typeFilter.Items.AddRange({"Semua jenis", "Pemasukan", "Pengeluaran"})
            _typeFilter.SelectedIndex = 0

            Dim addButton As New Button With {
                .Text = "Tambah Kategori",
                .Dock = DockStyle.Right,
                .Width = 158,
                .Height = 40,
                .Margin = New Padding(8, 2, 0, 2),
                .FlatStyle = FlatStyle.Flat,
                .BackColor = PrimaryColor,
                .ForeColor = Color.White,
                .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
                .Cursor = Cursors.Hand,
                .AccessibleName = "Tambah kategori"
            }
            addButton.FlatAppearance.BorderSize = 0
            addButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(5, 150, 105)

            toolbar.Controls.Add(_searchBox, 0, 0)
            toolbar.Controls.Add(_typeFilter, 1, 0)
            toolbar.Controls.Add(New Panel With {.Dock = DockStyle.Fill, .BackColor = CanvasColor}, 2, 0)
            toolbar.Controls.Add(addButton, 3, 0)

            Dim tableCard As New PlaceholderCard With {
                .Dock = DockStyle.Fill,
                .BackColor = Color.White,
                .Padding = New Padding(10),
                .Margin = Padding.Empty
            }
            _grid = BuildGrid()
            _emptyState = New Label With {
                .Dock = DockStyle.Fill,
                .Text = "Belum ada kategori untuk ditampilkan.",
                .Font = New Font("Segoe UI", 10.0F, FontStyle.Regular),
                .ForeColor = MutedTextColor,
                .TextAlign = ContentAlignment.MiddleCenter,
                .Visible = False
            }
            tableCard.Controls.Add(_grid)
            tableCard.Controls.Add(_emptyState)
            _emptyState.BringToFront()

            layout.Controls.Add(summary, 0, 0)
            layout.Controls.Add(toolbar, 0, 1)
            layout.Controls.Add(tableCard, 0, 2)
            Controls.Add(layout)

            AddHandler _searchBox.TextChanged, AddressOf SearchOrFilterChanged
            AddHandler _typeFilter.SelectedIndexChanged, AddressOf SearchOrFilterChanged
            AddHandler _grid.CellContentClick, AddressOf GridCellContentClick
            AddHandler _grid.CellFormatting, AddressOf GridCellFormatting
            AddHandler addButton.Click, AddressOf AddCategoryClicked

            ReloadCategories(showError:=True)
        End Sub

        Public ReadOnly Property PageTitle As String Implements IWorkspacePage.PageTitle
            Get
                Return "Manajemen Kategori"
            End Get
        End Property

        Public ReadOnly Property PageDescription As String Implements IWorkspacePage.PageDescription
            Get
                Return "Tambahkan, cari, dan kelompokkan kategori pemasukan serta pengeluaran."
            End Get
        End Property

        Public Sub RefreshData() Implements IRefreshablePage.RefreshData
            ReloadCategories(showError:=True)
        End Sub

        Private Shared Function CreateSummaryCard(title As String, accent As Color, ByRef valueLabel As Label) As Control
            Dim card As New PlaceholderCard With {
                .Dock = DockStyle.Fill,
                .BackColor = Color.White,
                .Padding = New Padding(15, 10, 12, 8),
                .Margin = New Padding(0, 0, 12, 0)
            }
            Dim accentBar As New Panel With {
                .Dock = DockStyle.Left,
                .Width = 3,
                .BackColor = accent,
                .Margin = New Padding(0, 4, 12, 4)
            }
            Dim titleLabel As New Label With {
                .Text = title,
                .Dock = DockStyle.Top,
                .Height = 25,
                .Font = New Font("Segoe UI", 8.25F, FontStyle.Regular),
                .ForeColor = MutedTextColor,
                .TextAlign = ContentAlignment.MiddleLeft
            }
            valueLabel = New Label With {
                .Text = "0",
                .Dock = DockStyle.Fill,
                .Font = New Font("Segoe UI", 19.0F, FontStyle.Bold),
                .ForeColor = MainTextColor,
                .TextAlign = ContentAlignment.MiddleLeft
            }
            card.Controls.Add(valueLabel)
            card.Controls.Add(titleLabel)
            card.Controls.Add(accentBar)
            Return card
        End Function

        Private Shared Function BuildGrid() As DataGridView
            Dim grid As New DataGridView With {
                .Dock = DockStyle.Fill,
                .AutoGenerateColumns = False,
                .AllowUserToAddRows = False,
                .AllowUserToDeleteRows = False,
                .AllowUserToResizeRows = False,
                .ReadOnly = True,
                .MultiSelect = False,
                .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                .RowHeadersVisible = False,
                .BorderStyle = BorderStyle.None,
                .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                .GridColor = Color.FromArgb(226, 232, 240),
                .BackgroundColor = Color.White,
                .EnableHeadersVisualStyles = False,
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                .ScrollBars = ScrollBars.Both,
                .RowTemplate = New DataGridViewRow With {.Height = 39},
                .Font = New Font("Segoe UI", 9.0F),
                .ColumnHeadersHeight = 42,
                .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                .AccessibleName = "Daftar kategori"
            }
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252)
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105)
            grid.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(248, 250, 252)
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(71, 85, 105)
            grid.DefaultCellStyle.BackColor = Color.White
            grid.DefaultCellStyle.ForeColor = MainTextColor
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 253, 245)
            grid.DefaultCellStyle.SelectionForeColor = MainTextColor
            grid.DefaultCellStyle.Padding = New Padding(6, 0, 6, 0)
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 253)

            grid.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "RowNumber", .HeaderText = "No.", .Width = 54,
                .AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                .SortMode = DataGridViewColumnSortMode.NotSortable
            })
            grid.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "CategoryName", .HeaderText = "Nama Kategori", .DataPropertyName = "CategoryName",
                .FillWeight = 135, .MinimumWidth = 130, .SortMode = DataGridViewColumnSortMode.NotSortable
            })
            grid.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "CategoryType", .HeaderText = "Jenis", .DataPropertyName = "TypeLabel",
                .FillWeight = 76, .MinimumWidth = 94, .SortMode = DataGridViewColumnSortMode.NotSortable
            })
            grid.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "CreatedAt", .HeaderText = "Tanggal Dibuat", .DataPropertyName = "CreatedAt",
                .FillWeight = 105, .MinimumWidth = 120, .SortMode = DataGridViewColumnSortMode.NotSortable
            })
            grid.Columns("CreatedAt").DefaultCellStyle.Format = "dd MMM yyyy"
            grid.Columns("CreatedAt").DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("id-ID")

            Dim editColumn As New DataGridViewButtonColumn With {
                .Name = "EditAction", .HeaderText = "Ubah", .Text = "Ubah", .UseColumnTextForButtonValue = True,
                .AutoSizeMode = DataGridViewAutoSizeColumnMode.None, .Width = 70, .MinimumWidth = 68,
                .FlatStyle = FlatStyle.Flat, .SortMode = DataGridViewColumnSortMode.NotSortable
            }
            editColumn.DefaultCellStyle.ForeColor = Color.FromArgb(79, 70, 229)
            Dim deleteColumn As New DataGridViewButtonColumn With {
                .Name = "DeleteAction", .HeaderText = "Hapus", .Text = "Hapus", .UseColumnTextForButtonValue = True,
                .AutoSizeMode = DataGridViewAutoSizeColumnMode.None, .Width = 75, .MinimumWidth = 72,
                .FlatStyle = FlatStyle.Flat, .SortMode = DataGridViewColumnSortMode.NotSortable
            }
            deleteColumn.DefaultCellStyle.ForeColor = Color.FromArgb(185, 28, 28)
            grid.Columns.Add(editColumn)
            grid.Columns.Add(deleteColumn)
            Return grid
        End Function

        Private Sub ReloadCategories(showError As Boolean)
            Try
                Dim results = _service.GetAll()
                _allCategories.Clear()
                _allCategories.AddRange(results)
            Catch ex As Exception
                _allCategories.Clear()
                If showError Then
                    MessageBox.Show(If(FindForm(), DirectCast(Me, IWin32Window)),
                                    "Data kategori tidak dapat dimuat." & Environment.NewLine & ex.Message,
                                    "Mcash - Kategori", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Try

            _totalValue.Text = _allCategories.Count.ToString(CultureInfo.InvariantCulture)
            _incomeValue.Text = _allCategories.Where(Function(category) String.Equals(category.CategoryType, "Income", StringComparison.OrdinalIgnoreCase)).Count().ToString(CultureInfo.InvariantCulture)
            _expenseValue.Text = _allCategories.Where(Function(category) String.Equals(category.CategoryType, "Expense", StringComparison.OrdinalIgnoreCase)).Count().ToString(CultureInfo.InvariantCulture)
            ApplyFilters()
        End Sub

        Private Sub ApplyFilters()
            Dim searchText = _searchBox.Text.Trim()
            Dim filterType As String = Nothing
            Select Case _typeFilter.SelectedIndex
                Case 1
                    filterType = "Income"
                Case 2
                    filterType = "Expense"
            End Select

            Dim filtered = _allCategories.Where(
                Function(category)
                    Dim matchesSearch = searchText.Length = 0 OrElse category.CategoryName.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0
                    Dim matchesType = filterType Is Nothing OrElse String.Equals(category.CategoryType, filterType, StringComparison.OrdinalIgnoreCase)
                    Return matchesSearch AndAlso matchesType
                End Function).ToList()

            _grid.DataSource = filtered.Select(Function(category) New CategoryGridItem(category)).ToList()
            _emptyState.Text = If(_allCategories.Count = 0,
                                  "Belum ada kategori. Tambahkan kategori pertama.",
                                  "Tidak ada kategori yang sesuai dengan pencarian atau filter.")
            _emptyState.Visible = filtered.Count = 0
            If _emptyState.Visible Then _emptyState.BringToFront()
        End Sub

        Private Sub SearchOrFilterChanged(sender As Object, e As EventArgs)
            ApplyFilters()
        End Sub

        Private Sub GridCellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
            If e.RowIndex >= 0 AndAlso _grid.Columns(e.ColumnIndex).Name = "RowNumber" Then
                e.Value = (e.RowIndex + 1).ToString(CultureInfo.InvariantCulture)
                e.FormattingApplied = True
            End If
        End Sub

        Private Sub GridCellContentClick(sender As Object, e As DataGridViewCellEventArgs)
            If e.RowIndex < 0 Then Return
            Dim item = TryCast(_grid.Rows(e.RowIndex).DataBoundItem, CategoryGridItem)
            If item Is Nothing Then Return

            Select Case _grid.Columns(e.ColumnIndex).Name
                Case "EditAction"
                    EditCategory(item.Category)
                Case "DeleteAction"
                    DeleteCategory(item.Category)
            End Select
        End Sub

        Private Sub AddCategoryClicked(sender As Object, e As EventArgs)
            Using dialog As New CategoryDialog()
                If dialog.ShowDialog(FindForm()) <> DialogResult.OK Then Return
                Try
                    _service.Insert(dialog.GetCategory())
                    ReloadCategories(showError:=False)
                    MessageBox.Show(If(FindForm(), DirectCast(Me, IWin32Window)), "Kategori berhasil ditambahkan.",
                                    "Mcash - Kategori", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch ex As ArgumentException
                    ShowError(ex.Message)
                Catch ex As SqlException When ex.Number = 2601 OrElse ex.Number = 2627
                    ShowError("Kategori dengan nama dan jenis tersebut sudah tersedia.")
                Catch ex As Exception
                    ShowError("Kategori tidak dapat disimpan." & Environment.NewLine & ex.Message)
                End Try
            End Using
        End Sub

        Private Sub EditCategory(category As Category)
            Using dialog As New CategoryDialog(category)
                If dialog.ShowDialog(FindForm()) <> DialogResult.OK Then Return
                Dim updated = dialog.GetCategory()
                Dim candidate As New Category With {
                    .CategoryID = category.CategoryID,
                    .CategoryName = updated.CategoryName,
                    .CategoryType = updated.CategoryType,
                    .CreatedAt = category.CreatedAt
                }
                Try
                    If Not _service.Update(candidate) Then
                        ShowError("Kategori sudah tidak tersedia. Muat ulang daftar, lalu coba lagi.")
                        Return
                    End If
                    ReloadCategories(showError:=False)
                    MessageBox.Show(If(FindForm(), DirectCast(Me, IWin32Window)), "Kategori berhasil diperbarui.",
                                    "Mcash - Kategori", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch ex As ArgumentException
                    ShowError(ex.Message)
                Catch ex As SqlException When ex.Number = 2601 OrElse ex.Number = 2627
                    ShowError("Kategori dengan nama dan jenis tersebut sudah tersedia.")
                Catch ex As Exception
                    ShowError("Perubahan kategori tidak dapat disimpan." & Environment.NewLine & ex.Message)
                End Try
            End Using
        End Sub

        Private Sub DeleteCategory(category As Category)
            Dim confirmation = MessageBox.Show(If(FindForm(), DirectCast(Me, IWin32Window)),
                                              "Hapus kategori '" & category.CategoryName & "'? Data transaksi dan anggaran terkait tidak akan dihapus.",
                                              "Konfirmasi Hapus Kategori", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
            If confirmation <> DialogResult.Yes Then Return

            Try
                If Not _service.Delete(category.CategoryID) Then
                    ShowError("Kategori sudah tidak tersedia. Muat ulang daftar, lalu coba lagi.")
                    Return
                End If
                ReloadCategories(showError:=False)
                MessageBox.Show(If(FindForm(), DirectCast(Me, IWin32Window)), "Kategori berhasil dihapus.",
                                "Mcash - Kategori", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As InvalidOperationException
                ShowError(ex.Message)
            Catch ex As Exception
                ShowError("Kategori tidak dapat dihapus." & Environment.NewLine & ex.Message)
            End Try
        End Sub

        Private Sub ShowError(message As String)
            MessageBox.Show(If(FindForm(), DirectCast(Me, IWin32Window)), message, "Mcash - Kategori", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Sub
    End Class

    Friend NotInheritable Class CategoryGridItem
        Public Sub New(category As Category)
            Me.Category = category
            CategoryName = category.CategoryName
            TypeLabel = If(String.Equals(category.CategoryType, "Income", StringComparison.OrdinalIgnoreCase), "Pemasukan", "Pengeluaran")
            CreatedAt = category.CreatedAt
        End Sub

        Public ReadOnly Property Category As Category
        Public ReadOnly Property CategoryName As String
        Public ReadOnly Property TypeLabel As String
        Public ReadOnly Property CreatedAt As DateTime
    End Class
End Namespace
