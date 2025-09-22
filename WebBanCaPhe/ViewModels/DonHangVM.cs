namespace WebBanCaPhe.ViewModels
{
    public class ChiTietDonHangVM
    {
        public int maDonHang { get; set; }

        public int maSanPham { get; set; }

        public int soLuong { get; set; }
    }

    public class DonHangVM
    { 
        public int MaDonHang { get; set; }

        public DateOnly NgayDatHang { get; set; }

        public DateOnly NgayHuy { get; set; }

        public string tinhTrangDH { get; set; }

        public int MaKhachHang { get; set; }
    }
}
