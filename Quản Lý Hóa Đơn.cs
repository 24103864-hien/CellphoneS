using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CellphoneS
{
    public partial class Quản_Lý_Đơn_Hàng : Form
    {
        public Quản_Lý_Đơn_Hàng()
        {
            InitializeComponent();
            dgv.DataSource = HoaDonDAL.LayTatCa();

        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {

            var dt = dgv.DataSource as DataTable;// Lấy dữ liệu từ DataGridView và ép kiểu về DataTable
            if (dt == null) return;

            string raw = txtTimKiem.Text.Trim();  // Lấy giá trị tìm kiếm từ TextBox và loại bỏ khoảng trắng đầu và cuối
            if (string.IsNullOrEmpty(raw))
            {
                dt.DefaultView.RowFilter = string.Empty;// Nếu giá trị tìm kiếm rỗng, hiển thị tất cả các hóa đơn
                return;
            }

            string k = txtTimKiem.Text.Trim();
            dt.DefaultView.RowFilter =// Lọc dữ liệu trong DataTable dựa trên các cột Mã Hóa Đơn
                                      // , Khách Hàng, SDT và Sản Phẩm có chứa từ khóa tìm kiếm
                $"[Mã Hóa Đơn] LIKE '%{k}%' OR " +
                $"[Khách Hàng] LIKE '%{k}%' OR " +
                $"[SDT] LIKE '%{k}%' OR " +
                $"[Sản Phẩm] LIKE '%{k}%'";
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // Xóa ô tìm kiếm (làm trước để không kích hoạt lọc trên dữ liệu cũ)
            txtTimKiem.Clear();

            // Đặt lại combobox lọc về "Tất Cả"
            cboLoc.SelectedIndex = cboLoc.FindStringExact("Tất Cả");

            // Nạp lại dữ liệu mới từ database
            dgv.DataSource = HoaDonDAL.LayTatCa();

            // Xóa phần chi tiết bên dưới
            txtMaHoaDon.Clear();
            txtKhachHang.Clear();
            txtSDT.Clear();
            txtTrangThai.Clear();
            dptNgayLap.Value = DateTime.Now;
            dgvChiTiet.DataSource = null;

            // Bỏ chọn dòng
            dgv.ClearSelection();

        }

        private void Quản_Lý_Đơn_Hàng_Shown(object sender, EventArgs e)
        {
            dgv.ClearSelection();// bỏ chọn dòng khi form hiển thị
        }

        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {

            DataTable dt = dgv.DataSource as DataTable;// Lấy dữ liệu từ DataGridView và ép kiểu về DataTable

            if (dt == null) return;

            string trangThai = cboLoc.Text;

            if (trangThai == "Tất Cả")
            {
                dt.DefaultView.RowFilter = "";// Hiển thị tất cả các hóa đơn
            }
            else
            {
                dt.DefaultView.RowFilter =
                    $"[Trạng Thái] = '{trangThai.Replace("'", "''")}'";// Lọc dữ liệu theo trạng thái được chọn trong ComboBox
            }

            dgv.ClearSelection();
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null || dgv.CurrentRow.Index < 0)// Kiểm tra xem có dòng nào được chọn hay không
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xác nhận!");
                return;
            }
            string maHD = dgv.CurrentRow.Cells["Mã Hóa Đơn"].Value.ToString();// Lấy mã hóa đơn từ dòng hiện tại trong DataGridView

            string trangThai = dgv.CurrentRow.Cells["Trạng Thái"].Value.ToString();

            if (trangThai == "Hoàn thành")
            {
                MessageBox.Show("Hóa đơn đã hoàn thành!");
                return;
            }
         

            bool ketQua = HoaDonDAL.XacNhanHoaDon(maHD);// Gọi phương thức XacNhanHoaDon trong lớp HoaDonDAL để xác nhận hóa đơn

            if (ketQua)
            {
                MessageBox.Show("Xác nhận hóa đơn thành công!");

                dgv.DataSource = HoaDonDAL.LayTatCa();// Cập nhật lại dữ liệu trong DataGridView sau khi xác nhận hóa đơn

                cboLoc_SelectedIndexChanged(null, null);// Gọi lại sự kiện SelectedIndexChanged của ComboBox để áp dụng bộ lọc hiện tại

                txtMaHoaDon.Clear();
                txtKhachHang.Clear();
                txtSDT.Clear();
                txtTrangThai.Clear();
                dptNgayLap.Value = DateTime.Now;
                dgvChiTiet.DataSource = null;
                dgv.ClearSelection();
             
            }
            else
            {
                MessageBox.Show("Không thể xác nhận hóa đơn!");
            }
        }

      
        public void TaiLaiDanhSach()
        {
            dgv.DataSource = HoaDonDAL.LayTatCa();// Cập nhật lại dữ liệu trong DataGridView bằng cách gọi phương thức LayTatCa trong lớp HoaDonDAL

            cboLoc_SelectedIndexChanged(null, null);// Gọi lại sự kiện SelectedIndexChanged của ComboBox để áp dụng bộ lọc hiện tại

            dgv.ClearSelection();
        }

        private void dgv_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgv.Rows[e.RowIndex];

            string maHD = row.Cells["Mã Hóa Đơn"].Value.ToString();

            txtMaHoaDon.Text = maHD;
            txtKhachHang.Text = row.Cells["Khách Hàng"].Value.ToString();
            txtSDT.Text = row.Cells["SDT"].Value.ToString();
            txtTrangThai.Text = row.Cells["Trạng Thái"].Value.ToString();
            dptNgayLap.Value = Convert.ToDateTime(row.Cells["Ngày Lập"].Value);

            DataTable dt = HoaDonDAL.LayChiTietTheoMaHD(maHD);
            dgvChiTiet.DataSource = dt;
            decimal tongTien = 0;

            foreach (DataRow r in dt.Rows)
            {
                tongTien += Convert.ToDecimal(r["Thành Tiền"]);
            }

            lblTong.Text = "Tổng tiền: " +
                tongTien.ToString("N0") + " VNĐ";
        }
    }
}