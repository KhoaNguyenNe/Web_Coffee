using System;
using System.Collections.Generic;

namespace WebBanCaPhe.Data;

public partial class ChiTietQuaDoi
{
    public int MaKhtt { get; set; }

    public int MaQuaTang { get; set; }

    public DateOnly NgayDoi { get; set; }

    public int? SoLuong { get; set; }

    public virtual KhachHangThanThiet MaKhttNavigation { get; set; } = null!;

    public virtual QuaTang MaQuaTangNavigation { get; set; } = null!;
}
