using System;
using System.Collections.Generic;

namespace WebBanCaPhe.Data;

public partial class QuaTang
{
    public int MaQuaTang { get; set; }

    public string? TenQuaTang { get; set; }

    public int? SoLuongConLai { get; set; }

    public string? TrangThai { get; set; }

    public virtual ICollection<ChiTietQuaDoi> ChiTietQuaDois { get; set; } = new List<ChiTietQuaDoi>();
}
