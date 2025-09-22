using System;
using System.Collections.Generic;

namespace WebBanCaPhe.Data;

public partial class DonHang
{
    public int MaDonHang { get; set; }

    public DateOnly? NgayDatHang { get; set; }

    public DateOnly? NgayHuy { get; set; }

    public int? MaKhachHang { get; set; }

    public string? TinhTrangDh { get; set; }

    public DateOnly? NgayGiaoHang { get; set; }

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();

    public virtual TaiKhoan? MaKhachHangNavigation { get; set; }
}
