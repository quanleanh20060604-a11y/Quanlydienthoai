Imports System.Data.SqlClient

Public Class FrmKhachHang
    ' Chuỗi kết nối SQL Server (sửa Data Source theo máy của bạn)
    Dim conn As New SqlConnection("Data Source=.;Initial Catalog=QLCuaHangDienThoai;Integrated Security=True")

    ' Hàm load dữ liệu vào DataGridView
    Private Sub LoadData()
        Dim da As New SqlDataAdapter("SELECT * FROM KhachHang", conn)
        Dim dt As New DataTable
        da.Fill(dt)
        dgvKhachHang.DataSource = dt
    End Sub

    ' Form load
    Private Sub FrmKhachHang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    ' Nút Thêm
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Dim sql As String = "INSERT INTO KhachHang VALUES(@MaKH, @HoTen, @GioiTinh, @SDT, @DiaChi)"
        Dim cmd As New SqlCommand(sql, conn)

        cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text)
        cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text)
        cmd.Parameters.AddWithValue("@GioiTinh", txtGioiTinh.Text)
        cmd.Parameters.AddWithValue("@SDT", txtSDT.Text)
        cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text)

        conn.Open()
        cmd.ExecuteNonQuery()
        conn.Close()

        LoadData()
        MessageBox.Show("Thêm khách hàng thành công!")
    End Sub

    ' Nút Sửa
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Dim sql As String = "UPDATE KhachHang SET HoTen=@HoTen, GioiTinh=@GioiTinh, SoDienThoai=@SDT, DiaChi=@DiaChi WHERE MaKhachHang=@MaKH"
        Dim cmd As New SqlCommand(sql, conn)

        cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text)
        cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text)
        cmd.Parameters.AddWithValue("@GioiTinh", txtGioiTinh.Text)
        cmd.Parameters.AddWithValue("@SDT", txtSDT.Text)
        cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text)

        conn.Open()
        cmd.ExecuteNonQuery()
        conn.Close()

        LoadData()
        MessageBox.Show("Cập nhật khách hàng thành công!")
    End Sub

    ' Nút Xóa
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Dim sql As String = "DELETE FROM KhachHang WHERE MaKhachHang=@MaKH"
        Dim cmd As New SqlCommand(sql, conn)

        cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text)

        conn.Open()
        cmd.ExecuteNonQuery()
        conn.Close()

        LoadData()
        MessageBox.Show("Xóa khách hàng thành công!")
    End Sub

    ' Nút Làm mới (xóa TextBox)
    Private Sub btnLamMoi_Click(sender As Object, e As EventArgs) Handles btnLamMoi.Click
        txtMaKH.Clear()
        txtHoTen.Clear()
        txtGioiTinh.Clear()
        txtSDT.Clear()
        txtDiaChi.Clear()
    End Sub

    ' Khi click vào 1 dòng trong DataGridView → đổ dữ liệu lên TextBox
    Private Sub dgvKhachHang_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvKhachHang.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvKhachHang.Rows(e.RowIndex)
            txtMaKH.Text = row.Cells("MaKhachHang").Value.ToString()
            txtHoTen.Text = row.Cells("HoTen").Value.ToString()
            txtGioiTinh.Text = row.Cells("GioiTinh").Value.ToString()
            txtSDT.Text = row.Cells("SoDienThoai").Value.ToString()
            txtDiaChi.Text = row.Cells("DiaChi").Value.ToString()
        End If
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub
End Class
