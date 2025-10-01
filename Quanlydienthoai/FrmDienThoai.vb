Imports System.Data.SqlClient

Public Class FrmDienThoai
    ' Chuỗi kết nối SQL Server (sửa Data Source theo máy bạn)
    Dim conn As New SqlConnection("Data Source=.;Initial Catalog=QLCuaHangDienThoai;Integrated Security=True")

    ' Hàm load dữ liệu
    Private Sub LoadData()
        Dim da As New SqlDataAdapter("SELECT * FROM DienThoai", conn)
        Dim dt As New DataTable
        da.Fill(dt)
        dgvDienThoai.DataSource = dt
    End Sub

    ' Khi Form load
    Private Sub FrmDienThoai_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    ' Nút Thêm
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Dim sql As String = "INSERT INTO DienThoai VALUES(@MaDT, @TenDT, @HangSX, @HeDH, @GiaBan, @SoLuong)"
        Dim cmd As New SqlCommand(sql, conn)

        cmd.Parameters.AddWithValue("@MaDT", txtMaDT.Text)
        cmd.Parameters.AddWithValue("@TenDT", txtTenDT.Text)
        cmd.Parameters.AddWithValue("@HangSX", txtHangSX.Text)
        cmd.Parameters.AddWithValue("@HeDH", txtHeDH.Text)
        cmd.Parameters.AddWithValue("@GiaBan", txtGiaBan.Text)
        cmd.Parameters.AddWithValue("@SoLuong", txtSoLuong.Text)

        conn.Open()
        cmd.ExecuteNonQuery()
        conn.Close()

        LoadData()
        MessageBox.Show("Thêm điện thoại thành công!")
    End Sub

    ' Nút Sửa
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Dim sql As String = "UPDATE DienThoai SET TenDienThoai=@TenDT, HangSanXuat=@HangSX, HeDieuHanh=@HeDH, GiaBan=@GiaBan, SoLuongTonKho=@SoLuong WHERE MaDienThoai=@MaDT"
        Dim cmd As New SqlCommand(sql, conn)

        cmd.Parameters.AddWithValue("@MaDT", txtMaDT.Text)
        cmd.Parameters.AddWithValue("@TenDT", txtTenDT.Text)
        cmd.Parameters.AddWithValue("@HangSX", txtHangSX.Text)
        cmd.Parameters.AddWithValue("@HeDH", txtHeDH.Text)
        cmd.Parameters.AddWithValue("@GiaBan", txtGiaBan.Text)
        cmd.Parameters.AddWithValue("@SoLuong", txtSoLuong.Text)

        conn.Open()
        cmd.ExecuteNonQuery()
        conn.Close()

        LoadData()
        MessageBox.Show("Cập nhật điện thoại thành công!")
    End Sub

    ' Nút Xóa
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Dim sql As String = "DELETE FROM DienThoai WHERE MaDienThoai=@MaDT"
        Dim cmd As New SqlCommand(sql, conn)

        cmd.Parameters.AddWithValue("@MaDT", txtMaDT.Text)

        conn.Open()
        cmd.ExecuteNonQuery()
        conn.Close()

        LoadData()
        MessageBox.Show("Xóa điện thoại thành công!")
    End Sub

    ' Nút Làm mới
    Private Sub btnLamMoi_Click(sender As Object, e As EventArgs) Handles btnLamMoi.Click
        txtMaDT.Clear()
        txtTenDT.Clear()
        txtHangSX.Clear()
        txtHeDH.Clear()
        txtGiaBan.Clear()
        txtSoLuong.Clear()
    End Sub

    ' Khi click vào 1 dòng trên DataGridView
    Private Sub dgvDienThoai_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDienThoai.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvDienThoai.Rows(e.RowIndex)
            txtMaDT.Text = row.Cells("MaDienThoai").Value.ToString()
            txtTenDT.Text = row.Cells("TenDienThoai").Value.ToString()
            txtHangSX.Text = row.Cells("HangSanXuat").Value.ToString()
            txtHeDH.Text = row.Cells("HeDieuHanh").Value.ToString()
            txtGiaBan.Text = row.Cells("GiaBan").Value.ToString()
            txtSoLuong.Text = row.Cells("SoLuongTonKho").Value.ToString()
        End If
    End Sub

    Private Sub dgvDienThoai_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDienThoai.CellContentClick

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub txtHeDH_TextChanged(sender As Object, e As EventArgs) Handles txtHeDH.TextChanged

    End Sub

    Private Sub txtSoLuong_TextChanged(sender As Object, e As EventArgs) Handles txtSoLuong.TextChanged

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub txtGiaBan_TextChanged(sender As Object, e As EventArgs) Handles txtGiaBan.TextChanged

    End Sub
End Class
