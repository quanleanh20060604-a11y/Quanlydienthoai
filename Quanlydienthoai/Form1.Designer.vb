<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        btnDienThoai = New Button()
        btnKhachHang = New Button()
        btnHoaDon = New Button()
        Label1 = New Label()
        Label2 = New Label()
        btnThoat = New Button()
        SuspendLayout()
        ' 
        ' btnDienThoai
        ' 
        btnDienThoai.BackColor = SystemColors.Menu
        btnDienThoai.Location = New Point(314, 112)
        btnDienThoai.Name = "btnDienThoai"
        btnDienThoai.Size = New Size(173, 62)
        btnDienThoai.TabIndex = 0
        btnDienThoai.Text = "Quản lý Điện Thoại"
        btnDienThoai.UseVisualStyleBackColor = False
        ' 
        ' btnKhachHang
        ' 
        btnKhachHang.BackColor = SystemColors.Menu
        btnKhachHang.Location = New Point(314, 211)
        btnKhachHang.Name = "btnKhachHang"
        btnKhachHang.Size = New Size(173, 66)
        btnKhachHang.TabIndex = 1
        btnKhachHang.Text = "Quản lý Khách Hàng"
        btnKhachHang.UseVisualStyleBackColor = False
        ' 
        ' btnHoaDon
        ' 
        btnHoaDon.BackColor = SystemColors.Menu
        btnHoaDon.Location = New Point(314, 303)
        btnHoaDon.Name = "btnHoaDon"
        btnHoaDon.Size = New Size(173, 65)
        btnHoaDon.TabIndex = 2
        btnHoaDon.Text = "Quản lý Hóa Đơn"
        btnHoaDon.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 15F)
        Label1.ForeColor = SystemColors.HotTrack
        Label1.Location = New Point(193, 24)
        Label1.Name = "Label1"
        Label1.Size = New Size(423, 28)
        Label1.TabIndex = 3
        Label1.Text = " PHẦN MỀM QUẢN LÝ CỬA HÀNG ĐIỆN THOẠI"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.ForeColor = Color.IndianRed
        Label2.Location = New Point(302, 76)
        Label2.Name = "Label2"
        Label2.Size = New Size(197, 15)
        Label2.TabIndex = 4
        Label2.Text = "Xin chào, vui lòng chọn chức năng: "
        ' 
        ' btnThoat
        ' 
        btnThoat.BackColor = SystemColors.Menu
        btnThoat.Location = New Point(326, 392)
        btnThoat.Name = "btnThoat"
        btnThoat.Size = New Size(143, 21)
        btnThoat.TabIndex = 5
        btnThoat.Text = "Thoát"
        btnThoat.UseVisualStyleBackColor = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnThoat)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(btnHoaDon)
        Controls.Add(btnKhachHang)
        Controls.Add(btnDienThoai)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnDienThoai As Button
    Friend WithEvents btnKhachHang As Button
    Friend WithEvents btnHoaDon As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnThoat As Button
End Class
