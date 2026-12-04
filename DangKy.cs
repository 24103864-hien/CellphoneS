using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;
using System.Security.Cryptography;

namespace Baocaocuoiki
{
    public partial class DangKy : Form
    {
        public DangKy()
        {
            InitializeComponent();
        }
        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            if (chkHienMatKhau.Checked)
            {
                txtMatKhau.PasswordChar = '\0';
                txtNhapLaiMatKhau.PasswordChar = '\0';
            }
            else
            {
                txtMatKhau.PasswordChar = '*';
                txtNhapLaiMatKhau.PasswordChar = '*';
            }
        }
        private string MaHoaMatKhau(string matKhau)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                // Chuyển mật khẩu thành mảng byte Unicode (UTF-16 LE)
                byte[] data = Encoding.Unicode.GetBytes(matKhau);

                // Mã hóa SHA-256
                byte[] hash = sha256.ComputeHash(data);

                // Chuyển kết quả thành chuỗi HEX
                return BitConverter.ToString(hash).Replace("-", "");
            }
        }
        //hàm check

        private bool ThemTaiKhoan(
            string hoTen,
            string soDienThoai,
            string taiKhoan,
            string matKhau)
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["QLConn"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Kiểm tra tài khoản đã tồn tại chưa
                string sqlKiemTra =
                    "SELECT COUNT(*) FROM TaiKhoan WHERE TaiKhoan = @TaiKhoan";

                using (SqlCommand cmd = new SqlCommand(sqlKiemTra, conn))
                {
                    cmd.Parameters.Add("@TaiKhoan", SqlDbType.NVarChar, 50).Value =
                        taiKhoan;

                    int soLuong = (int)cmd.ExecuteScalar();

                    if (soLuong > 0)
                    {
                        return false;
                    }
                }

                // Thêm tài khoản mới
                string sqlThem = @"
            INSERT INTO TaiKhoan
            (HoTen, SoDienThoai, TaiKhoan, MatKhauHash, ChucNang)
            VALUES
            (@HoTen, @SoDienThoai, @TaiKhoan, @MatKhauHash, @ChucNang)";

                using (SqlCommand cmd = new SqlCommand(sqlThem, conn))
                {
                    cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar, 100).Value =
                        hoTen;

                    cmd.Parameters.Add("@SoDienThoai", SqlDbType.NVarChar, 15).Value =
                        soDienThoai;

                    cmd.Parameters.Add("@TaiKhoan", SqlDbType.NVarChar, 50).Value =
                        taiKhoan;

                    cmd.Parameters.Add("@MatKhauHash", SqlDbType.Char, 64).Value =
                        MaHoaMatKhau(matKhau);

                    cmd.Parameters.Add("@ChucNang", SqlDbType.NVarChar, 20).Value =
                        "khách hàng";

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        //check thông tin ở SQL

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            string hoTen = txtHoTen.Text.Trim();
            string soDienThoai = txtSoDienThoai.Text.Trim();
            string taiKhoan = txtTaiKhoan.Text.Trim();
            string matKhau = txtMatKhau.Text;
            string nhapLaiMatKhau = txtNhapLaiMatKhau.Text;

            // Kiểm tra họ tên
            if (hoTen == "")
            {
                MessageBox.Show("Vui lòng nhập họ và tên!");
                txtHoTen.Focus();
                return;
            }

            // Kiểm tra số điện thoại
            if (soDienThoai == "")
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!");
                txtSoDienThoai.Focus();
                return;
            }

            if (soDienThoai.Length > 15)
            {
                MessageBox.Show("Số điện thoại không được vượt quá 15 ký tự!");
                txtSoDienThoai.Focus();
                return;
            }

            // Kiểm tra tài khoản
            if (taiKhoan == "")
            {
                MessageBox.Show("Vui lòng nhập tên tài khoản!");
                txtTaiKhoan.Focus();
                return;
            }

            // Kiểm tra mật khẩu
            if (matKhau == "")
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!");
                txtMatKhau.Focus();
                return;
            }

            // Kiểm tra nhập lại mật khẩu
            if (nhapLaiMatKhau == "")
            {
                MessageBox.Show("Vui lòng nhập lại mật khẩu!");
                txtNhapLaiMatKhau.Focus();
                return;
            }

            // Kiểm tra hai mật khẩu
            if (matKhau != nhapLaiMatKhau)
            {
                MessageBox.Show(
                    "Mật khẩu và nhập lại mật khẩu không trùng khớp!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtNhapLaiMatKhau.Clear();
                txtNhapLaiMatKhau.Focus();
                return;
            }

            // Kiểm tra độ dài mật khẩu
            if (matKhau.Length < 6 || matKhau.Length > 64)
            {
                MessageBox.Show("Mật khẩu phải có từ 6 đến 64 ký tự!");
                txtMatKhau.Focus();
                return;
            }

            try
            {
                bool ketQua = ThemTaiKhoan(
                    hoTen,
                    soDienThoai,
                    taiKhoan,
                    matKhau
                );

                if (ketQua)
                {
                    MessageBox.Show(
                        "Đăng ký tài khoản thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    this.Close();
                }
                else
                {
                    MessageBox.Show(
                        "Tên tài khoản đã tồn tại!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    txtTaiKhoan.Focus();
                    txtTaiKhoan.SelectAll();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi đăng ký tài khoản: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        //huỷ để quay lại đăng nhập
        private void btnHuy_Click(object sender, EventArgs e)
        {
             this.Close();
        }

        private void DangKy_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn thoát không?", "Đăng ký", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)e.Cancel = true;
        }
    }
}
