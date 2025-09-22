using System;
using System.Collections.Generic;

namespace WebBanCaPhe.Data;

public partial class DiaChiGiaoHang
{
    public int MaDiaChi { get; set; }

    public int MaNguoiDung { get; set; }

    public string? TenNguoiNhan { get; set; }

    public string? SoDienThoai { get; set; }

    public string? DiaChi { get; set; }

    public int? MaThanhPho { get; set; }

    public bool? IsDaXoa { get; set; }

    public virtual ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();

    public virtual TaiKhoan MaNguoiDungNavigation { get; set; } = null!;

    public virtual ThanhPho? MaThanhPhoNavigation { get; set; }
}
