using System;
using System.Collections.Generic;

namespace WebBanCaPhe.Areas.Admin.Models
{
    public class DonHangAdminVM
    {
        public int MaDonHang { get; set; }
        public DateOnly? NgayDatHang { get; set; }
        public DateOnly? NgayGiaoHang { get; set; }
        public DateOnly? NgayHuy { get; set; }
        public string? TinhTrangDh { get; set; }

        public int? MaKhachHang { get; set; }
        public string? TenKhachHang { get; set; }
        public string? Email { get; set; }

        public double? TongTien { get; set; }
        public bool? TrangThaiThanhToan { get; set; }
    }

    public class DonHangChiTietAdminVM
    {
        public int MaSanPham { get; set; }
        public string? TenSanPham { get; set; }
        public int? SoLuong { get; set; }
        public double? DonGia { get; set; }
    }
}


