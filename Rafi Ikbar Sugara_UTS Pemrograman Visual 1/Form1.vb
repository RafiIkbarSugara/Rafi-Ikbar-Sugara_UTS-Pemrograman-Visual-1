Public Class Form1


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbStatus.Items.Add("Dipinjam")
        cmbStatus.Items.Add("Dikembalikan")

        ' Buat kolom DataGridView
        DataGridView1.ColumnCount = 6
        DataGridView1.Columns(0).Name = "ID Transaksi"
        DataGridView1.Columns(1).Name = "Nama Peminjam"
        DataGridView1.Columns(2).Name = "Nama Barang"
        DataGridView1.Columns(3).Name = "Jumlah"
        DataGridView1.Columns(4).Name = "Tanggal Pinjam"
        DataGridView1.Columns(5).Name = "Status"
    End Sub

    ' Tombol Simpan
    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        DataGridView1.Rows.Add(
            idTxt.Text,
            namaTxt.Text,
            barangTxt.Text,
            jumlahNum.Value,
            tanggalDt.Value.ToShortDateString(),
            cmbStatus.Text
        )

        MessageBox.Show("Data berhasil ditambahkan!")
    End Sub

    ' Tombol Hapus
    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If DataGridView1.CurrentRow IsNot Nothing Then
            DataGridView1.Rows.Remove(DataGridView1.CurrentRow)
        End If
    End Sub

    ' Tombol Bersih
    Private Sub btnBersih_Click(sender As Object, e As EventArgs) Handles btnBersih.Click
        idTxt.Clear()
        namaTxt.Clear()
        barangTxt.Clear()
        jumlahNum.Value = 0
        cmbStatus.SelectedIndex = -1
        tanggalDt.Value = DateTime.Now
    End Sub

    Private Sub idTxt_TextChanged(sender As Object, e As EventArgs) Handles idTxt.TextChanged

    End Sub

    Private Sub namaTxt_TextChanged(sender As Object, e As EventArgs) Handles namaTxt.TextChanged

    End Sub
End Class