using WebBanCaPhe.Data;

namespace WebBanCaPhe.ViewModels
{
    public class PhieuGiamGiaVM
    {
        public int MaPgg { get; set; }

        public string TenPgg { get; set; }

        public DateTime? NgayBatDau { get; set; }

        public DateTime? NgayHetHan { get; set; }

        public int SoLuong { get; set; }

        public double DonToiThieu { get; set; }

        public double GiamToiDa { get; set; }

        public double MucGiam { get; set; }

        public string kieuGiam { get; set; }
    }
}
