
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CellphoneS
{
    public partial class frmGiohang : Form
    {
        // Danh sách sản phẩm trong giỏ hàng
        BindingList<ChiTietGioHang> gioHang = GioHang.DanhSach;

        public frmGiohang()
        {
            InitializeComponent();

            // Hiển thị danh sách sản phẩm
            dgvGioHang.DataSource = gioHang;
            CapNhatTongTien();
        }

        
        public void ThemSanPham(int maSP, string tenSP, decimal donGia)
        {
            ChiTietGioHang timThay = null;

            foreach (ChiTietGioHang item in gioHang)
            {
                if (item.MaSP == maSP)
                {
                    timThay = item;
                    break;
                }
            }

            if (timThay != null)
            {
                timThay.SoLuong++;
                gioHang.ResetBindings();
            }
            else
            {
                ChiTietGioHang sp = new ChiTietGioHang();

                sp.MaSP = maSP;
                sp.TenSP = tenSP;
                sp.DonGia = donGia;
                sp.SoLuong = 1;

                gioHang.Add(sp);
            }

            CapNhatTongTien();
        }

        // Sửa số lượng sản phẩm
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần sửa!");
                return;
            }

            ChiTietGioHang sp = dgvGioHang.CurrentRow.DataBoundItem as ChiTietGioHang;

            if (sp == null) return;

            // Tạo hộp thoại nhập số lượng
            Form formNhap = new Form();
            formNhap.Text = "Sửa số lượng";
            formNhap.Size = new Size(300, 150);
            formNhap.StartPosition = FormStartPosition.CenterParent;

            Label lbl = new Label();
            lbl.Text = "Nhập số lượng mới:";
            lbl.Location = new Point(15, 15);
            lbl.AutoSize = true;

            NumericUpDown num = new NumericUpDown();
            num.Location = new Point(15, 45);
            num.Minimum = 1;
            num.Maximum = 100;
            num.Value = sp.SoLuong;

            Button btnOK = new Button();
            btnOK.Text = "Đồng ý";
            btnOK.Location = new Point(15, 80);
            btnOK.DialogResult = DialogResult.OK;

            formNhap.Controls.Add(lbl);
            formNhap.Controls.Add(num);
            formNhap.Controls.Add(btnOK);
            formNhap.AcceptButton = btnOK;

            if (formNhap.ShowDialog() == DialogResult.OK)
            {
                sp.SoLuong = (int)num.Value;
                gioHang.ResetBindings();
                CapNhatTongTien();
            }
        }

        // Xóa sản phẩm
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!");
                return;
            }

            int index = dgvGioHang.CurrentRow.Index;

            DialogResult ketQua = MessageBox.Show(
                "Bạn có muốn xóa sản phẩm này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo);

            if (ketQua == DialogResult.Yes)
            {
                gioHang.RemoveAt(index);

                CapNhatTongTien();
            }
        }

        // Tính tổng tiền
        private void CapNhatTongTien()
        {
            decimal tongTien = 0;

            foreach (ChiTietGioHang sp in gioHang)
            {
                tongTien += sp.DonGia * sp.SoLuong;
            }

            lblTongTien.Text = tongTien.ToString("N0") + " đ";
        }

        // Đặt hàng
        private void btnDatHang_Click(object sender, EventArgs e)
        {
            if (gioHang.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!");
                return;
            }

            string hoTen = txtHoTen.Text.Trim();
            string sdt = txtSoDienThoai.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();

            if (hoTen == "" || sdt == "" || diaChi == "")
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ thông tin nhận hàng!");
                return;
            }

            decimal tongTien = 0;

            foreach (ChiTietGioHang sp in gioHang)
            {
                tongTien += sp.DonGia * sp.SoLuong;
            }

            DialogResult ketQua = MessageBox.Show(
                "Họ tên: " + hoTen +
                "\nSố điện thoại: " + sdt +
                "\nĐịa chỉ: " + diaChi +
                "\nTổng tiền: " + tongTien.ToString("N0") + " đ" +
                "\n\nBạn có chắc chắn muốn đặt hàng không?",
                "Xác nhận đặt hàng",
                MessageBoxButtons.YesNo);

            if (ketQua == DialogResult.Yes)
            {
                MessageBox.Show("Thanh toán thành công!");

                // Xóa giỏ hàng sau khi đặt
                gioHang.Clear();

                txtHoTen.Clear();
                txtSoDienThoai.Clear();
                txtDiaChi.Clear();

                CapNhatTongTien();
            }
        }

        // Quay lại
        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
