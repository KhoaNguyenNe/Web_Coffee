using System;
using System.Collections.Generic;

namespace WebBanCaPhe.Data;

public partial class ChiTietDonHang
{
    public int MaDonHang { get; set; }

    public int MaSanPham { get; set; }

    public int? SoLuong { get; set; }

    public virtual DonHang MaDonHangNavigation { get; set; } = null!;

    public virtual SanPham MaSanPhamNavigation { get; set; } = null!;
}
