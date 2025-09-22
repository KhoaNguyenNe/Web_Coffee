using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanCaPhe.Areas.Admin.Models;
using WebBanCaPhe.Data;

namespace WebBanCaPhe.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Quản trị viên")]
    public class DonHangController : Controller
    {
        private readonly QlbanCaPheContext db;

        public DonHangController(QlbanCaPheContext context)
        {
            db = context;
        }

        // GET: Admin/DonHang
        public async Task<IActionResult> Index(string? tuKhoa, DateTime? tuNgay, DateTime? denNgay, bool? daThanhToan, string? tinhTrang)
        {
            var query = db.DonHangs
                .Include(d => d.HoaDons)
                .Include(d => d.MaKhachHangNavigation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                query = query.Where(d => (d.MaKhachHangNavigation != null &&
                                          (d.MaKhachHangNavigation.Email != null && d.MaKhachHangNavigation.Email.Contains(tuKhoa)) ||
                                          (d.MaKhachHangNavigation.TenNguoiDung != null && d.MaKhachHangNavigation.TenNguoiDung.Contains(tuKhoa)))
                                          || d.MaDonHang.ToString().Contains(tuKhoa));
            }

            if (tuNgay.HasValue)
            {
                var from = DateOnly.FromDateTime(tuNgay.Value.Date);
                query = query.Where(d => d.NgayDatHang >= from);
            }

            if (denNgay.HasValue)
            {
                var to = DateOnly.FromDateTime(denNgay.Value.Date);
                query = query.Where(d => d.NgayDatHang <= to);
            }

            if (!string.IsNullOrWhiteSpace(tinhTrang))
            {
                query = query.Where(d => d.TinhTrangDh != null && d.TinhTrangDh.Contains(tinhTrang));
            }

            if (daThanhToan.HasValue)
            {
                query = query.Where(d => d.HoaDons.Any(h => h.TrangThaiTt == daThanhToan.Value));
            }

            var list = await query
                .OrderByDescending(x => x.NgayDatHang)
                .Select(d => new DonHangAdminVM
                {
                    MaDonHang = d.MaDonHang,
                    NgayDatHang = d.NgayDatHang,
                    NgayGiaoHang = d.NgayGiaoHang,
                    NgayHuy = d.NgayHuy,
                    TinhTrangDh = d.TinhTrangDh,
                    MaKhachHang = d.MaKhachHang,
                    TenKhachHang = d.MaKhachHangNavigation != null ? d.MaKhachHangNavigation.TenNguoiDung : null,
                    Email = d.MaKhachHangNavigation != null ? d.MaKhachHangNavigation.Email : null,
                    TongTien = d.HoaDons.OrderByDescending(h => h.NgayLap).ThenByDescending(h => h.MaHoaDon).Select(h => h.TongTien).FirstOrDefault(),
                    TrangThaiThanhToan = d.HoaDons.OrderByDescending(h => h.NgayLap).ThenByDescending(h => h.MaHoaDon).Select(h => h.TrangThaiTt).FirstOrDefault()
                })
                .ToListAsync();

            ViewBag.SearchParams = new { tuKhoa, tuNgay = tuNgay?.ToString("yyyy-MM-dd"), denNgay = denNgay?.ToString("yyyy-MM-dd"), daThanhToan, tinhTrang };
            return View(list);
        }

        // GET: Admin/DonHang/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var donHang = await db.DonHangs
                .Include(d => d.MaKhachHangNavigation)
                .Include(d => d.HoaDons)
                .Include(d => d.ChiTietDonHangs).ThenInclude(ct => ct.MaSanPhamNavigation)
                .FirstOrDefaultAsync(m => m.MaDonHang == id);

            if (donHang == null)
            {
                return NotFound();
            }

            var viewModel = new DonHangAdminVM
            {
                MaDonHang = donHang.MaDonHang,
                NgayDatHang = donHang.NgayDatHang,
                NgayGiaoHang = donHang.NgayGiaoHang,
                NgayHuy = donHang.NgayHuy,
                TinhTrangDh = donHang.TinhTrangDh,
                MaKhachHang = donHang.MaKhachHang,
                TenKhachHang = donHang.MaKhachHangNavigation != null ? donHang.MaKhachHangNavigation.TenNguoiDung : null,
                Email = donHang.MaKhachHangNavigation != null ? donHang.MaKhachHangNavigation.Email : null,
                TongTien = donHang.HoaDons.OrderByDescending(h => h.NgayLap).ThenByDescending(h => h.MaHoaDon).Select(h => h.TongTien).FirstOrDefault(),
                TrangThaiThanhToan = donHang.HoaDons.OrderByDescending(h => h.NgayLap).ThenByDescending(h => h.MaHoaDon).Select(h => h.TrangThaiTt).FirstOrDefault()
            };

            ViewBag.ChiTiet = donHang.ChiTietDonHangs
                .Select(ct => new DonHangChiTietAdminVM
                {
                    MaSanPham = ct.MaSanPham,
                    TenSanPham = ct.MaSanPhamNavigation != null ? ct.MaSanPhamNavigation.TenSanPham : null,
                    SoLuong = ct.SoLuong,
                    DonGia = ct.MaSanPhamNavigation != null ? ct.MaSanPhamNavigation.DonGia : null
                })
                .ToList();

            return View(viewModel);
        }

        // POST: Admin/DonHang/Huy/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Huy(int id)
        {
            var donHang = await db.DonHangs
                .Include(d => d.HoaDons)
                .FirstOrDefaultAsync(d => d.MaDonHang == id);

            if (donHang == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy đơn hàng!";
                return RedirectToAction("Index");
            }

            // Kiểm tra xem đơn hàng đã được giao chưa
            if (donHang.NgayGiaoHang.HasValue)
            {
                TempData["ErrorMessage"] = "Không thể hủy đơn hàng đã được giao!";
                return RedirectToAction("Details", new { id });
            }

            // Kiểm tra trạng thái đơn hàng
            if (donHang.TinhTrangDh == "Đã giao" || donHang.TinhTrangDh == "Hoàn thành")
            {
                TempData["ErrorMessage"] = "Không thể hủy đơn hàng đã hoàn thành!";
                return RedirectToAction("Details", new { id });
            }

            // Cập nhật tình trạng đơn hàng và ngày hủy
            donHang.TinhTrangDh = "Hủy đơn";
            donHang.NgayHuy = DateOnly.FromDateTime(DateTime.Now);

            // Cập nhật trạng thái thanh toán của các hóa đơn liên quan về false (0)
            foreach (var hd in donHang.HoaDons)
            {
                hd.TrangThaiTt = false;
                db.Entry(hd).Property(h => h.TrangThaiTt).IsModified = true;
            }

            db.Entry(donHang).State = EntityState.Modified;
            await db.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã hủy đơn hàng và cập nhật trạng thái thanh toán.";
            return RedirectToAction("Details", new { id });
        }
    }
}


