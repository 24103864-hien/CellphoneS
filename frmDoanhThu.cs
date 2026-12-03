using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CellphoneS
{
    public partial class frmDoanhThu : Form
    {
        public frmDoanhThu()
        {
            InitializeComponent();
            LoadNhanVien();

        }
        private void LoadNhanVien()
        {
            DataTable dt = HoaDonDAL.LoadNhanVien();

            DataRow dongMoi = dt.NewRow();
            dongMoi["MaTaiKhoan"] = 0;
            dongMoi["TaiKhoan"] = "Tất Cả";
            dt.Rows.InsertAt(dongMoi, 0);

            cboNhanVien.DataSource = dt;
            cboNhanVien.DisplayMember = "TaiKhoan";
            cboNhanVien.ValueMember = "MaTaiKhoan";
            cboNhanVien.SelectedIndex = 0;
        }
        private void btnThongKe_Click(object sender, EventArgs e)
        {
            DateTime tu = dtpTuNgay.Value.Date;
            DateTime den = dtpDenNgay.Value.Date;

            if (tu > den)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!");
                return;
            }

            int maNV = Convert.ToInt32(cboNhanVien.SelectedValue);

            DataTable dt;

            if (maNV == 0)
            {
                dt = HoaDonDAL.LayTatCaHoaDonTheoNgay(tu, den);
            }
            else
            {
                dt = HoaDonDAL.LayHoaDonTheoNhanVien(maNV, tu, den);
            }

            dgv1.DataSource = dt;
            // Tính tổng doanh thu
            decimal tongTien = dt.AsEnumerable()
                .Sum(r => r.Field<decimal>("Thành Tiền"));

            // Tính số hóa đơn (không đếm trùng MaHD)
            int soHoaDon = dt.AsEnumerable()
                .Select(r => r.Field<string>("Mã Hóa Đơn"))
                .Distinct()
                .Count();

            // Tính tổng số sản phẩm
            int soSanPham = dt.AsEnumerable()
                .Sum(r => r.Field<int>("Số Lượng"));

            // Hiển thị lên Label
            lblDoanhThu.Text = tongTien.ToString("N0") + " đ";
            lblHoaDon.Text = soHoaDon.ToString();
            lblSanPham.Text = soSanPham.ToString();

            dgv1.ClearSelection();
        }
        private void frmDoanhThu_Shown(object sender, EventArgs e)
        {
            dgv1.ClearSelection();// bỏ chọn dòng khi form hiển thị
        }

      
    }
}