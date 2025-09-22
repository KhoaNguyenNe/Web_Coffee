using System;
using System.Collections.Generic;

namespace WebBanCaPhe.Data;

public partial class KieuGiam
{
    public int MaKieuGiam { get; set; }

    public string? TenKieuGiam { get; set; }

    public virtual ICollection<PhieuGiamGium> PhieuGiamGia { get; set; } = new List<PhieuGiamGium>();
}
