using CellphoneS;
using CellphoneS.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Baocaocuoiki
{
    public partial class DangNhap : Form
    {
        public DangNhap()
        {
            InitializeComponent();
            timerKhoa.Interval = 1000;
            timerKhoa.Tick += timerKhoa_Tick;
        }
        //thoát
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        //hiện mật khẩu
        private void checkBoxHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxHienMatKhau.Checked)
            {
                txtMatKhau.PasswordChar = '\0';
            }
            else
            {
                txtMatKhau.PasswordChar = '*';
            }
        }
        //hàm mã hoá
        private string MaHoaMatKhau(string matKhau)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] data = System.Text.Encoding.Unicode.GetBytes(matKhau);

                byte[] hash = sha256.ComputeHash(data);

                return BitConverter.ToString(hash).Replace("-", "");
            }
        }
        //check tài khoản ở SQL
        private string KiemTraDangNhap(string taiKhoan, string matKhau)
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["CellPhoneSConn"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"SELECT MaTaiKhoan, TaiKhoan, HoTen, ChucNang
               FROM TaiKhoan
               WHERE TaiKhoan = @TaiKhoan
               AND MatKhauHash = @MatKhauHash";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TaiKhoan", taiKhoan);

                    cmd.Parameters.AddWithValue(
                        "@MatKhauHash",
                        MaHoaMatKhau(matKhau)
                    );

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            PhienDangNhap.MaTaiKhoan = Convert.ToInt32(reader["MaTaiKhoan"]);
                            PhienDangNhap.TaiKhoan = reader["TaiKhoan"].ToString();
                            PhienDangNhap.HoTen = reader["HoTen"].ToString();
                            PhienDangNhap.ChucNang = reader["ChucNang"].ToString();

                            return PhienDangNhap.ChucNang;
                        }
                    }
                }
            }

            return null;
        }
        //kiểm tra thông tin đăng nhập

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string taiKhoan = txtTaiKhoan.Text.Trim();
            string matKhau = txtMatKhau.Text;

            // Kiểm tra dữ liệu nhập
            if (string.IsNullOrWhiteSpace(taiKhoan) ||
                string.IsNullOrWhiteSpace(matKhau))
            {
                lblThongBao.Text = "Vui lòng nhập đầy đủ thông tin!";
                lblThongBao.ForeColor = Color.Red;
                return;
            }

            try
            {
                string chucNang = KiemTraDangNhap(taiKhoan, matKhau);

                if (chucNang != null)
                {
                    soLanSai = 0;

                    //lblThongBao.ForeColor = Color.Green;
                    //lblThongBao.Text = "Đăng nhập thành công!";

                    //MessageBox.Show(
                    //    "Đăng nhập thành công!\nChức năng: " + chucNang,
                    //    "Thông báo",
                    //    MessageBoxButtons.OK,
                    //    MessageBoxIcon.Information
                    //);

                    Form formMo = null;

                    if (chucNang.Equals("admin", StringComparison.OrdinalIgnoreCase))
                    {
                        formMo = new FormAdmin(this);
                    }
                    else if (chucNang.Equals("nhân viên", StringComparison.OrdinalIgnoreCase))
                    {
                        formMo = new FormAdmin(this);
                    }
                    else if (chucNang.Equals("khách hàng", StringComparison.OrdinalIgnoreCase))
                    {
                        formMo = new FormTrangChu(this);
                    }
                    else
                    {
                        MessageBox.Show("Tài khoản chưa được phân quyền hợp lệ!");
                        return;
                    }

                    txtTaiKhoan.Text = "";
                    txtMatKhau.Text = "";

                    this.Hide();
                    formMo.Show();

                    // Ẩn Form đăng nhập
                    this.Hide();

                    // Mở Form theo quyền tài khoản
                    formMo.Show();
                }
                else
                {
                    soLanSai++;

                    lblThongBao.ForeColor = Color.Red;

                    if (soLanSai >= 3)
                    {
                        thoiGianConLai = 30;

                        btnDangNhap.Enabled = false;
                        txtTaiKhoan.Enabled = false;
                        txtMatKhau.Enabled = false;

                        lblThongBao.Text =
                            "Bạn đã nhập sai 3 lần! Vui lòng chờ 30 giây.";

                        timerKhoa.Start();
                    }
                    else
                    {
                        lblThongBao.Text =
                            "Sai tài khoản hoặc mật khẩu! Còn "
                            + (3 - soLanSai)
                            + " lần thử.";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi đăng nhập: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private int soLanSai = 0;
        private int thoiGianConLai = 30;
        private Timer timerKhoa = new Timer();
        //label của thời gian khoá
        private void timerKhoa_Tick(object sender, EventArgs e)
        {
            thoiGianConLai--;

            lblThongBao.Text = "Bạn cần chờ "
                               + thoiGianConLai
                               + " giây để đăng nhập lại!";

            if (thoiGianConLai <= 0)
            {
                timerKhoa.Stop();

                // Mở khóa đăng nhập
                btnDangNhap.Enabled = true;
                txtTaiKhoan.Enabled = true;
                txtMatKhau.Enabled = true;

                // Đặt lại số lần sai
                soLanSai = 0;

                lblThongBao.Text = "Bạn có thể đăng nhập lại!";
            }
        }
        //kết nối sang đăng kí
        private void btnDangKy_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (DangKy frm = new DangKy())
            {
                frm.ShowDialog();
            }

            this.Show();
        }

        private void btnQuenMatKhau_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (QuenMatKhau frm = new QuenMatKhau())
            {
                frm.ShowDialog();
            }

            this.Show();
        }

        private void DangNhap_FormClosing(object sender, FormClosingEventArgs e)
        {
              DialogResult result = MessageBox.Show("Bạn có chắc muốn thoát không?", "Đăng nhập", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)e.Cancel = true;
        }
    }
}
