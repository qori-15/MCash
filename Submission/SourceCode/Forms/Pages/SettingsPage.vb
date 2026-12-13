Namespace Forms.Pages
    Public NotInheritable Class SettingsPage
        Inherits UserControl
        Implements IWorkspacePage, IRefreshablePage

        Private Shared ReadOnly CanvasColor As Color = Color.FromArgb(248, 250, 252)
        Private Shared ReadOnly TextColor As Color = Color.FromArgb(30, 41, 59)
        Private Shared ReadOnly MutedColor As Color = Color.FromArgb(100, 116, 139)
        Private ReadOnly _databaseStatus As Label
        Private ReadOnly _databaseName As Label
        Private ReadOnly _service As New DatabaseStatusService()
        Private _lastChecked As Boolean?

        Public Sub New()
            AutoScaleMode = AutoScaleMode.Dpi
            BackColor = CanvasColor
            Dim layout As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 2, .Padding = New Padding(0, 0, 0, 2), .BackColor = CanvasColor, .Margin = Padding.Empty}
            layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 178))
            layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

            Dim cards As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 1, .BackColor = CanvasColor, .Margin = New Padding(0, 0, 0, 12)}
            cards.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
            cards.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
            Dim databaseCard As New PlaceholderCard With {.Dock = DockStyle.Fill, .Padding = New Padding(18), .BackColor = Color.White, .Margin = New Padding(0, 0, 12, 0)}
            _databaseName = New Label With {.Text = "(belum diperiksa)", .Dock = DockStyle.Top, .Height = 30, .Font = New Font("Segoe UI", 13.0F, FontStyle.Bold), .ForeColor = TextColor, .TextAlign = ContentAlignment.MiddleLeft}
            _databaseStatus = New Label With {.Text = "Belum diuji", .Dock = DockStyle.Top, .Height = 27, .Font = New Font("Segoe UI", 9.0F), .ForeColor = MutedColor, .TextAlign = ContentAlignment.MiddleLeft}
            Dim testButton As New Button With {.Text = "Uji Koneksi", .Dock = DockStyle.Bottom, .Height = 34, .FlatStyle = FlatStyle.Flat, .BackColor = Color.FromArgb(16, 185, 129), .ForeColor = Color.White, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Cursor = Cursors.Hand, .AccessibleName = "Uji koneksi database"}
            testButton.FlatAppearance.BorderSize = 0
            databaseCard.Controls.Add(testButton)
            databaseCard.Controls.Add(_databaseStatus)
            databaseCard.Controls.Add(_databaseName)
            databaseCard.Controls.Add(New Label With {.Text = "DATABASE", .Dock = DockStyle.Top, .Height = 24, .Font = New Font("Segoe UI", 8.0F, FontStyle.Bold), .ForeColor = Color.FromArgb(5, 150, 105), .TextAlign = ContentAlignment.MiddleLeft})

            Dim localeCard As New PlaceholderCard With {.Dock = DockStyle.Fill, .Padding = New Padding(18), .BackColor = Color.White, .Margin = Padding.Empty}
            localeCard.Controls.Add(New Label With {.Text = "Nilai menggunakan Decimal dan tampilan dua angka desimal (contoh: Rp150.000,01).", .Dock = DockStyle.Top, .Height = 48, .Font = New Font("Segoe UI", 8.75F), .ForeColor = MutedColor, .TextAlign = ContentAlignment.TopLeft})
            localeCard.Controls.Add(New Label With {.Text = "Rupiah · Indonesia", .Dock = DockStyle.Top, .Height = 30, .Font = New Font("Segoe UI", 13.0F, FontStyle.Bold), .ForeColor = TextColor, .TextAlign = ContentAlignment.MiddleLeft})
            localeCard.Controls.Add(New Label With {.Text = "FORMAT NILAI", .Dock = DockStyle.Top, .Height = 24, .Font = New Font("Segoe UI", 8.0F, FontStyle.Bold), .ForeColor = Color.FromArgb(79, 70, 229), .TextAlign = ContentAlignment.MiddleLeft})
            cards.Controls.Add(databaseCard, 0, 0)
            cards.Controls.Add(localeCard, 1, 0)

            Dim detail As New PlaceholderCard With {.Dock = DockStyle.Fill, .Padding = New Padding(20), .BackColor = Color.White, .Margin = Padding.Empty}
            detail.Controls.Add(New Label With {.Text = "Mcash | Keuangan Pribadi" & Environment.NewLine & "Versi " & Application.ProductVersion & Environment.NewLine & "Konfigurasi database mengikuti DatabaseConnection aplikasi. Database/McashDB.sql dapat dijalankan ulang dengan aman karena tidak menghapus database atau tabel yang sudah ada.", .Dock = DockStyle.Top, .Height = 82, .Font = New Font("Segoe UI", 9.0F), .ForeColor = MutedColor, .TextAlign = ContentAlignment.TopLeft})
            detail.Controls.Add(New Label With {.Text = "Informasi Aplikasi", .Dock = DockStyle.Top, .Height = 34, .Font = New Font("Segoe UI", 11.0F, FontStyle.Bold), .ForeColor = TextColor, .TextAlign = ContentAlignment.MiddleLeft})
            layout.Controls.Add(cards, 0, 0)
            layout.Controls.Add(detail, 0, 1)
            Controls.Add(layout)
            AddHandler testButton.Click, AddressOf TestConnectionClicked
        End Sub

        Public ReadOnly Property PageTitle As String Implements IWorkspacePage.PageTitle
            Get
                Return "Pengaturan"
            End Get
        End Property
        Public ReadOnly Property PageDescription As String Implements IWorkspacePage.PageDescription
            Get
                Return "Periksa koneksi database dan informasi aplikasi."
            End Get
        End Property

        Public Sub RefreshData() Implements IRefreshablePage.RefreshData
            If Not _lastChecked.HasValue Then
                _databaseName.Text = "McashDB · LocalDB"
                _databaseStatus.Text = "Koneksi belum diuji."
                _databaseStatus.ForeColor = MutedColor
            End If
        End Sub

        Private Sub TestConnectionClicked(sender As Object, e As EventArgs)
            Dim name As String = Nothing
            Dim errorText As String = Nothing
            Dim connected = _service.CheckConnection(name, errorText)
            _lastChecked = connected
            If connected Then
                _databaseName.Text = name & " · LocalDB"
                _databaseStatus.Text = "Koneksi berhasil diperiksa."
                _databaseStatus.ForeColor = Color.FromArgb(5, 150, 105)
                MessageBox.Show(FindForm(), "Koneksi berhasil. Database aktif: " & name & ".", "Mcash - Uji Koneksi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                _databaseName.Text = "McashDB · LocalDB"
                _databaseStatus.Text = "Koneksi gagal. Periksa LocalDB dan skrip database."
                _databaseStatus.ForeColor = Color.FromArgb(185, 28, 28)
                MessageBox.Show(FindForm(), "Database tidak dapat dihubungi. Pastikan SQL Server LocalDB tersedia dan Database/McashDB.sql sudah dijalankan." & Environment.NewLine & errorText, "Mcash - Uji Koneksi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Sub
    End Class
End Namespace
