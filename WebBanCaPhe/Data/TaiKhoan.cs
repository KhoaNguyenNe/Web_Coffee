using System;
using System.Collections.Generic;

namespace WebBanCaPhe.Data;

public partial class TaiKhoan
{
    public int MaNguoiDung { get; set; }

    public string? TenNguoiDung { get; set; }

    public string? MatKhau { get; set; }

    public string? SoDienThoai { get; set; }

    public int? MaVaiTro { get; set; }

    public string? Email { get; set; }

    public string? RandomKey { get; set; }

    public bool? HieuLuc { get; set; }

    public byte[]? Avartar { get; set; }

    public virtual ICollection<DiaChiGiaoHang> DiaChiGiaoHangs { get; set; } = new List<DiaChiGiaoHang>();

    public virtual ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();

    public virtual VaiTro? MaVaiTroNavigation { get; set; }
}
