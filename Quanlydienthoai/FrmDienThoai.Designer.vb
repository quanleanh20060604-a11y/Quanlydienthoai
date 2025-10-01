<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmDienThoai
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
        txtMaDT = New TextBox()
        txtTenDT = New TextBox()
        txtGiaBan = New TextBox()
        txtHangSX = New TextBox()
        txtHeDH = New TextBox()
        txtSoLuong = New TextBox()
        dgvDienThoai = New DataGridView()
        btnThem = New Button()
        btnSua = New Button()
        btnXoa = New Button()
        btnLamMoi = New Button()
        Label8 = New Label()
        CType(dgvDienThoai, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 15F)
        Label1.ForeColor = SystemColors.Highlight
        Label1.Location = New Point(305, 18)
        Label1.Name = "Label1"
        Label1.Size = New Size(204, 28)
        Label1.TabIndex = 0
        Label1.Text = "QUẢN LÝ ĐIỆN THOẠI"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.ForeColor = SystemColors.Highlight
        Label2.Location = New Point(144, 68)
        Label2.Name = "Label2"
        Label2.Size = New Size(45, 15)
        Label2.TabIndex = 1
        Label2.Text = "Mã ĐT:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.ForeColor = SystemColors.Highlight
        Label3.Location = New Point(139, 119)
        Label3.Name = "Label3"
        Label3.Size = New Size(47, 15)
        Label3.TabIndex = 2
        Label3.Text = "Tên ĐT:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.ForeColor = SystemColors.Highlight
        Label4.Location = New Point(139, 173)
        Label4.Name = "Label4"
        Label4.Size = New Size(50, 15)
        Label4.TabIndex = 3
        Label4.Text = "Giá bán:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.ForeColor = SystemColors.HotTrack
        Label5.Location = New Point(478, 68)
        Label5.Name = "Label5"
        Label5.Size = New Size(55, 15)
        Label5.TabIndex = 4
        Label5.Text = "Hãng SX:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.ForeColor = SystemColors.Highlight
        Label6.Location = New Point(485, 116)
        Label6.Name = "Label6"
        Label6.Size = New Size(48, 15)
        Label6.TabIndex = 5
        Label6.Text = "Hệ ĐH: "
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.ForeColor = SystemColors.Highlight
        Label7.Location = New Point(476, 173)
        Label7.Name = "Label7"
        Label7.Size = New Size(57, 15)
        Label7.TabIndex = 6
        Label7.Text = "Số lượng:"
        ' 
        ' txtMaDT
        ' 
        txtMaDT.Location = New Point(204, 60)
        txtMaDT.Name = "txtMaDT"
        txtMaDT.Size = New Size(114, 23)
        txtMaDT.TabIndex = 7
        ' 
        ' txtTenDT
        ' 
        txtTenDT.Location = New Point(204, 111)
        txtTenDT.Name = "txtTenDT"
        txtTenDT.Size = New Size(114, 23)
        txtTenDT.TabIndex = 8
        ' 
        ' txtGiaBan
        ' 
        txtGiaBan.Location = New Point(202, 165)
        txtGiaBan.Name = "txtGiaBan"
        txtGiaBan.Size = New Size(116, 23)
        txtGiaBan.TabIndex = 9
        ' 
        ' txtHangSX
        ' 
        txtHangSX.Location = New Point(539, 60)
        txtHangSX.Name = "txtHangSX"
        txtHangSX.Size = New Size(120, 23)
        txtHangSX.TabIndex = 10
        ' 
        ' txtHeDH
        ' 
        txtHeDH.Location = New Point(539, 111)
        txtHeDH.Name = "txtHeDH"
        txtHeDH.Size = New Size(120, 23)
        txtHeDH.TabIndex = 11
        ' 
        ' txtSoLuong
        ' 
        txtSoLuong.Location = New Point(539, 165)
        txtSoLuong.Name = "txtSoLuong"
        txtSoLuong.Size = New Size(120, 23)
        txtSoLuong.TabIndex = 12
        ' 
        ' dgvDienThoai
        ' 
        dgvDienThoai.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvDienThoai.Location = New Point(2, 293)
        dgvDienThoai.Name = "dgvDienThoai"
        dgvDienThoai.Size = New Size(804, 160)
        dgvDienThoai.TabIndex = 13
        ' 
        ' btnThem
        ' 
        btnThem.BackColor = SystemColors.Menu
        btnThem.Location = New Point(103, 220)
        btnThem.Name = "btnThem"
        btnThem.Size = New Size(103, 26)
        btnThem.TabIndex = 14
        btnThem.Text = "Thêm"
        btnThem.UseVisualStyleBackColor = False
        ' 
        ' btnSua
        ' 
        btnSua.BackColor = SystemColors.Menu
        btnSua.Location = New Point(262, 218)
        btnSua.Name = "btnSua"
        btnSua.Size = New Size(109, 28)
        btnSua.TabIndex = 15
        btnSua.Text = "Sửa"
        btnSua.UseVisualStyleBackColor = False
        ' 
        ' btnXoa
        ' 
        btnXoa.BackColor = SystemColors.Menu
        btnXoa.Location = New Point(434, 220)
        btnXoa.Name = "btnXoa"
        btnXoa.Size = New Size(114, 27)
        btnXoa.TabIndex = 16
        btnXoa.Text = "Xóa"
        btnXoa.UseVisualStyleBackColor = False
        ' 
        ' btnLamMoi
        ' 
        btnLamMoi.BackColor = SystemColors.Menu
        btnLamMoi.Location = New Point(595, 220)
        btnLamMoi.Name = "btnLamMoi"
        btnLamMoi.Size = New Size(115, 27)
        btnLamMoi.TabIndex = 17
        btnLamMoi.Text = "Làm mới"
        btnLamMoi.UseVisualStyleBackColor = False
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.ForeColor = SystemColors.Highlight
        Label8.Location = New Point(330, 275)
        Label8.Name = "Label8"
        Label8.Size = New Size(143, 15)
        Label8.TabIndex = 18
        Label8.Text = "DANH SÁCH ĐIỆN THOẠI"
        ' 
        ' FrmDienThoai
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Label8)
        Controls.Add(btnLamMoi)
        Controls.Add(btnXoa)
        Controls.Add(btnSua)
        Controls.Add(btnThem)
        Controls.Add(dgvDienThoai)
        Controls.Add(txtSoLuong)
        Controls.Add(txtHeDH)
        Controls.Add(txtHangSX)
        Controls.Add(txtGiaBan)
        Controls.Add(txtTenDT)
        Controls.Add(txtMaDT)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "FrmDienThoai"
        Text = "FrmDienThoai"
        CType(dgvDienThoai, ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents txtMaDT As TextBox
    Friend WithEvents txtTenDT As TextBox
    Friend WithEvents txtGiaBan As TextBox
    Friend WithEvents txtHangSX As TextBox
    Friend WithEvents txtHeDH As TextBox
    Friend WithEvents txtSoLuong As TextBox
    Friend WithEvents dgvDienThoai As DataGridView
    Friend WithEvents btnThem As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnLamMoi As Button
    Friend WithEvents Label8 As Label
End Class
