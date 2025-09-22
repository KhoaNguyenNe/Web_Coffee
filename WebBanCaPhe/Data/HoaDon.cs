using System;
using System.Collections.Generic;

namespace WebBanCaPhe.Data;

public partial class HoaDon
{
    public int MaHoaDon { get; set; }

    public int? MaDonHang { get; set; }

    public double? TienHang { get; set; }

    public int? MaPgg { get; set; }

    public double? TongTien { get; set; }

    public DateOnly? NgayLap { get; set; }

    public bool? TrangThaiTt { get; set; }

    public int? MaDiaChiGiaoHang { get; set; }

    public double? TienShip { get; set; }

    public virtual DiaChiGiaoHang? MaDiaChiGiaoHangNavigation { get; set; }

    public virtual DonHang? MaDonHangNavigation { get; set; }

    public virtual PhieuGiamGium? MaPggNavigation { get; set; }
}
