<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmKhachHang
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
        txtMaKH = New TextBox()
        txtHoTen = New TextBox()
        txtGioiTinh = New TextBox()
        txtSDT = New TextBox()
        txtDiaChi = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        btnThem = New Button()
        btnSua = New Button()
        btnXoa = New Button()
        btnLamMoi = New Button()
        dgvKhachHang = New DataGridView()
        Label8 = New Label()
        CType(dgvKhachHang, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtMaKH
        ' 
        txtMaKH.Location = New Point(183, 66)
        txtMaKH.Name = "txtMaKH"
        txtMaKH.Size = New Size(103, 23)
        txtMaKH.TabIndex = 0
        ' 
        ' txtHoTen
        ' 
        txtHoTen.Location = New Point(506, 66)
        txtHoTen.Name = "txtHoTen"
        txtHoTen.Size = New Size(103, 23)
        txtHoTen.TabIndex = 1
        ' 
        ' txtGioiTinh
        ' 
        txtGioiTinh.Location = New Point(183, 114)
        txtGioiTinh.Name = "txtGioiTinh"
        txtGioiTinh.Size = New Size(106, 23)
        txtGioiTinh.TabIndex = 2
        ' 
        ' txtSDT
        ' 
        txtSDT.Location = New Point(506, 114)
        txtSDT.Name = "txtSDT"
        txtSDT.Size = New Size(103, 23)
        txtSDT.TabIndex = 3
        ' 
        ' txtDiaChi
        ' 
        txtDiaChi.Location = New Point(183, 166)
        txtDiaChi.Name = "txtDiaChi"
        txtDiaChi.Size = New Size(106, 23)
        txtDiaChi.TabIndex = 4
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 15F)
        Label1.ForeColor = SystemColors.Highlight
        Label1.Location = New Point(279, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(249, 28)
        Label1.TabIndex = 5
        Label1.Text = "QUẢN LÝ KHÁCH HÀNG     "
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.ForeColor = SystemColors.Highlight
        Label2.Location = New Point(128, 74)
        Label2.Name = "Label2"
        Label2.Size = New Size(49, 15)
        Label2.TabIndex = 6
        Label2.Text = "Mã KH :"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.ForeColor = SystemColors.Highlight
        Label3.Location = New Point(128, 122)
        Label3.Name = "Label3"
        Label3.Size = New Size(55, 15)
        Label3.TabIndex = 7
        Label3.Text = "Giới tính:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.ForeColor = SystemColors.Highlight
        Label4.Location = New Point(454, 74)
        Label4.Name = "Label4"
        Label4.Size = New Size(46, 15)
        Label4.TabIndex = 8
        Label4.Text = "Họ tên:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.ForeColor = SystemColors.Highlight
        Label5.Location = New Point(469, 122)
        Label5.Name = "Label5"
        Label5.Size = New Size(31, 15)
        Label5.TabIndex = 9
        Label5.Text = "SĐT:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(102, 177)
        Label6.Name = "Label6"
        Label6.Size = New Size(0, 15)
        Label6.TabIndex = 10
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.ForeColor = SystemColors.Highlight
        Label7.Location = New Point(128, 174)
        Label7.Name = "Label7"
        Label7.Size = New Size(49, 15)
        Label7.TabIndex = 11
        Label7.Text = " Địa chỉ:"
        ' 
        ' btnThem
        ' 
        btnThem.BackColor = SystemColors.Menu
        btnThem.Location = New Point(102, 219)
        btnThem.Name = "btnThem"
        btnThem.Size = New Size(98, 21)
        btnThem.TabIndex = 12
        btnThem.Text = "Thêm"
        btnThem.UseVisualStyleBackColor = False
        ' 
        ' btnSua
        ' 
        btnSua.BackColor = SystemColors.Menu
        btnSua.Location = New Point(264, 219)
        btnSua.Name = "btnSua"
        btnSua.Size = New Size(105, 22)
        btnSua.TabIndex = 13
        btnSua.Text = "Sửa"
        btnSua.UseVisualStyleBackColor = False
        ' 
        ' btnXoa
        ' 
        btnXoa.BackColor = SystemColors.Menu
        btnXoa.Location = New Point(432, 217)
        btnXoa.Name = "btnXoa"
        btnXoa.Size = New Size(96, 23)
        btnXoa.TabIndex = 14
        btnXoa.Text = "Xóa"
        btnXoa.UseVisualStyleBackColor = False
        ' 
        ' btnLamMoi
        ' 
        btnLamMoi.BackColor = SystemColors.Menu
        btnLamMoi.Location = New Point(590, 217)
        btnLamMoi.Name = "btnLamMoi"
        btnLamMoi.Size = New Size(88, 24)
        btnLamMoi.TabIndex = 15
        btnLamMoi.Text = "Làm mới"
        btnLamMoi.UseVisualStyleBackColor = False
        ' 
        ' dgvKhachHang
        ' 
        dgvKhachHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvKhachHang.Location = New Point(6, 280)
        dgvKhachHang.Name = "dgvKhachHang"
        dgvKhachHang.Size = New Size(791, 165)
        dgvKhachHang.TabIndex = 16
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.ForeColor = SystemColors.Highlight
        Label8.Location = New Point(306, 262)
        Label8.Name = "Label8"
        Label8.Size = New Size(156, 15)
        Label8.TabIndex = 17
        Label8.Text = "DANH SÁCH KHÁCH HÀNG"
        ' 
        ' FrmKhachHang
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Label8)
        Controls.Add(dgvKhachHang)
        Controls.Add(btnLamMoi)
        Controls.Add(btnXoa)
        Controls.Add(btnSua)
        Controls.Add(btnThem)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txtDiaChi)
        Controls.Add(txtSDT)
        Controls.Add(txtGioiTinh)
        Controls.Add(txtHoTen)
        Controls.Add(txtMaKH)
        Name = "FrmKhachHang"
        Text = "FrmKhachHang"
        CType(dgvKhachHang, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtMaKH As TextBox
    Friend WithEvents txtHoTen As TextBox
    Friend WithEvents txtGioiTinh As TextBox
    Friend WithEvents txtSDT As TextBox
    Friend WithEvents txtDiaChi As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents btnThem As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnLamMoi As Button
    Friend WithEvents dgvKhachHang As DataGridView
    Friend WithEvents Label8 As Label
End Class
