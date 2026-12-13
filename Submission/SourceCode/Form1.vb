Public Class Form1
    Public Sub New()
        InitializeComponent()

        Text = "Mcash | Keuangan Pribadi"
        StartPosition = FormStartPosition.CenterScreen
        AutoScaleMode = AutoScaleMode.Dpi
        MinimumSize = New Size(1080, 700)
        Size = New Size(1440, 900)
        BackColor = Color.FromArgb(248, 250, 252)

        Dim mainWorkspace As New Forms.MainForm With {
            .Dock = DockStyle.Fill
        }
        Controls.Add(mainWorkspace)
    End Sub
End Class
