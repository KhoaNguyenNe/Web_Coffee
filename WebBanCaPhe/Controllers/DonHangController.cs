using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanCaPhe.Data;
using WebBanCaPhe.ViewModels;
using WebBanCaPhe.Helpers;

namespace WebBanCaPhe.Controllers
{
    public class DonHangController : Controller
    {
        private readonly QlbanCaPheContext db;

        public DonHangController(QlbanCaPheContext context)
        {
            db = context; 
        }

        [Authorize]
        public IActionResult Index()
        {
            
            var userIdClaim = User.FindFirst("MaKhachHang")?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            {
                return View(new HoaDonVM());
            }

            var cacHoaDon = db.HoaDons
                .Include(p => p.MaDonHangNavigation)
                .Where(p => p.MaDonHangNavigation != null && p.MaDonHangNavigation.MaKhachHang == userId)
                .Select(p => new HoaDonVM
                {
                    maHoaDon = p.MaHoaDon,
                    maDonHang = p.MaDonHang ?? 0,
                    tongTien = p.TongTien ?? 0,
                    ngayLap = p.NgayLap.GetValueOrDefault(),
                    tinhTrangDH = p.MaDonHangNavigation.TinhTrangDh,
                    trangThaiTt = p.TrangThaiTt ?? false,
                })
                .AsNoTracking()
                .ToList();

            

            return View(cacHoaDon);
        }

        [Authorize]
        public IActionResult ChiTietDonHang(int? maDonHang)
        {
            if (!maDonHang.HasValue)
            {
                return RedirectToAction("Index", new { area = "" });
            }

            var userIdClaim = User.FindFirst("MaKhachhang")?.Value ?? User.FindFirst("MaKhachHang")?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            {
            return RedirectToAction("Index", "DangNhap", new { area = "" });
            }

            var hoaDon = db.HoaDons
                .Include(p => p.MaDonHangNavigation)
                .FirstOrDefault(p => p.MaDonHang == maDonHang.Value &&
                                     p.MaDonHangNavigation != null &&
                                     p.MaDonHangNavigation.MaKhachHang == userId);

            if (hoaDon == null)
            {
                return RedirectToAction("Index", new { area = "" });
            }

            
            if (!(hoaDon.TrangThaiTt ?? false) && hoaDon.MaDonHangNavigation?.TinhTrangDh != "Hủy đơn")
            {
                // Đổ lại giỏ hàng từ chi tiết đơn hàng này để người dùng tiếp tục thanh toán
                var chiTietGioHang = db.ChiTietDonHangs
                    .Include(p => p.MaSanPhamNavigation)
                    .Where(p => p.MaDonHang == maDonHang.Value)
                    .Select(p => new GioHangVM
                    {
                        maSanPham = p.MaSanPham,
                        tenSanPham = p.MaSanPhamNavigation != null ? (p.MaSanPhamNavigation.TenSanPham ?? string.Empty) : string.Empty,
                        donGia = (float)(p.MaSanPhamNavigation != null ? (p.MaSanPhamNavigation.DonGia ?? 0) : 0),
                        soLuong = p.SoLuong ?? 0,
                        imageData = p.MaSanPhamNavigation != null ? p.MaSanPhamNavigation.ImageData : null
                    })
                    .AsNoTracking()
                    .ToList();

                HttpContext.Session.Set(Settings.gioHangKey, chiTietGioHang);
                HttpContext.Session.Set(Settings.donHangDangThanhToanKey, maDonHang.Value);

                if (hoaDon.MaDiaChiGiaoHang.HasValue)
                {
                    var diaChiEntity = db.DiaChiGiaoHangs.Include(x => x.MaThanhPhoNavigation)
                        .FirstOrDefault(x => x.MaDiaChi == hoaDon.MaDiaChiGiaoHang.Value);
                    if (diaChiEntity != null)
                    {
                        var diaChiVm = new DiaChiVM
                        {
                            maDiaChi = diaChiEntity.MaDiaChi,
                            tenNguoiNhan = diaChiEntity.TenNguoiNhan ?? string.Empty,
                            soDienThoai = diaChiEntity.SoDienThoai ?? string.Empty,
                            diaChi = diaChiEntity.DiaChi ?? string.Empty,
                            tenThanhPho = diaChiEntity.MaThanhPhoNavigation != null ? (diaChiEntity.MaThanhPhoNavigation.TenThanhPho ?? string.Empty) : string.Empty
                        };
                        HttpContext.Session.Set(Settings.diaChiChonKey, diaChiVm);
                    }
                }

                if (hoaDon.MaPgg.HasValue)
                {
                    var pgg = db.PhieuGiamGia.Include(p => p.MaKieuGiamNavigation)
                        .FirstOrDefault(p => p.MaPgg == hoaDon.MaPgg.Value);
                    if (pgg != null)
                    {
                        var pggVm = new PhieuGiamGiaVM
                        {
                            MaPgg = pgg.MaPgg,
                            TenPgg = pgg.TenPgg ?? string.Empty,
                            NgayBatDau = pgg.NgayBatDau?.ToDateTime(TimeOnly.MinValue),
                            NgayHetHan = pgg.NgayHetHan?.ToDateTime(TimeOnly.MinValue),
                            DonToiThieu = pgg.DonToiThieu ?? 0,
                            GiamToiDa = pgg.GiamToiDa ?? 0,
                            MucGiam = pgg.MucGiam ?? 0,
                            kieuGiam = pgg.MaKieuGiamNavigation != null ? (pgg.MaKieuGiamNavigation.TenKieuGiam ?? string.Empty) : string.Empty
                        };
                        HttpContext.Session.Set(Settings.phieuGiamGiaKey, pggVm);
                    }
                }

                return RedirectToAction("Index", "GioHang", new { area = "" });
            }

            // Nếu đơn hàng đã bị hủy, hiển thị chi tiết đơn hàng thay vì đổ lại giỏ hàng
            if (hoaDon.MaDonHangNavigation?.TinhTrangDh == "Hủy đơn")
            {
                // Hiển thị chi tiết đơn hàng đã hủy
                var chiTietHuy = db.ChiTietDonHangs
                    .Include(p => p.MaSanPhamNavigation)
                    .Where(p => p.MaDonHang == maDonHang.Value)
                    .Select(p => new GioHangVM
                    {
                        maSanPham = p.MaSanPham,
                        tenSanPham = p.MaSanPhamNavigation != null ? (p.MaSanPhamNavigation.TenSanPham ?? string.Empty) : string.Empty,
                        donGia = (float)(p.MaSanPhamNavigation != null ? (p.MaSanPhamNavigation.DonGia ?? 0) : 0),
                        soLuong = p.SoLuong ?? 0,
                        imageData = p.MaSanPhamNavigation != null ? p.MaSanPhamNavigation.ImageData : null
                    })
                    .AsNoTracking()
                    .ToList();

                var tienHangHuy = hoaDon.TienHang ?? 0;
                var tienShipHuy = hoaDon.TienShip ?? 0; 
                var tongTruocGiamHuy = tienHangHuy + tienShipHuy;
                var tongSauGiamHuy = hoaDon.TongTien ?? 0;
                var giamGiaHuy = Math.Max(0, tongTruocGiamHuy - tongSauGiamHuy);

                ViewBag.soLuongSPMua = chiTietHuy.Count;
                ViewBag.tienShip = tienShipHuy;
                ViewBag.tongTien = tienHangHuy;
                ViewBag.soTienGiam = giamGiaHuy;
                ViewBag.tongTienSauGiam = tongSauGiamHuy;
                ViewBag.tinhTrangDonHang = hoaDon.MaDonHangNavigation?.TinhTrangDh;

                return View(chiTietHuy);
            }

            var chiTiet = db.ChiTietDonHangs
                .Include(p => p.MaSanPhamNavigation)
                .Where(p => p.MaDonHang == maDonHang.Value)
                .Select(p => new GioHangVM
                {
                    maSanPham = p.MaSanPham,
                    tenSanPham = p.MaSanPhamNavigation != null ? (p.MaSanPhamNavigation.TenSanPham ?? string.Empty) : string.Empty,
                    donGia = (float)(p.MaSanPhamNavigation != null ? (p.MaSanPhamNavigation.DonGia ?? 0) : 0),
                    soLuong = p.SoLuong ?? 0,
                    imageData = p.MaSanPhamNavigation != null ? p.MaSanPhamNavigation.ImageData : null
                })
                .AsNoTracking()
                .ToList();

            var tienHang = hoaDon.TienHang ?? 0;
            var tienShip = hoaDon.TienShip ?? 0; 
            var tongTruocGiam = tienHang + tienShip;
            var tongSauGiam = hoaDon.TongTien ?? 0;
            var giamGia = Math.Max(0, tongTruocGiam - tongSauGiam);

            ViewBag.soLuongSPMua = chiTiet.Count;
            ViewBag.tienShip = tienShip;
            // Layout đang dùng "tongTien" là tiền sản phẩm
            ViewBag.tongTien = tienHang;
            // Layout mong đợi biến soTienGiam và tongTienSauGiam
            ViewBag.soTienGiam = giamGia;
            ViewBag.tongTienSauGiam = tongSauGiam;
            // Thông tin trạng thái đơn hàng
            ViewBag.tinhTrangDonHang = hoaDon.MaDonHangNavigation?.TinhTrangDh;

            return View(chiTiet);
        }
    }
}
