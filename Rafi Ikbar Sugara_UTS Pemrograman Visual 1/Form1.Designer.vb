<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        idTxt = New TextBox()
        namaTxt = New TextBox()
        barangTxt = New TextBox()
        jumlahNum = New NumericUpDown()
        DataGridView1 = New DataGridView()
        tanggalDt = New DateTimePicker()
        cmbStatus = New ComboBox()
        btnSimpan = New Button()
        btnHapus = New Button()
        btnBersih = New Button()
        BackgroundWorker1 = New ComponentModel.BackgroundWorker()
        CType(jumlahNum, ComponentModel.ISupportInitialize).BeginInit()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' idTxt
        ' 
        idTxt.Location = New Point(93, 35)
        idTxt.Name = "idTxt"
        idTxt.Size = New Size(125, 27)
        idTxt.TabIndex = 0
        ' 
        ' namaTxt
        ' 
        namaTxt.Location = New Point(93, 90)
        namaTxt.Name = "namaTxt"
        namaTxt.Size = New Size(125, 27)
        namaTxt.TabIndex = 1
        ' 
        ' barangTxt
        ' 
        barangTxt.Location = New Point(93, 142)
        barangTxt.Name = "barangTxt"
        barangTxt.Size = New Size(125, 27)
        barangTxt.TabIndex = 2
        ' 
        ' jumlahNum
        ' 
        jumlahNum.Location = New Point(93, 207)
        jumlahNum.Name = "jumlahNum"
        jumlahNum.Size = New Size(150, 27)
        jumlahNum.TabIndex = 3
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(301, 11)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(462, 239)
        DataGridView1.TabIndex = 4
        ' 
        ' tanggalDt
        ' 
        tanggalDt.Location = New Point(93, 256)
        tanggalDt.Name = "tanggalDt"
        tanggalDt.Size = New Size(250, 27)
        tanggalDt.TabIndex = 5
        ' 
        ' cmbStatus
        ' 
        cmbStatus.FormattingEnabled = True
        cmbStatus.Location = New Point(93, 303)
        cmbStatus.Name = "cmbStatus"
        cmbStatus.Size = New Size(151, 28)
        cmbStatus.TabIndex = 6
        ' 
        ' btnSimpan
        ' 
        btnSimpan.Location = New Point(403, 271)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(94, 29)
        btnSimpan.TabIndex = 7
        btnSimpan.Text = "Simpan"
        btnSimpan.UseVisualStyleBackColor = True
        ' 
        ' btnHapus
        ' 
        btnHapus.Location = New Point(531, 271)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(94, 29)
        btnHapus.TabIndex = 8
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = True
        ' 
        ' btnBersih
        ' 
        btnBersih.Location = New Point(663, 271)
        btnBersih.Name = "btnBersih"
        btnBersih.Size = New Size(94, 29)
        btnBersih.TabIndex = 9
        btnBersih.Text = "Bersih"
        btnBersih.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnBersih)
        Controls.Add(btnHapus)
        Controls.Add(btnSimpan)
        Controls.Add(cmbStatus)
        Controls.Add(tanggalDt)
        Controls.Add(DataGridView1)
        Controls.Add(jumlahNum)
        Controls.Add(barangTxt)
        Controls.Add(namaTxt)
        Controls.Add(idTxt)
        Name = "Form1"
        Text = "Form1"
        CType(jumlahNum, ComponentModel.ISupportInitialize).EndInit()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents idTxt As TextBox
    Friend WithEvents namaTxt As TextBox
    Friend WithEvents barangTxt As TextBox
    Friend WithEvents jumlahNum As NumericUpDown
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents tanggalDt As DateTimePicker
    Friend WithEvents cmbStatus As ComboBox
    Friend WithEvents btnSimpan As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnBersih As Button
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker

End Class
