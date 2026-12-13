Imports Mcash.Models

Namespace Forms
    Friend NotInheritable Class CategoryDialog
        Inherits Form

        Private ReadOnly _nameBox As TextBox
        Private ReadOnly _typeBox As ComboBox
        Private ReadOnly _errorLabel As Label
        Private ReadOnly _original As Category
        Private ReadOnly _isEdit As Boolean

        Public Sub New(Optional category As Category = Nothing)
            _isEdit = category IsNot Nothing
            _original = category
            Text = If(_isEdit, "Ubah Kategori", "Tambah Kategori")
            StartPosition = FormStartPosition.CenterParent
            FormBorderStyle = FormBorderStyle.FixedDialog
            MaximizeBox = False
            MinimizeBox = False
            ShowInTaskbar = False
            ClientSize = New Size(430, 270)
            MinimumSize = New Size(430, 270)
            BackColor = Color.White
            Font = New Font("Segoe UI", 9.0F)

            Dim heading As New Label With {.Text = Text, .Location = New Point(24, 18), .Size = New Size(370, 30), .Font = New Font("Segoe UI", 15.0F, FontStyle.Bold), .ForeColor = Color.FromArgb(30, 41, 59)}
            Dim nameLabel As New Label With {.Text = "Nama kategori", .Location = New Point(24, 64), .Size = New Size(370, 22), .ForeColor = Color.FromArgb(71, 85, 105)}
            _nameBox = New TextBox With {.Location = New Point(24, 88), .Size = New Size(382, 30), .MaxLength = 100, .Font = New Font("Segoe UI", 10.0F), .PlaceholderText = "Contoh: Gaji atau Belanja Bulanan"}
            Dim typeLabel As New Label With {.Text = "Jenis kategori", .Location = New Point(24, 128), .Size = New Size(370, 22), .ForeColor = Color.FromArgb(71, 85, 105)}
            _typeBox = New ComboBox With {.Location = New Point(24, 152), .Size = New Size(382, 30), .DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 10.0F)}
            _typeBox.Items.AddRange({"Pemasukan", "Pengeluaran"})
            _errorLabel = New Label With {.Location = New Point(24, 188), .Size = New Size(382, 28), .ForeColor = Color.FromArgb(185, 28, 28), .Visible = False}

            Dim saveButton As New Button With {.Text = If(_isEdit, "Simpan Perubahan", "Simpan Kategori"), .Location = New Point(212, 224), .Size = New Size(135, 32), .DialogResult = DialogResult.None, .FlatStyle = FlatStyle.Flat, .BackColor = Color.FromArgb(16, 185, 129), .ForeColor = Color.White, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)}
            saveButton.FlatAppearance.BorderSize = 0
            Dim cancelButton As New Button With {.Text = "Batal", .Location = New Point(354, 224), .Size = New Size(52, 32), .DialogResult = DialogResult.Cancel, .FlatStyle = FlatStyle.Flat, .ForeColor = Color.FromArgb(71, 85, 105)}

            Controls.AddRange({heading, nameLabel, _nameBox, typeLabel, _typeBox, _errorLabel, saveButton, cancelButton})
            AcceptButton = saveButton
            CancelButton = cancelButton
            AddHandler saveButton.Click, AddressOf SaveClicked

            If _isEdit Then
                _nameBox.Text = category.CategoryName
                _typeBox.SelectedIndex = If(String.Equals(category.CategoryType, "Income", StringComparison.OrdinalIgnoreCase), 0, 1)
            Else
                _typeBox.SelectedIndex = 0
            End If
        End Sub

        Public Function GetCategory() As Category
            Dim result As New Category With {
                .CategoryName = _nameBox.Text.Trim(),
                .CategoryType = If(_typeBox.SelectedIndex = 0, "Income", "Expense")
            }
            If _isEdit Then
                result.CategoryID = _original.CategoryID
                result.CreatedAt = _original.CreatedAt
            End If
            Return result
        End Function

        Private Sub SaveClicked(sender As Object, e As EventArgs)
            If String.IsNullOrWhiteSpace(_nameBox.Text) Then
                ShowValidation("Nama kategori wajib diisi.")
                _nameBox.Focus()
                Return
            End If
            If _nameBox.Text.Trim().Length > 100 Then
                ShowValidation("Nama kategori maksimal 100 karakter.")
                _nameBox.Focus()
                Return
            End If
            If _typeBox.SelectedIndex < 0 Then
                ShowValidation("Pilih jenis kategori.")
                _typeBox.Focus()
                Return
            End If
            DialogResult = DialogResult.OK
            Close()
        End Sub

        Private Sub ShowValidation(message As String)
            _errorLabel.Text = message
            _errorLabel.Visible = True
        End Sub
    End Class
End Namespace
