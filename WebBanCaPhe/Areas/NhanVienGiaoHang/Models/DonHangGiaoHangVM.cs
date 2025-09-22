using WebBanCaPhe.Data;

namespace WebBanCaPhe.Areas.NhanVienGiaoHang.Models
{
    public class DonHangGiaoHangVM
    {
        public int MaDonHang { get; set; }
        public DateOnly? NgayDatHang { get; set; }
        public string? TinhTrangDh { get; set; }
        public int? MaKhachHang { get; set; }
        public string? TenKhachHang { get; set; }
        public string? SoDienThoai { get; set; }
        public string? DiaChiGiaoHang { get; set; }
        public string? TenNguoiNhan { get; set; }
        public string? SoDienThoaiNguoiNhan { get; set; }
        public List<ChiTietDonHangGiaoHangVM> ChiTietDonHangs { get; set; } = new List<ChiTietDonHangGiaoHangVM>();
        public decimal TongTien { get; set; }
        public decimal TienHang { get; set; }
        public decimal TienShip { get; set; }
        public decimal SoTienGiam { get; set; }
        public decimal TongTienSauGiam { get; set; }
    }

    public class ChiTietDonHangGiaoHangVM
    {
        public int MaSanPham { get; set; }
        public string? TenSanPham { get; set; }
        public int? SoLuong { get; set; }
        public int? DonGia { get; set; }
        public decimal ThanhTien { get; set; }
        public byte[]? ImageData { get; set; }
    }

    public class LichSuGiaoHangVM
    {
        public int MaDonHang { get; set; }
        public DateOnly? NgayDatHang { get; set; }
        public DateOnly? NgayGiaoHang { get; set; }
        public string? TinhTrangDh { get; set; }
        public string? TenKhachHang { get; set; }
        public string? DiaChiGiaoHang { get; set; }
        public decimal TongTien { get; set; }
    }
}
