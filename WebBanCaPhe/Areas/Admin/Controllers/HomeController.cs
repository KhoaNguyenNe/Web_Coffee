using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanCaPhe.Areas.Admin.Models;
using WebBanCaPhe.Data;

namespace WebBanCaPhe.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Quản trị viên")]
    public class HomeController : Controller
    {
        private readonly QlbanCaPheContext db;

        public HomeController(QlbanCaPheContext context)
        {
            db = context;
        }

        public async Task<IActionResult> Index()
        {
            var baoCao = await GetBaoCaoDoanhSo();
            return View(baoCao);
        }

        private async Task<BaoCaoDoanhSoVM> GetBaoCaoDoanhSo()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var startOfMonth = new DateOnly(DateTime.Today.Year, DateTime.Today.Month, 1);
            var startOfYear = new DateOnly(DateTime.Today.Year, 1, 1);

            // Lấy tất cả hóa đơn đã thanh toán
            var hoaDons = await db.HoaDons
                .Where(h => h.TrangThaiTt == true)
                .ToListAsync();

            // Tính tổng doanh thu
            var tongDoanhThu = hoaDons.Sum(h => h.TongTien ?? 0);

            // Tính doanh thu hôm nay
            var doanhThuHomNay = hoaDons
                .Where(h => h.NgayLap == today)
                .Sum(h => h.TongTien ?? 0);

            // Tính doanh thu tháng này
            var doanhThuThangNay = hoaDons
                .Where(h => h.NgayLap >= startOfMonth)
                .Sum(h => h.TongTien ?? 0);

            // Tính doanh thu năm nay
            var doanhThuNamNay = hoaDons
                .Where(h => h.NgayLap >= startOfYear)
                .Sum(h => h.TongTien ?? 0);

            // Đếm số đơn hàng
            var soDonHang = hoaDons.Count;

            // Lấy danh sách mã đơn hàng đã thanh toán
            var maDonHangs = hoaDons.Select(h => h.MaDonHang).ToList();

            // Lấy chi tiết đơn hàng để tính số sản phẩm đã bán
            var chiTietDonHangs = await db.ChiTietDonHangs
                .Include(c => c.MaSanPhamNavigation)
                .Where(c => maDonHangs.Contains(c.MaDonHang))
                .ToListAsync();

            var soSanPhamDaBan = chiTietDonHangs.Sum(c => c.SoLuong ?? 0);

            // Lấy 5 sản phẩm bán chạy nhất
            var sanPhamBanChay = chiTietDonHangs
                .GroupBy(c => c.MaSanPham)
                .Select(g => new
                {
                    MaSanPham = g.Key,
                    SoLuongDaBan = g.Sum(x => x.SoLuong ?? 0),
                    DoanhThu = g.Sum(x => (x.SoLuong ?? 0) * (x.MaSanPhamNavigation?.DonGia ?? 0))
                })
                .OrderByDescending(x => x.SoLuongDaBan)
                .Take(5)
                .ToList();

            var sanPhamBanChayVM = new List<SanPhamBanChayVM>();
            foreach (var item in sanPhamBanChay)
            {
                var sanPham = await db.SanPhams.FindAsync(item.MaSanPham);
                if (sanPham != null)
                {
                    sanPhamBanChayVM.Add(new SanPhamBanChayVM
                    {
                        MaSanPham = sanPham.MaSanPham,
                        TenSanPham = sanPham.TenSanPham ?? "",
                        SoLuongDaBan = item.SoLuongDaBan,
                        DoanhThu = item.DoanhThu,
                        DonGia = sanPham.DonGia ?? 0,
                        DanhGia = sanPham.DanhGia
                    });
                }
            }

            return new BaoCaoDoanhSoVM
            {
                TongDoanhThu = (decimal)tongDoanhThu,
                SoDonHang = soDonHang,
                SoSanPhamDaBan = soSanPhamDaBan,
                DoanhThuHomNay = (decimal)doanhThuHomNay,
                DoanhThuThangNay = (decimal)doanhThuThangNay,
                DoanhThuNamNay = (decimal)doanhThuNamNay,
                SanPhamBanChay = sanPhamBanChayVM
            };
        }
    }
}
