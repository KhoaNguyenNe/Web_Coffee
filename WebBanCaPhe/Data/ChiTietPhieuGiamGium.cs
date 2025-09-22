using System;
using System.Collections.Generic;

namespace WebBanCaPhe.Data;

public partial class ChiTietPhieuGiamGium
{
    public int MaKhachHang { get; set; }

    public int MaPgg { get; set; }

    public int? SoLuong { get; set; }

    public DateOnly? NgayNhan { get; set; }

    public virtual TaiKhoan MaKhachHangNavigation { get; set; } = null!;

    public virtual PhieuGiamGium MaPggNavigation { get; set; } = null!;
}
