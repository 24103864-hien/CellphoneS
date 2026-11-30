using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace Baocaocuoiki
{
    public partial class QuenMatKhau : Form
    {
        public QuenMatKhau()
        {
            InitializeComponent();
        }

        private void btnhienmk(object sender, EventArgs e)
        {
            {
                if (chkHienMatKhau.Checked)
                {
                    txtMatKhauMoi.PasswordChar = '\0';
                    txtNhapLaiMatKhau.PasswordChar = '\0';
                }
                else
                {
                    txtMatKhauMoi.PasswordChar = '*';
                    txtNhapLaiMatKhau.PasswordChar = '*';
                }
            }
        }
        private string MaHoaMatKhau(string matKhau)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] data = Encoding.Unicode.GetBytes(matKhau);
                byte[] hash = sha256.ComputeHash(data);
                return BitConverter.ToString(hash).Replace("-", "");
            }
        }
        private bool CapNhatMatKhau(string taiKhoan, string matKhauMoi)
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["QLConn"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"UPDATE TaiKhoan
                       SET MatKhauHash = @MatKhauHash
                       WHERE TaiKhoan = @TaiKhoan";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@TaiKhoan", SqlDbType.NVarChar, 50).Value =
                        taiKhoan;
                    cmd.Parameters.Add("@MatKhauHash", SqlDbType.Char, 64).Value =
                        MaHoaMatKhau(matKhauMoi);
                    int ketQua = cmd.ExecuteNonQuery();
                    return ketQua > 0;
                }
            }
        }
        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            string taiKhoan = txtTaiKhoan.Text.Trim();
            string matKhauMoi = txtMatKhauMoi.Text;
            string nhapLaiMatKhau = txtNhapLaiMatKhau.Text;

            // Kiểm tra tài khoản
            if (taiKhoan == "")
            {
                MessageBox.Show("Vui lòng nhập tên tài khoản!");

                txtTaiKhoan.Focus();
                return;
            }

            // Kiểm tra mật khẩu mới
            if (matKhauMoi == "")
            {
                MessageBox.Show("Vui lòng nhập mật khẩu mới!");

                txtMatKhauMoi.Focus();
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
            if (matKhauMoi != nhapLaiMatKhau)
            {
                MessageBox.Show(
                    "Mật khẩu mới và nhập lại mật khẩu không trùng khớp!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtNhapLaiMatKhau.Clear();
                txtNhapLaiMatKhau.Focus();

                return;
            }

            // Kiểm tra độ dài mật khẩu
            if (matKhauMoi.Length < 6 || matKhauMoi.Length > 64)
            {
                MessageBox.Show(
                    "Mật khẩu phải có từ 6 đến 64 ký tự!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtMatKhauMoi.Focus();
                return;
            }

            try
            {
                bool ketQua = CapNhatMatKhau(taiKhoan, matKhauMoi);

                if (ketQua)
                {
                    MessageBox.Show(
                        "Đổi mật khẩu thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    this.Close();
                }
                else
                {
                    MessageBox.Show(
                        "Tài khoản không tồn tại!",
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
                    "Lỗi khi đổi mật khẩu: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
             this.Close();
        }

        private void QuenMatKhau_FormClosing(object sender, FormClosingEventArgs e)
        {
            {
                DialogResult result = MessageBox.Show("Bạn có chắc muốn thoát không?", "Quên mật khẩu", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)e.Cancel = true;
            
            }
        }
    }
}
