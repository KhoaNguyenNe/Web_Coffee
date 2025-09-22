using System;
using System.Collections.Generic;

namespace WebBanCaPhe.Data;

public partial class KhachHangThanThiet
{
    public int MaKhtt { get; set; }

    public int? DiemTichLuy { get; set; }

    public virtual ICollection<ChiTietQuaDoi> ChiTietQuaDois { get; set; } = new List<ChiTietQuaDoi>();

    public virtual TaiKhoan MaKhttNavigation { get; set; } = null!;
}
