using System;
using System.Collections.Generic;

namespace WebBanCaPhe.Data;

public partial class SanPham
{
    public int MaSanPham { get; set; }

    public string? TenSanPham { get; set; }

    public string? DonVi { get; set; }

    public int? DonGia { get; set; }

    public int? MaDanhMuc { get; set; }

    public byte[]? ImageData { get; set; }

    public string? MoTaNgan { get; set; }

    public string? MoTaChiTiet { get; set; }

    public double? DanhGia { get; set; }

    public int? SoLuongTon { get; set; }

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual DanhMuc? MaDanhMucNavigation { get; set; }
}
