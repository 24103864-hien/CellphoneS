
namespace CellphoneS
{
    public class ChiTietGioHang
    {
        public int MaSP { get; set; }

        public string TenSP { get; set; }

        public decimal DonGia { get; set; }

        public int SoLuong { get; set; }

        public decimal ThanhTien
        {
            get
            {
                return DonGia * SoLuong;
            }
        }
    }
}
