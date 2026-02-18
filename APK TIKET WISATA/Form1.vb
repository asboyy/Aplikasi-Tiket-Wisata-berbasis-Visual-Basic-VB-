Imports System.Drawing.Printing

Public Class Form1

    Dim harga As Integer
    Dim jumlah As Integer
    Dim total As Integer
    Dim diskon As Integer
    Dim totalBayar As Integer

    Private Sub Form1_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        cmbTiket.Items.Add("Dewasa")
        cmbTiket.Items.Add("Anak-anak")
    End Sub

    Private Sub btnHitung_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnHitung.Click
        ' Validasi input
        If txtNama.Text = "" Then
            MessageBox.Show("Nama pengunjung harus diisi!")
            Exit Sub
        End If

        If cmbTiket.Text = "" Then
            MessageBox.Show("Pilih jenis tiket!")
            Exit Sub
        End If

        If txtJumlah.Text = "" Or Not IsNumeric(txtJumlah.Text) Then
            MessageBox.Show("Jumlah tiket tidak valid!")
            Exit Sub
        End If

        jumlah = Integer.Parse(txtJumlah.Text)

        ' Harga tiket
        If cmbTiket.Text = "Dewasa" Then
            harga = 20000
        Else
            harga = 10000
        End If

        total = harga * jumlah

        ' Diskon
        If jumlah >= 10 Then
            diskon = total * 20 / 100
        ElseIf jumlah >= 5 Then
            diskon = total * 10 / 100
        Else
            diskon = 0
        End If

        totalBayar = total - diskon

        txtTotal.Text = totalBayar.ToString()
    End Sub

    ' Cetak Struk
    Private Sub btnCetak_Click(sender As Object, e As EventArgs) Handles btnCetak.Click
        Dim dlg As New PrintDialog
        dlg.Document = PrintDocument1

        If dlg.ShowDialog() = DialogResult.OK Then
            PrintDocument1.Print()
        End If
    End Sub

    ' Desain isi struk
    Private Sub PrintDocument1_PrintPage(ByVal sender As Object, ByVal e As Printing.PrintPageEventArgs) _
        Handles PrintDocument1.PrintPage

        Dim fontJudul As New Font("Arial", 14, FontStyle.Bold)
        Dim fontIsi As New Font("Arial", 10)
        Dim y As Integer = 20

        e.Graphics.DrawString("STRUK TIKET WISATA", fontJudul, Brushes.Black, 60, y)
        y += 40

        e.Graphics.DrawString("Nama        : " & txtNama.Text, fontIsi, Brushes.Black, 20, y)
        y += 20
        e.Graphics.DrawString("Jenis Tiket : " & cmbTiket.Text, fontIsi, Brushes.Black, 20, y)
        y += 20
        e.Graphics.DrawString("Jumlah      : " & jumlah, fontIsi, Brushes.Black, 20, y)
        y += 20
        e.Graphics.DrawString("Harga       : Rp " & harga, fontIsi, Brushes.Black, 20, y)
        y += 20
        e.Graphics.DrawString("Diskon      : Rp " & diskon, fontIsi, Brushes.Black, 20, y)
        y += 20

        e.Graphics.DrawString("TOTAL BAYAR : Rp " & totalBayar, fontJudul, Brushes.Black, 20, y)
        y += 30

        e.Graphics.DrawString("Tanggal : " & DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"), fontIsi, Brushes.Black, 20, y)

        e.HasMorePages = False
    End Sub


    Private Sub btnReset_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnReset.Click
        txtNama.Clear()
        cmbTiket.SelectedIndex = -1
        txtJumlah.Clear()
        txtTotal.Clear()
        txtNama.Focus()
    End Sub

    Private Sub btnKeluar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnKeluar.Click
        Me.Close()
    End Sub

End Class
