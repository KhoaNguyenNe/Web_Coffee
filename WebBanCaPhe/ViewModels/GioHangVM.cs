namespace WebBanCaPhe.ViewModels
{
    public class GioHangVM
    {
        public int maSanPham { get; set; }
        public string tenSanPham { get; set; }
        public float donGia { get; set; }
        public int soLuong { get; set; }
        public int soLuongTon { get; set; } 
        public byte[]? imageData { get; set; }
        public float thanhTien => soLuong * donGia;
        public int soLuongToiDa => Math.Min(soLuongTon, 10); // Tối đa 10 hoặc số lượng tồn
    }
}
