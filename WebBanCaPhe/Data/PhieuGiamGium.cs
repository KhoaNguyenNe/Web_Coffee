using System;
using System.Collections.Generic;

namespace WebBanCaPhe.Data;

public partial class PhieuGiamGium
{
    public int MaPgg { get; set; }

    public string? TenPgg { get; set; }

    public DateOnly? NgayBatDau { get; set; }

    public DateOnly? NgayHetHan { get; set; }

    public int? MaKieuGiam { get; set; }

    public int? SoLuong { get; set; }

    public double? DonToiThieu { get; set; }

    public double? GiamToiDa { get; set; }

    public double? MucGiam { get; set; }

    public virtual ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();

    public virtual KieuGiam? MaKieuGiamNavigation { get; set; }
}
