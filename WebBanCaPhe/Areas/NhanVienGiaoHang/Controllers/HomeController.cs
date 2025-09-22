using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanCaPhe.Data;
using WebBanCaPhe.Areas.NhanVienGiaoHang.Models;
using System.Security.Claims;

namespace WebBanCaPhe.Areas.NhanVienGiaoHang.Controllers
{
    [Area("NhanVienGiaoHang")]
    [Authorize(Roles = "Nhân viên giao hàng")]
    public class HomeController : Controller
    {
        private readonly QlbanCaPheContext db;

        public HomeController(QlbanCaPheContext context)
        {
            db = context;
        }

        public async Task<IActionResult> Index()
        {
            // Lấy danh sách đơn hàng chưa giao
            var donHangChuaGiao = await db.DonHangs
                .Where(dh => dh.TinhTrangDh == "Chưa giao")
                .Include(dh => dh.MaKhachHangNavigation)
                .Include(dh => dh.ChiTietDonHangs)
                    .ThenInclude(ct => ct.MaSanPhamNavigation)
                .Include(dh => dh.HoaDons)
                    .ThenInclude(hd => hd.MaDiaChiGiaoHangNavigation)
                .OrderBy(dh => dh.NgayDatHang)
                .ToListAsync();

            var donHangGiaoHangVMs = donHangChuaGiao.Select(dh => new DonHangGiaoHangVM
            {
                MaDonHang = dh.MaDonHang,
                NgayDatHang = dh.NgayDatHang,
                TinhTrangDh = dh.TinhTrangDh,
                MaKhachHang = dh.MaKhachHang,
                TenKhachHang = dh.MaKhachHangNavigation?.TenNguoiDung,
                SoDienThoai = dh.MaKhachHangNavigation?.SoDienThoai,
                DiaChiGiaoHang = dh.HoaDons.FirstOrDefault()?.MaDiaChiGiaoHangNavigation?.DiaChi,
                TenNguoiNhan = dh.HoaDons.FirstOrDefault()?.MaDiaChiGiaoHangNavigation?.TenNguoiNhan,
                SoDienThoaiNguoiNhan = dh.HoaDons.FirstOrDefault()?.MaDiaChiGiaoHangNavigation?.SoDienThoai,
                ChiTietDonHangs = dh.ChiTietDonHangs.Select(ct => new ChiTietDonHangGiaoHangVM
                {
                    MaSanPham = ct.MaSanPham,
                    TenSanPham = ct.MaSanPhamNavigation?.TenSanPham,
                    SoLuong = ct.SoLuong,
                    DonGia = ct.MaSanPhamNavigation?.DonGia,
                    ThanhTien = (ct.SoLuong ?? 0) * (ct.MaSanPhamNavigation?.DonGia ?? 0),
                    ImageData = ct.MaSanPhamNavigation?.ImageData
                }).ToList(),
                TongTien = dh.ChiTietDonHangs.Sum(ct => (ct.SoLuong ?? 0) * (ct.MaSanPhamNavigation?.DonGia ?? 0))
            }).ToList();

            return View(donHangGiaoHangVMs);
        }

        [HttpGet]
        public async Task<IActionResult> ChiTietDonHang(int id)
        {
            var donHang = await db.DonHangs
                .Include(dh => dh.MaKhachHangNavigation)
                .Include(dh => dh.ChiTietDonHangs)
                    .ThenInclude(ct => ct.MaSanPhamNavigation)
                .Include(dh => dh.HoaDons)
                    .ThenInclude(hd => hd.MaDiaChiGiaoHangNavigation)
                .FirstOrDefaultAsync(dh => dh.MaDonHang == id);

            if (donHang == null)
            {
                return NotFound();
            }

            // Lấy thông tin hóa đơn mới nhất
            var hoaDon = donHang.HoaDons.OrderByDescending(h => h.NgayLap).ThenByDescending(h => h.MaHoaDon).FirstOrDefault();
            
            var donHangVM = new DonHangGiaoHangVM
            {
                MaDonHang = donHang.MaDonHang,
                NgayDatHang = donHang.NgayDatHang,
                TinhTrangDh = donHang.TinhTrangDh,
                MaKhachHang = donHang.MaKhachHang,
                TenKhachHang = donHang.MaKhachHangNavigation?.TenNguoiDung,
                SoDienThoai = donHang.MaKhachHangNavigation?.SoDienThoai,
                DiaChiGiaoHang = hoaDon?.MaDiaChiGiaoHangNavigation?.DiaChi,
                TenNguoiNhan = hoaDon?.MaDiaChiGiaoHangNavigation?.TenNguoiNhan,
                SoDienThoaiNguoiNhan = hoaDon?.MaDiaChiGiaoHangNavigation?.SoDienThoai,
                ChiTietDonHangs = donHang.ChiTietDonHangs.Select(ct => new ChiTietDonHangGiaoHangVM
                {
                    MaSanPham = ct.MaSanPham,
                    TenSanPham = ct.MaSanPhamNavigation?.TenSanPham,
                    SoLuong = ct.SoLuong,
                    DonGia = ct.MaSanPhamNavigation?.DonGia,
                    ThanhTien = (ct.SoLuong ?? 0) * (ct.MaSanPhamNavigation?.DonGia ?? 0),
                    ImageData = ct.MaSanPhamNavigation?.ImageData
                }).ToList(),
                // Lấy thông tin giá từ hóa đơn
                TienHang = (decimal)(hoaDon?.TienHang ?? 0),
                TienShip = (decimal)(hoaDon?.TienShip ?? 0),
                SoTienGiam = hoaDon != null ? (decimal)(hoaDon.TienHang ?? 0) + (decimal)(hoaDon.TienShip ?? 0) - (decimal)(hoaDon.TongTien ?? 0) : 0,
                TongTienSauGiam = (decimal)(hoaDon?.TongTien ?? 0),
                TongTien = (decimal)(hoaDon?.TongTien ?? 0) // Hiển thị tổng tiền cuối cùng
            };

            return View(donHangVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NhanGiaoHang(int id)
        {
            var donHang = await db.DonHangs.FindAsync(id);
            if (donHang == null)
            {
                return NotFound();
            }

            donHang.TinhTrangDh = "Đang giao";
            await db.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã nhận đơn hàng thành công!";
            return RedirectToAction("Index", "Home", new { area = "NhanVienGiaoHang" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HoanThanhGiaoHang(int id)
        {
            var donHang = await db.DonHangs.FindAsync(id);
            if (donHang == null)
            {
                return NotFound();
            }

            donHang.TinhTrangDh = "Đã giao";
            donHang.NgayGiaoHang = DateOnly.FromDateTime(DateTime.Now);
            await db.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã hoàn thành giao hàng!";
            return RedirectToAction("LichSuGiaoHang", "Home", new { area = "NhanVienGiaoHang" });
        }

        public async Task<IActionResult> LichSuGiaoHang(string? searchTerm, string? tinhTrang, string? tuNgay, string? denNgay, int? thang, int? nam)
        {
            // Debug: Log các tham số đầu vào
            System.Diagnostics.Debug.WriteLine($"SearchTerm: {searchTerm}, TinhTrang: {tinhTrang}, TuNgay: {tuNgay}, DenNgay: {denNgay}, Thang: {thang}, Nam: {nam}");
            
            var query = db.DonHangs
                .Where(dh => dh.TinhTrangDh == "Đã giao" || dh.TinhTrangDh == "Đang giao")
                .Include(dh => dh.MaKhachHangNavigation)
                .Include(dh => dh.ChiTietDonHangs)
                    .ThenInclude(ct => ct.MaSanPhamNavigation)
                .Include(dh => dh.HoaDons)
                    .ThenInclude(hd => hd.MaDiaChiGiaoHangNavigation)
                .AsQueryable();

            // Tìm kiếm theo tên khách hàng hoặc mã đơn hàng
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(dh => 
                    (dh.MaKhachHangNavigation != null && dh.MaKhachHangNavigation.TenNguoiDung != null && dh.MaKhachHangNavigation.TenNguoiDung.Contains(searchTerm)) ||
                    dh.MaDonHang.ToString().Contains(searchTerm));
            }

            // Lọc theo trạng thái
            if (!string.IsNullOrEmpty(tinhTrang))
            {
                query = query.Where(dh => dh.TinhTrangDh == tinhTrang);
            }

            // Lọc theo khoảng thời gian
            if (!string.IsNullOrEmpty(tuNgay) && DateOnly.TryParse(tuNgay, out var tuNgayParsed))
            {
                query = query.Where(dh => dh.NgayDatHang >= tuNgayParsed);
            }

            if (!string.IsNullOrEmpty(denNgay) && DateOnly.TryParse(denNgay, out var denNgayParsed))
            {
                query = query.Where(dh => dh.NgayDatHang <= denNgayParsed);
            }

            // Lọc theo tháng và năm
            if (thang.HasValue && nam.HasValue)
            {
                // Nếu chọn cả tháng và năm cụ thể
                var startOfMonth = new DateOnly(nam.Value, thang.Value, 1);
                var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);
                System.Diagnostics.Debug.WriteLine($"Lọc theo tháng {thang} năm {nam}: {startOfMonth} đến {endOfMonth}");
                query = query.Where(dh => dh.NgayDatHang >= startOfMonth && dh.NgayDatHang <= endOfMonth);
            }
            else if (nam.HasValue && !thang.HasValue)
            {
                // Nếu chỉ chọn năm (tất cả tháng của năm đó)
                var startOfYear = new DateOnly(nam.Value, 1, 1);
                var endOfYear = new DateOnly(nam.Value, 12, 31);
                System.Diagnostics.Debug.WriteLine($"Lọc theo năm {nam}: {startOfYear} đến {endOfYear}");
                query = query.Where(dh => dh.NgayDatHang >= startOfYear && dh.NgayDatHang <= endOfYear);
            }
            else if (thang.HasValue && !nam.HasValue)
            {
                // Nếu chỉ chọn tháng (tất cả năm)
                System.Diagnostics.Debug.WriteLine($"Lọc theo tháng {thang} (tất cả năm)");
                query = query.Where(dh => dh.NgayDatHang.HasValue && dh.NgayDatHang.Value.Month == thang.Value);
            }

            var donHangs = await query.OrderByDescending(dh => dh.NgayDatHang).ToListAsync();
            
            // Debug: Log số lượng đơn hàng tìm được
            System.Diagnostics.Debug.WriteLine($"Tìm thấy {donHangs.Count} đơn hàng");
            foreach (var dh in donHangs.Take(5)) // Chỉ log 5 đơn đầu tiên
            {
                System.Diagnostics.Debug.WriteLine($"Đơn hàng {dh.MaDonHang}: {dh.NgayDatHang}");
            }

            var lichSuVMs = donHangs.Select(dh => new LichSuGiaoHangVM
            {
                MaDonHang = dh.MaDonHang,
                NgayDatHang = dh.NgayDatHang,
                NgayGiaoHang = dh.NgayGiaoHang,
                TinhTrangDh = dh.TinhTrangDh,
                TenKhachHang = dh.MaKhachHangNavigation?.TenNguoiDung,
                DiaChiGiaoHang = dh.HoaDons.FirstOrDefault()?.MaDiaChiGiaoHangNavigation?.DiaChi,
                TongTien = dh.ChiTietDonHangs.Sum(ct => (ct.SoLuong ?? 0) * (ct.MaSanPhamNavigation?.DonGia ?? 0))
            }).ToList();

            ViewBag.SearchTerm = searchTerm;
            ViewBag.TinhTrang = tinhTrang;
            ViewBag.TuNgay = tuNgay;
            ViewBag.DenNgay = denNgay;
            ViewBag.Thang = thang;
            ViewBag.Nam = nam;

            return View(lichSuVMs);
        }
    }
}
