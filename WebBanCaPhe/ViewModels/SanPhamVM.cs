using System.Reflection.Metadata;

namespace WebBanCaPhe.ViewModels
{
    public class SanPhamVM
    {
        public int maSP { get; set; }
        public string tenSP { get; set; }

        public string donVi { get; set; }

        public float donGia { get; set; }

        public string tenDanhMucChuaSP { get; set; }

        public float danhGia { get; set; }

        public byte[]? imageData { get; set; }
    }

    public class ChiTietSanPhamVM
    {
        public SanPhamVM sanPham { get; set; }

        public string moTaNgan { get; set; }

        public string moTaChiTiet { get; set; }

        public int soLuongTon { get; set; }

        public List<SanPhamVM> sanPhamCungDanhMuc { get; set; }
    }

}
