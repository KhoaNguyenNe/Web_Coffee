using System.ComponentModel.DataAnnotations;

namespace WebBanCaPhe.Areas.Admin.Models
{
    public class BaoCaoDoanhSoVM
    {
        [Display(Name = "Tổng doanh thu")]
        public decimal TongDoanhThu { get; set; }

        [Display(Name = "Số đơn hàng")]
        public int SoDonHang { get; set; }

        [Display(Name = "Số sản phẩm đã bán")]
        public int SoSanPhamDaBan { get; set; }

        [Display(Name = "Doanh thu hôm nay")]
        public decimal DoanhThuHomNay { get; set; }

        [Display(Name = "Doanh thu tháng này")]
        public decimal DoanhThuThangNay { get; set; }

        [Display(Name = "Doanh thu năm nay")]
        public decimal DoanhThuNamNay { get; set; }

        public List<SanPhamBanChayVM> SanPhamBanChay { get; set; } = new List<SanPhamBanChayVM>();
    }

    public class SanPhamBanChayVM
    {
        [Display(Name = "Mã sản phẩm")]
        public int MaSanPham { get; set; }

        [Display(Name = "Tên sản phẩm")]
        public string TenSanPham { get; set; } = string.Empty;

        [Display(Name = "Số lượng đã bán")]
        public int SoLuongDaBan { get; set; }

        [Display(Name = "Doanh thu")]
        public decimal DoanhThu { get; set; }

        [Display(Name = "Đơn giá")]
        public decimal DonGia { get; set; }

        [Display(Name = "Đánh giá")]
        public double? DanhGia { get; set; }
    }
}
