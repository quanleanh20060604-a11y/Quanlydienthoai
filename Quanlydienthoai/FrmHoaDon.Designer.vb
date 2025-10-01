<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmHoaDon
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        txtMaHD = New TextBox()
        txtMaKH = New TextBox()
        txtSoLuong = New TextBox()
        txtMaDT = New TextBox()
        txtThanhTien = New TextBox()
        btnThem = New Button()
        btnSua = New Button()
        btnXoa = New Button()
        btnLamMoi = New Button()
        dtpNgayLap = New DateTimePicker()
        dgvHoaDon = New DataGridView()
        Label8 = New Label()
        CType(dgvHoaDon, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 15F)
        Label1.ForeColor = SystemColors.HotTrack
        Label1.Location = New Point(299, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(194, 28)
        Label1.TabIndex = 0
        Label1.Text = "QUẢN LÝ HÓA ĐƠN "
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.ForeColor = SystemColors.Highlight
        Label2.Location = New Point(93, 46)
        Label2.Name = "Label2"
        Label2.Size = New Size(47, 15)
        Label2.TabIndex = 1
        Label2.Text = "Mã HD:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.ForeColor = SystemColors.Highlight
        Label3.Location = New Point(93, 93)
        Label3.Name = "Label3"
        Label3.Size = New Size(46, 15)
        Label3.TabIndex = 2
        Label3.Text = "Mã KH:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.ForeColor = SystemColors.Highlight
        Label4.Location = New Point(83, 139)
        Label4.Name = "Label4"
        Label4.Size = New Size(57, 15)
        Label4.TabIndex = 3
        Label4.Text = "Số lượng:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.ForeColor = SystemColors.Highlight
        Label5.Location = New Point(518, 44)
        Label5.Name = "Label5"
        Label5.Size = New Size(60, 15)
        Label5.TabIndex = 4
        Label5.Text = " Ngày lập:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.ForeColor = SystemColors.Highlight
        Label6.Location = New Point(533, 88)
        Label6.Name = "Label6"
        Label6.Size = New Size(45, 15)
        Label6.TabIndex = 5
        Label6.Text = "Mã ĐT:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.ForeColor = SystemColors.Highlight
        Label7.Location = New Point(515, 139)
        Label7.Name = "Label7"
        Label7.Size = New Size(67, 15)
        Label7.TabIndex = 6
        Label7.Text = "Thành tiền:"
        ' 
        ' txtMaHD
        ' 
        txtMaHD.Location = New Point(146, 38)
        txtMaHD.Name = "txtMaHD"
        txtMaHD.Size = New Size(125, 23)
        txtMaHD.TabIndex = 7
        ' 
        ' txtMaKH
        ' 
        txtMaKH.Location = New Point(146, 85)
        txtMaKH.Name = "txtMaKH"
        txtMaKH.Size = New Size(125, 23)
        txtMaKH.TabIndex = 8
        ' 
        ' txtSoLuong
        ' 
        txtSoLuong.Location = New Point(146, 131)
        txtSoLuong.Name = "txtSoLuong"
        txtSoLuong.Size = New Size(125, 23)
        txtSoLuong.TabIndex = 9
        ' 
        ' txtMaDT
        ' 
        txtMaDT.Location = New Point(588, 85)
        txtMaDT.Name = "txtMaDT"
        txtMaDT.Size = New Size(108, 23)
        txtMaDT.TabIndex = 11
        ' 
        ' txtThanhTien
        ' 
        txtThanhTien.Location = New Point(588, 131)
        txtThanhTien.Name = "txtThanhTien"
        txtThanhTien.Size = New Size(108, 23)
        txtThanhTien.TabIndex = 12
        ' 
        ' btnThem
        ' 
        btnThem.BackColor = SystemColors.Menu
        btnThem.Location = New Point(47, 182)
        btnThem.Name = "btnThem"
        btnThem.Size = New Size(98, 28)
        btnThem.TabIndex = 13
        btnThem.Text = "Thêm"
        btnThem.UseVisualStyleBackColor = False
        ' 
        ' btnSua
        ' 
        btnSua.BackColor = SystemColors.Menu
        btnSua.Location = New Point(230, 182)
        btnSua.Name = "btnSua"
        btnSua.Size = New Size(112, 28)
        btnSua.TabIndex = 14
        btnSua.Text = "Sửa"
        btnSua.UseVisualStyleBackColor = False
        ' 
        ' btnXoa
        ' 
        btnXoa.BackColor = SystemColors.Menu
        btnXoa.Location = New Point(435, 182)
        btnXoa.Name = "btnXoa"
        btnXoa.Size = New Size(99, 28)
        btnXoa.TabIndex = 15
        btnXoa.Text = "Xóa"
        btnXoa.UseVisualStyleBackColor = False
        ' 
        ' btnLamMoi
        ' 
        btnLamMoi.BackColor = SystemColors.Menu
        btnLamMoi.Location = New Point(617, 182)
        btnLamMoi.Name = "btnLamMoi"
        btnLamMoi.Size = New Size(106, 28)
        btnLamMoi.TabIndex = 16
        btnLamMoi.Text = "Làm mới"
        btnLamMoi.UseVisualStyleBackColor = False
        ' 
        ' dtpNgayLap
        ' 
        dtpNgayLap.Location = New Point(588, 38)
        dtpNgayLap.Name = "dtpNgayLap"
        dtpNgayLap.Size = New Size(108, 23)
        dtpNgayLap.TabIndex = 17
        ' 
        ' dgvHoaDon
        ' 
        dgvHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvHoaDon.Location = New Point(2, 259)
        dgvHoaDon.Name = "dgvHoaDon"
        dgvHoaDon.Size = New Size(808, 197)
        dgvHoaDon.TabIndex = 18
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.ForeColor = SystemColors.Highlight
        Label8.Location = New Point(323, 241)
        Label8.Name = "Label8"
        Label8.Size = New Size(133, 15)
        Label8.TabIndex = 19
        Label8.Text = "DANH SÁCH HÓA ĐƠN"
        ' 
        ' FrmHoaDon
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Label8)
        Controls.Add(dgvHoaDon)
        Controls.Add(dtpNgayLap)
        Controls.Add(btnLamMoi)
        Controls.Add(btnXoa)
        Controls.Add(btnSua)
        Controls.Add(btnThem)
        Controls.Add(txtThanhTien)
        Controls.Add(txtMaDT)
        Controls.Add(txtSoLuong)
        Controls.Add(txtMaKH)
        Controls.Add(txtMaHD)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "FrmHoaDon"
        Text = "FrmHoaDon"
        CType(dgvHoaDon, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents txtMaHD As TextBox
    Friend WithEvents txtMaKH As TextBox
    Friend WithEvents txtSoLuong As TextBox
    Friend WithEvents txtMaDT As TextBox
    Friend WithEvents txtThanhTien As TextBox
    Friend WithEvents btnThem As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnLamMoi As Button
    Friend WithEvents dtpNgayLap As DateTimePicker
    Friend WithEvents dgvHoaDon As DataGridView
    Friend WithEvents Label8 As Label
End Class
