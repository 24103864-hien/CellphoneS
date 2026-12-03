
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace CellphoneS
{
    public static class HoaDonDAL
    {
        private static string ConnStr =>
            ConfigurationManager.ConnectionStrings["CellPhoneSConn"].ConnectionString;

        // 1. Lấy danh sách hóa đơn, mỗi hóa đơn chỉ hiển thị một dòng
        public static DataTable LayTatCa()
        {
            string sql = @"
        SELECT
            MaHD AS [Mã Hóa Đơn],
            MAX(NgayLap) AS [Ngày Lập],
            MAX(KhachHang) AS [Khách Hàng],
            MAX(SDT) AS [SDT],
            STRING_AGG(SanPham, ', ') AS [Sản Phẩm],
            SUM(SoLuong) AS [Số Lượng],
            MAX(TrangThai) AS [Trạng Thái],
            MAX(TaiKhoan.TaiKhoan) AS [Nhân Viên],
            SUM(ThanhTien) AS [Thành Tiền]
        FROM HoaDon
        LEFT JOIN TaiKhoan
            ON HoaDon.MaNV = TaiKhoan.MaTaiKhoan
        GROUP BY MaHD
        ORDER BY MAX(NgayLap) DESC";

            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(ConnStr))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
            {
                da.Fill(dt);
            }

            return dt;
        }
        public static DataTable LoadNhanVien()
        {
            string sql = @"SELECT MaTaiKhoan, TaiKhoan
                   FROM TaiKhoan
                   WHERE ChucNang = N'nhân viên'
                   ORDER BY TaiKhoan";

            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(ConnStr))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
            {
                da.Fill(dt);
            }

            return dt;
        }

        // 2. Lấy các dòng sản phẩm trong khoảng ngày
        // Chỉ lấy sản phẩm thuộc hóa đơn đã hoàn thành
        public static DataTable LayTatCaHoaDonTheoNgay(DateTime tu, DateTime den)
        {
            string connectionString = ConfigurationManager
                .ConnectionStrings["CellPhoneSConn"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"
            SELECT
                MaHD AS [Mã Hóa Đơn],
                MAX(NgayLap) AS [Ngày Lập],
                MAX(KhachHang) AS [Khách Hàng],
                MAX(SDT) AS [SDT],
                COUNT(*) AS [Số Loại Sản Phẩm],
                SUM(SoLuong) AS [Số Lượng],
                SUM(DonGia * SoLuong) AS [Tổng Tiền],
                SUM(ThanhTien) AS [Thành Tiền],
                MAX(TrangThai) AS [Trạng Thái],
                MAX(TaiKhoan.TaiKhoan) AS [Nhân Viên]
            FROM HoaDon
            LEFT JOIN TaiKhoan
                ON HoaDon.MaNV = TaiKhoan.MaTaiKhoan
            WHERE TrangThai = N'Hoàn thành'
                AND NgayLap >= @TuNgay
                AND NgayLap < DATEADD(DAY, 1, @DenNgay)
            GROUP BY MaHD
            ORDER BY MAX(NgayLap) DESC";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);

                da.SelectCommand.Parameters.AddWithValue("@TuNgay", tu.Date);
                da.SelectCommand.Parameters.AddWithValue("@DenNgay", den.Date);

                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }
        // 8. Lấy danh sách hóa đơn theo nhân viên

        public static DataTable LayHoaDonTheoNhanVien(int maNV, DateTime tu, DateTime den)
        {
            string connectionString = ConfigurationManager
                .ConnectionStrings["CellPhoneSConn"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"
            SELECT
                hd.MaHD AS [Mã Hóa Đơn],
                MAX(hd.NgayLap) AS [Ngày Lập],
                MAX(hd.KhachHang) AS [Khách Hàng],
                MAX(hd.SDT) AS [Số Điện Thoại],
                MAX(hd.TrangThai) AS [Trạng Thái],
                MAX(tk.TaiKhoan) AS [Nhân Viên],
                COUNT(*) AS [Số Loại Sản Phẩm],
                SUM(hd.SoLuong) AS [Số Lượng],
                SUM(hd.ThanhTien) AS [Thành Tiền]
            FROM dbo.HoaDon hd
            INNER JOIN dbo.TaiKhoan tk
                ON hd.MaNV = tk.MaTaiKhoan
            WHERE hd.MaNV = @MaNV
                AND hd.TrangThai = N'Hoàn thành'
                AND hd.NgayLap >= @TuNgay
                AND hd.NgayLap < DATEADD(DAY, 1, @DenNgay)
            GROUP BY hd.MaHD
            ORDER BY MAX(hd.NgayLap) DESC";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaNV", SqlDbType.Int).Value = maNV;
                    cmd.Parameters.Add("@TuNgay", SqlDbType.Date).Value = tu.Date;
                    cmd.Parameters.Add("@DenNgay", SqlDbType.Date).Value = den.Date;

                    DataTable dt = new DataTable();

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);

                    return dt;
                }
            }
        }

        // 3. Lấy chi tiết sản phẩm theo mã hóa đơn
        public static DataTable LayChiTietTheoMaHD(string maHD)
        {
            string sql = @"
                SELECT
                    MaSP AS [Mã Sản Phẩm],
                    SanPham AS [Tên Sản Phẩm],
                    SoLuong AS [Số Lượng],
                    DonGia AS [Đơn Giá],
                    ThanhTien AS [Thành Tiền]
                FROM HoaDon
                WHERE MaHD = @MaHD";

            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(ConnStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaHD", SqlDbType.NVarChar, 30).Value = maHD;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }

        // 4. Xác nhận hóa đơn
        // Cập nhật tất cả dòng sản phẩm có cùng MaHD
        // Xác nhận hóa đơn và lưu mã nhân viên xác nhận
        public static bool XacNhanHoaDon(string maHD)
        {
            string sql = @"
        UPDATE HoaDon
        SET TrangThai = N'Hoàn thành',
            MaNV = @MaNV
        WHERE MaHD = @MaHD
          AND TrangThai = N'Chờ Xác Nhận'";

            using (SqlConnection conn = new SqlConnection(ConnStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaHD", SqlDbType.NVarChar, 30).Value = maHD;
                cmd.Parameters.Add("@MaNV", SqlDbType.Int).Value = PhienDangNhap.MaTaiKhoan;

                conn.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // 6. Thêm một sản phẩm vào hóa đơn
        // Một hóa đơn có nhiều sản phẩm thì gọi hàm này nhiều lần
        public static bool ThemHoaDon(
            string maHD,
            string maSP,
            string khachHang,
            string sdt,
            string sanPham,
            int soLuong,
            decimal donGia,
            decimal thanhTien)
        {
            string sql = @"
                INSERT INTO HoaDon
                (
                    MaHD, MaSP, KhachHang, SDT, SanPham,
                    SoLuong, DonGia, ThanhTien, NgayLap, TrangThai
                )
                VALUES
                (
                    @MaHD, @MaSP, @KhachHang, @SDT, @SanPham,
                    @SoLuong, @DonGia, @ThanhTien, GETDATE(), N'Chờ Xác Nhận'
                )";

            using (SqlConnection conn = new SqlConnection(ConnStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaHD", SqlDbType.NVarChar, 30).Value = maHD;
                cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar, 20).Value = maSP;
                cmd.Parameters.Add("@KhachHang", SqlDbType.NVarChar, 100).Value = khachHang;
                cmd.Parameters.Add("@SDT", SqlDbType.VarChar, 20).Value =
                    string.IsNullOrEmpty(sdt) ? (object)DBNull.Value : sdt;
                cmd.Parameters.Add("@SanPham", SqlDbType.NVarChar, 200).Value = sanPham;
                cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = soLuong;
                cmd.Parameters.Add("@DonGia", SqlDbType.Decimal).Value = donGia;
                cmd.Parameters.Add("@ThanhTien", SqlDbType.Decimal).Value = thanhTien;

                conn.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // 7. Tạo mã hóa đơn mới
        public static string TaoMaHoaDon()
        {
            using (SqlConnection conn = new SqlConnection(ConnStr))
            {
                conn.Open();

                string sql = @"
                    SELECT ISNULL(
                        MAX(TRY_CAST(SUBSTRING(MaHD, 3, 20) AS INT)), 0
                    ) + 1
                    FROM HoaDon
                    WHERE MaHD LIKE 'HD%'";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    int so = Convert.ToInt32(cmd.ExecuteScalar());

                    return "HD" + so.ToString("D3");
                }
            }
        }
        public static bool ThemNhieuHoaDon(
    string maHD,
    string khachHang,
    string sdt,
    List<ChiTietGioHang> danhSach)
        {
            using (SqlConnection conn = new SqlConnection(ConnStr))
            {
                conn.Open();

                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    foreach (ChiTietGioHang sp in danhSach)
                    {
                        string sql = @"
                    INSERT INTO HoaDon
                    (MaHD, MaSP, KhachHang, SDT, SanPham,
                     SoLuong, DonGia, ThanhTien, NgayLap, TrangThai)
                    VALUES
                    (@MaHD, @MaSP, @KhachHang, @SDT, @SanPham,
                     @SoLuong, @DonGia, @ThanhTien, GETDATE(), N'Chờ Xác Nhận')";

                        using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                        {
                            cmd.Parameters.Add("@MaHD", SqlDbType.NVarChar, 30).Value = maHD;
                            cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar, 20).Value = sp.MaSP;
                            cmd.Parameters.Add("@KhachHang", SqlDbType.NVarChar, 100).Value = khachHang;
                            cmd.Parameters.Add("@SDT", SqlDbType.VarChar, 20).Value = sdt;
                            cmd.Parameters.Add("@SanPham", SqlDbType.NVarChar, 200).Value = sp.TenSP;
                            cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = sp.SoLuong;
                            cmd.Parameters.Add("@DonGia", SqlDbType.Decimal).Value = sp.DonGia;
                            cmd.Parameters.Add("@ThanhTien", SqlDbType.Decimal).Value = sp.DonGia * sp.SoLuong;

                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Tất cả sản phẩm lưu thành công thì xác nhận giao dịch
                    tran.Commit();
                    return true;
                }
                catch
                {
                    // Có lỗi thì hủy toàn bộ các dòng đã thêm
                    tran.Rollback();
                    throw;
                }
            }
        }
    }
}
