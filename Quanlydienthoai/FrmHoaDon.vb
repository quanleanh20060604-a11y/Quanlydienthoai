Imports System.Data.SqlClient

Public Class FrmHoaDon
    ' Chuỗi kết nối SQL Server (sửa Data Source theo máy của bạn)
    Dim conn As New SqlConnection("Data Source=.;Initial Catalog=QLCuaHangDienThoai;Integrated Security=True")

    ' Hàm load dữ liệu
    Private Sub LoadData()
        Dim da As New SqlDataAdapter("SELECT * FROM HoaDon", conn)
        Dim dt As New DataTable
        da.Fill(dt)
        dgvHoaDon.DataSource = dt
    End Sub

    ' Khi Form load
    Private Sub FrmHoaDon_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    ' Nút Thêm
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Dim sql As String = "INSERT INTO HoaDon VALUES(@MaHD, @MaKH, @MaDT, @NgayLap, @SoLuong, @ThanhTien)"
        Dim cmd As New SqlCommand(sql, conn)

        cmd.Parameters.AddWithValue("@MaHD", txtMaHD.Text)
        cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text)
        cmd.Parameters.AddWithValue("@MaDT", txtMaDT.Text)
        cmd.Parameters.AddWithValue("@NgayLap", dtpNgayLap.Value)
        cmd.Parameters.AddWithValue("@SoLuong", txtSoLuong.Text)
        cmd.Parameters.AddWithValue("@ThanhTien", txtThanhTien.Text)

        conn.Open()
        cmd.ExecuteNonQuery()
        conn.Close()

        LoadData()
        MessageBox.Show("Thêm hóa đơn thành công!")
    End Sub

    ' Nút Sửa
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Dim sql As String = "UPDATE HoaDon SET MaKhachHang=@MaKH, MaDienThoai=@MaDT, NgayLap=@NgayLap, SoLuong=@SoLuong, ThanhTien=@ThanhTien WHERE MaHoaDon=@MaHD"
        Dim cmd As New SqlCommand(sql, conn)

        cmd.Parameters.AddWithValue("@MaHD", txtMaHD.Text)
        cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text)
        cmd.Parameters.AddWithValue("@MaDT", txtMaDT.Text)
        cmd.Parameters.AddWithValue("@NgayLap", dtpNgayLap.Value)
        cmd.Parameters.AddWithValue("@SoLuong", txtSoLuong.Text)
        cmd.Parameters.AddWithValue("@ThanhTien", txtThanhTien.Text)

        conn.Open()
        cmd.ExecuteNonQuery()
        conn.Close()

        LoadData()
        MessageBox.Show("Cập nhật hóa đơn thành công!")
    End Sub

    ' Nút Xóa
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Dim sql As String = "DELETE FROM HoaDon WHERE MaHoaDon=@MaHD"
        Dim cmd As New SqlCommand(sql, conn)

        cmd.Parameters.AddWithValue("@MaHD", txtMaHD.Text)

        conn.Open()
        cmd.ExecuteNonQuery()
        conn.Close()

        LoadData()
        MessageBox.Show("Xóa hóa đơn thành công!")
    End Sub

    ' Nút Làm mới
    Private Sub btnLamMoi_Click(sender As Object, e As EventArgs) Handles btnLamMoi.Click
        txtMaHD.Clear()
        txtMaKH.Clear()
        txtMaDT.Clear()
        txtSoLuong.Clear()
        txtThanhTien.Clear()
        dtpNgayLap.Value = DateTime.Now
    End Sub

    ' Khi click vào 1 dòng trên DataGridView
    Private Sub dgvHoaDon_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvHoaDon.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvHoaDon.Rows(e.RowIndex)
            txtMaHD.Text = row.Cells("MaHoaDon").Value.ToString()
            txtMaKH.Text = row.Cells("MaKhachHang").Value.ToString()
            txtMaDT.Text = row.Cells("MaDienThoai").Value.ToString()
            dtpNgayLap.Value = Convert.ToDateTime(row.Cells("NgayLap").Value)
            txtSoLuong.Text = row.Cells("SoLuong").Value.ToString()
            txtThanhTien.Text = row.Cells("ThanhTien").Value.ToString()
        End If
    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click

    End Sub
End Class
