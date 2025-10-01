Public Class Form1
    Private Sub btnDienThoai_Click(sender As Object, e As EventArgs) Handles btnDienThoai.Click
        Dim f As New FrmDienThoai
        f.ShowDialog()
    End Sub

    Private Sub btnKhachHang_Click(sender As Object, e As EventArgs) Handles btnKhachHang.Click
        Dim f As New FrmKhachHang
        f.ShowDialog()
    End Sub

    Private Sub btnHoaDon_Click(sender As Object, e As EventArgs) Handles btnHoaDon.Click
        Dim f As New FrmHoaDon
        f.ShowDialog()
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Application.Exit()
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub
End Class
