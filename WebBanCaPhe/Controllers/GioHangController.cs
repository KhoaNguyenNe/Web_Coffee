using Microsoft.AspNetCore.Mvc;
using WebBanCaPhe.Data;
using WebBanCaPhe.ViewModels;
using WebBanCaPhe.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace WebBanCaPhe.Controllers
{
    public class GioHangController : Controller
    {
        private readonly IVNPayService _vnPayService;
        private readonly QlbanCaPheContext db;

        public GioHangController(QlbanCaPheContext context, IVNPayService vNPayService)
        {
            _vnPayService = vNPayService;
            db = context;
        }

        List<GioHangVM> GioHang => HttpContext.Session.Get<List<GioHangVM>>(Settings.gioHangKey) ?? new List<GioHangVM>();

        public IActionResult Index()
        {
            var gioHang = GioHang;
            var tongTienTatCa = gioHang.Sum(p => p.thanhTien) + Settings.tienShip;
            
            // Tính toán giảm giá nếu có phiếu được chọn
            var soTienGiam = TinhToanGiamGia(phieuGiamGia, tongTienTatCa);
            
            ViewBag.tienShip = Settings.tienShip;
            ViewBag.soTienGiam = soTienGiam;
            ViewBag.tongTienSauGiam = tongTienTatCa - soTienGiam;
            
            return View(gioHang);
        }

        public IActionResult themVaoGioHang(int? maSanPham, int soLuong)
        {
            var gioHang = GioHang;

            var item = gioHang.SingleOrDefault(p => p.maSanPham == maSanPham);

            if (item == null)
            {
                var sanPham = db.SanPhams.SingleOrDefault(p => p.MaSanPham == maSanPham);
                if (sanPham == null)
                {
                    return Redirect("/404");
                }

                item = new GioHangVM
                {
                    maSanPham = sanPham.MaSanPham,
                    tenSanPham = sanPham.TenSanPham ?? string.Empty,
                    donGia = sanPham.DonGia ?? 0,
                    soLuong = soLuong,
                    soLuongTon = sanPham.SoLuongTon ?? 0,
                    imageData = sanPham.ImageData
                };

                gioHang.Add(item);
            }
            else
            {
                var sanPham = db.SanPhams.SingleOrDefault(p => p.MaSanPham == maSanPham);
                if (sanPham != null)
                {
                    // Cập nhật số lượng tồn kho
                    item.soLuongTon = sanPham.SoLuongTon ?? 0;
                    
                    var soLuongMoi = item.soLuong + soLuong;
                    var soLuongToiDa = Math.Min(item.soLuongTon, 10);
                    
                    if (soLuongMoi > soLuongToiDa)
                    {
                        soLuongMoi = soLuongToiDa;
                    }
                    
                    item.soLuong = soLuongMoi;
                }
            }

            HttpContext.Session.Set(Settings.gioHangKey, gioHang);
            HttpContext.Session.Remove(Settings.phieuGiamGiaKey);

            return RedirectToAction("Index", new { area = "" });
        }

        public IActionResult xoaKhoiGioHang(int? maSanPham)
        {
            var gioHang = GioHang;

            var item = gioHang.SingleOrDefault(p => p.maSanPham == maSanPham);

            if(item != null)
            {
                gioHang.Remove(item);
                HttpContext.Session.Set(Settings.gioHangKey, gioHang);
            }

            return RedirectToAction("Index", new { area = "" });
        }

        public IActionResult capNhapThanhTien(int? maSanPham, int soLuong)
        {
            var gioHang = GioHang;

            var item = gioHang.SingleOrDefault(p => p.maSanPham == maSanPham);

            if (item != null)
            {
                // Cập nhật số lượng tồn kho từ database
                var sanPham = db.SanPhams.SingleOrDefault(p => p.MaSanPham == maSanPham);
                if (sanPham != null)
                {
                    item.soLuongTon = sanPham.SoLuongTon ?? 0;
                    
                    // Giới hạn theo số lượng tồn kho hoặc tối đa 10
                    var soLuongToiDa = Math.Min(item.soLuongTon, 10);
                    
                    if (soLuong > soLuongToiDa)
                    {
                        soLuong = soLuongToiDa;
                        TempData["Warning"] = $"Số lượng tối đa cho sản phẩm '{item.tenSanPham}' là {soLuongToiDa}";
                    }
                }
                
                item.soLuong = soLuong;
                HttpContext.Session.Set(Settings.gioHangKey, gioHang);
            }

            return RedirectToAction("Index", new { area = "" });
        }

        public IActionResult xemGioHang()
        {
            return RedirectToAction("Index", new { area = "" });
        }

        public IActionResult Ship()
        {
            var gioHang = GioHang;
            
            // Kiểm tra giỏ hàng có sản phẩm hay không
            if (gioHang == null || !gioHang.Any())
            {
                TempData["Error"] = "Giỏ hàng của bạn đang trống. Vui lòng thêm sản phẩm trước khi thanh toán.";
                return RedirectToAction("Index", new { area = "" });
            }

            // Nếu chưa đăng nhập, chuyển tới trang nhập thông tin để tạo tài khoản nhanh
            var userIdClaimForShip = User.FindFirst("MaKhachHang")?.Value;
            if (string.IsNullOrEmpty(userIdClaimForShip) || !int.TryParse(userIdClaimForShip, out _))
            {
                return RedirectToAction("GuestInfo", new { area = "" });
            }

            ViewBag.soLuongSPMua = gioHang.Count();
            ViewBag.tongTien = gioHang.Sum(p => p.thanhTien);
            ViewBag.tienShip = Settings.tienShip;

            var tongTienTatCa = gioHang.Sum(p => p.thanhTien) + Settings.tienShip;
            
            var soTienGiam = TinhToanGiamGia(phieuGiamGia, tongTienTatCa);
            ViewBag.soTienGiam = soTienGiam;
            ViewBag.tongTienSauGiam = tongTienTatCa - soTienGiam;

            var cacDiaChi = db.DiaChiGiaoHangs.AsQueryable();
            var userIdClaim = User.FindFirst("MaKhachHang")?.Value;

            if(!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out var userId))
            {
                cacDiaChi = cacDiaChi.Where(p => p.MaNguoiDung == userId);
            }
            
            cacDiaChi = cacDiaChi.Where(p => p.IsDaXoa != true);

            var danhSachDiaChi = cacDiaChi.Select(p => new DiaChiVM
            {
                maDiaChi = p.MaDiaChi,
                diaChi = p.DiaChi ?? string.Empty,
                tenNguoiNhan = p.TenNguoiNhan ?? string.Empty,
                soDienThoai = p.SoDienThoai ?? string.Empty,
                tenThanhPho = p.MaThanhPhoNavigation != null ? p.MaThanhPhoNavigation.TenThanhPho ?? string.Empty : string.Empty
            }).ToList();

            var model = new ShipPageVM
            {
                DanhSachDiaChi = danhSachDiaChi,
                DiaChiMoi = new DiaChiVM()
            };

            ViewBag.diaChiDaChonId = diaChi.maDiaChi;

            return View(model);
        }

        [HttpGet]
        public IActionResult GuestInfo()
        {
            // Nếu đã đăng nhập thì đi thẳng tới chọn địa chỉ
            var userIdClaim = User.FindFirst("MaKhachHang")?.Value;
            if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out _))
            {
                return RedirectToAction("Ship", new { area = "" });
            }

            return View(new GuestInfoVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuestInfo(GuestInfoVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                // Kiểm tra email đã tồn tại
                var existed = db.TaiKhoans.Include(p => p.MaVaiTroNavigation).SingleOrDefault(p => p.Email == model.Email);
                if (existed != null)
                {
                    ModelState.AddModelError("Email", "Email đã tồn tại. Vui lòng đăng nhập hoặc dùng email khác.");
                    return View(model);
                }

                var maxId = db.TaiKhoans.Any() ? db.TaiKhoans.Max(p => p.MaNguoiDung) : 0;
                var newId = maxId + 1;
                var randomKey = ThietLap.GenerateRandomKey();

                var taiKhoan = new TaiKhoan
                {
                    MaNguoiDung = newId,
                    TenNguoiDung = model.tenNguoiDung,
                    Email = model.Email,
                    SoDienThoai = model.SoDienThoai,
                    RandomKey = randomKey,
                    MatKhau = MaHoaMatKhau.MaHoaMKSHA256(model.NewPassword ?? string.Empty, randomKey),
                    MaVaiTro = 3,
                    HieuLuc = true
                };

                if (model.AvatarFile != null && model.AvatarFile.Length > 0)
                {
                    using var ms = new MemoryStream();
                    await model.AvatarFile.CopyToAsync(ms);
                    taiKhoan.Avartar = ms.ToArray();
                }

                db.TaiKhoans.Add(taiKhoan);
                await db.SaveChangesAsync();

                // Đăng nhập luôn
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Email, taiKhoan.Email ?? string.Empty),
                    new Claim(ClaimTypes.Name, taiKhoan.TenNguoiDung ?? string.Empty),
                    new Claim("MaKhachHang", taiKhoan.MaNguoiDung.ToString()),
                    new Claim(ClaimTypes.Role, "Khách hàng")
                };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(new ClaimsPrincipal(identity));

                // Chuyển sang trang chọn địa chỉ
                return RedirectToAction("Ship", new { area = "" });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Có lỗi xảy ra: " + ex.Message);
                return View(model);
            }
        }

        public IActionResult themDiaChi(ShipPageVM model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Dữ liệu không hợp lệ. Vui lòng kiểm tra lại thông tin.";
                return RedirectToAction("Ship", new { area = "" });
            }

            var userClaimId = User.FindFirst("MaKhachHang")?.Value;
            if (string.IsNullOrEmpty(userClaimId) || !int.TryParse(userClaimId, out var userId))
                return RedirectToAction("Ship", new { area = "" });

            var thanhPho = db.ThanhPhos.SingleOrDefault(p => p.TenThanhPho == model.DiaChiMoi.tenThanhPho);
            if (thanhPho == null)
                return RedirectToAction("Ship", new { area = "" });

            try
            {
                var diaChiTrungLap = db.DiaChiGiaoHangs.FirstOrDefault(p => 
                    p.MaNguoiDung == userId &&
                    p.TenNguoiNhan == model.DiaChiMoi.tenNguoiNhan &&
                    p.SoDienThoai == model.DiaChiMoi.soDienThoai &&
                    p.DiaChi == model.DiaChiMoi.diaChi &&
                    p.MaThanhPho == thanhPho.MaThanhPho &&
                    p.IsDaXoa == true);

                if (diaChiTrungLap != null)
                {
                    diaChiTrungLap.IsDaXoa = false;
                    db.SaveChanges();
                    TempData["Success"] = "Thêm địa chỉ thành công!";
                }
                else
                {
                    // Nếu không có địa chỉ trùng lặp, tạo địa chỉ mới
                    var maxId = db.DiaChiGiaoHangs.Any() ? db.DiaChiGiaoHangs.Max(p => p.MaDiaChi) : 0;
                    var diaChiId = maxId + 1;

                    var item = new DiaChiGiaoHang
                    {
                        MaDiaChi = diaChiId,
                        MaNguoiDung = userId,
                        TenNguoiNhan = model.DiaChiMoi.tenNguoiNhan,
                        SoDienThoai = model.DiaChiMoi.soDienThoai,
                        DiaChi = model.DiaChiMoi.diaChi,
                        MaThanhPho = thanhPho.MaThanhPho,
                        IsDaXoa = false
                    };

                    db.DiaChiGiaoHangs.Add(item);
                    db.SaveChanges();
                    
                    TempData["Success"] = "Thêm địa chỉ thành công!";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra khi thêm địa chỉ." + ex.Message;
            }

            return RedirectToAction("Ship", new { area = "" });
        }

        public IActionResult xoaDiaChi(int maDiaChi)
        {
            var diaChi = db.DiaChiGiaoHangs.SingleOrDefault(p => p.MaDiaChi == maDiaChi);

            if(diaChi != null)
            {
                try
                {
                    // Kiểm tra xem địa chỉ có đang được sử dụng trong các bảng khác không
                    var coRangBuoc = false;
                    
                    var hoaDonSuDungDiaChi = db.HoaDons.Any(h => h.MaDiaChiGiaoHang == maDiaChi);
                    if (hoaDonSuDungDiaChi)
                    {
                        coRangBuoc = true;
                    }

                    if (coRangBuoc)
                    {
                        diaChi.IsDaXoa = true;
                        db.SaveChanges();
                    }
                    else
                    {
                        db.DiaChiGiaoHangs.Remove(diaChi);
                        db.SaveChanges();
                        TempData["Success"] = "Xóa địa chỉ thành công!";
                    }
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Có lỗi xảy ra khi xóa địa chỉ: " + ex.Message;
                }
            }
            else
            {
                TempData["Error"] = "Không tìm thấy địa chỉ cần xóa!";
            }

            return RedirectToAction("Ship", new { area = "" });
        }

        DiaChiVM diaChi => HttpContext.Session.Get<DiaChiVM>(Settings.diaChiChonKey) ?? new DiaChiVM();

        public IActionResult chonDiaChi(DiaChiVM model)
        {
            HttpContext.Session.Set(Settings.diaChiChonKey, model);

            return RedirectToAction("Ship", new { area = "" });
        }

        PhieuGiamGiaVM phieuGiamGia => HttpContext.Session.Get<PhieuGiamGiaVM>(Settings.phieuGiamGiaKey) ?? new PhieuGiamGiaVM();

        public IActionResult GiamGia()
        {
            var gioHang = GioHang;

            ViewBag.soLuongSPMua = gioHang.Count();
            ViewBag.tongTien = gioHang.Sum(p => p.thanhTien);
            ViewBag.tienShip = Settings.tienShip;

            var tongTienTatCa = gioHang.Sum(p => p.thanhTien) + Settings.tienShip;

            if (diaChi != null)
            {
                ViewBag.DiaChiDaChon = diaChi;
            }

            var today = DateOnly.FromDateTime(DateTime.Now);

            var cacGiamGia = db.PhieuGiamGia
            .Include(p => p.MaKieuGiamNavigation)
            .Where(p =>
                (p.DonToiThieu ?? 0) <= tongTienTatCa &&
                (!p.NgayBatDau.HasValue || today >= p.NgayBatDau) &&
                (!p.NgayHetHan.HasValue || today <= p.NgayHetHan) &&
                (p.SoLuong ?? 0) > 0);

            var ketqua = cacGiamGia.AsNoTracking().ToList().Select(
                p => new PhieuGiamGiaVM
                {
                    MaPgg = p.MaPgg,
                    TenPgg = p.TenPgg ?? string.Empty,
                    NgayBatDau = p.NgayBatDau.HasValue ? p.NgayBatDau.Value.ToDateTime(TimeOnly.MinValue) : (DateTime?)null,
                    NgayHetHan = p.NgayHetHan.HasValue ? p.NgayHetHan.Value.ToDateTime(TimeOnly.MinValue) : (DateTime?)null,
                    DonToiThieu = p.DonToiThieu ?? 0,
                    GiamToiDa = p.GiamToiDa ?? 0,
                    MucGiam = p.MucGiam ?? 0,
                    kieuGiam = p.MaKieuGiamNavigation?.TenKieuGiam ?? string.Empty,
                    SoLuong = p.SoLuong ?? 0 
                });

            ViewBag.phieuGGDaChon = phieuGiamGia.MaPgg;

            var soTienGiam = TinhToanGiamGia(phieuGiamGia, tongTienTatCa);
            ViewBag.soTienGiam = soTienGiam;
            ViewBag.tongTienSauGiam = tongTienTatCa - soTienGiam;

            return View(ketqua);
        }

        public IActionResult chonPhieuGiamGia(PhieuGiamGiaVM model)
        {
            HttpContext.Session.Set(Settings.phieuGiamGiaKey, model);

            return RedirectToAction("GiamGia", new { area = "" });
        }

        public IActionResult boChonGiamGia()
        {
            HttpContext.Session.Remove(Settings.phieuGiamGiaKey);

            return RedirectToAction("GiamGia", new { area = "" });
        }

        private double TinhToanGiamGia(PhieuGiamGiaVM phieuGiamGia, double tongTienTatCa)
        {
            if (phieuGiamGia == null || phieuGiamGia.MaPgg == 0)
                return 0;

            if (phieuGiamGia.DonToiThieu > tongTienTatCa)
                return 0;

            double soTienGiam = 0;

            if (phieuGiamGia.kieuGiam == "Giảm giá trực tiếp")
            {
                soTienGiam = phieuGiamGia.MucGiam;
            }
            else if (phieuGiamGia.kieuGiam == "Giảm phần trăm")
            {
                soTienGiam = (tongTienTatCa * phieuGiamGia.MucGiam) / 100;
            }

            if (soTienGiam > phieuGiamGia.GiamToiDa)
            {
                soTienGiam = phieuGiamGia.GiamToiDa;
            }

            if (soTienGiam > tongTienTatCa)
            {
                soTienGiam = tongTienTatCa;
            }

            return soTienGiam;
        }

        // Action thanh toán VNPay
        public IActionResult ThanhToanVNPay()
        {
            var gioHang = GioHang;

            var userIdClaim = User.FindFirst("MaKhachHang")?.Value;
            int userId = int.Parse(userIdClaim);

            try
            {
                int donHangId;
                var donHangIdInSession = HttpContext.Session.Get<int?>(Settings.donHangDangThanhToanKey);
                if (donHangIdInSession.HasValue && db.DonHangs.Any(p => p.MaDonHang == donHangIdInSession.Value && p.MaKhachHang == userId))
                {
                    donHangId = donHangIdInSession.Value;
                }
                else
                {
                    var maxDonHangId = db.DonHangs.Any() ? db.DonHangs.Max(p => p.MaDonHang) : 0;
                    donHangId = maxDonHangId + 1;

                    var donHang = new DonHang
                    {
                        MaDonHang = donHangId,
                        MaKhachHang = userId,
                        TinhTrangDh = "Chưa giao",
                        NgayDatHang = DateOnly.FromDateTime(DateTime.Now),
                    };
                    db.DonHangs.Add(donHang);
                }

                // Cập nhật chi tiết đơn hàng theo giỏ hiện tại
                var oldDetails = db.ChiTietDonHangs.Where(p => p.MaDonHang == donHangId).ToList();
                if (oldDetails.Any()) db.ChiTietDonHangs.RemoveRange(oldDetails);
                foreach (var item in gioHang)
                {
                    var chiTietDonHang = new ChiTietDonHang
                    {
                        MaDonHang = donHangId,
                        MaSanPham = item.maSanPham,
                        SoLuong = item.soLuong
                    };
                    db.ChiTietDonHangs.Add(chiTietDonHang);
                }

                // Tính toán tổng tiền
                var tongTienHang = gioHang.Sum(p => p.thanhTien);
                var tongTienTatCa = tongTienHang + Settings.tienShip;
                var soTienGiam = TinhToanGiamGia(phieuGiamGia, tongTienTatCa);
                var tongTienSauGiam = tongTienTatCa - soTienGiam;

                var transactionId = DateTime.Now.Ticks;
                var hoaDonId = (int)transactionId; 

                // Tạo mới hoặc cập nhật hóa đơn dành cho đơn này
                var hoaDon = db.HoaDons.FirstOrDefault(h => h.MaDonHang == donHangId);
                if (hoaDon == null)
                {
                    hoaDon = new HoaDon
                    {
                        MaHoaDon = hoaDonId,
                        MaDonHang = donHangId,
                        MaDiaChiGiaoHang = diaChi.maDiaChi,
                        MaPgg = phieuGiamGia.MaPgg > 0 ? phieuGiamGia.MaPgg : null,
                        TienHang = tongTienHang,
                        TienShip = Settings.tienShip,
                        TongTien = tongTienSauGiam,
                        NgayLap = DateOnly.FromDateTime(DateTime.Now),
                        TrangThaiTt = false
                    };
                    db.HoaDons.Add(hoaDon);
                }
                else
                {
                    hoaDon.MaDiaChiGiaoHang = diaChi.maDiaChi;
                    hoaDon.MaPgg = phieuGiamGia.MaPgg > 0 ? phieuGiamGia.MaPgg : null;
                    hoaDon.TienHang = tongTienHang;
                    hoaDon.TienShip = Settings.tienShip;
                    hoaDon.TongTien = tongTienSauGiam;
                    hoaDon.NgayLap = DateOnly.FromDateTime(DateTime.Now);
                    hoaDon.TrangThaiTt = false;
                }
                
                if (phieuGiamGia.MaPgg > 0)
                {
                    var phieuGiamGiaEntity = db.PhieuGiamGia.FirstOrDefault(p => p.MaPgg == phieuGiamGia.MaPgg);
                    if (phieuGiamGiaEntity != null && phieuGiamGiaEntity.SoLuong > 0)
                    {
                        phieuGiamGiaEntity.SoLuong = phieuGiamGiaEntity.SoLuong - 1;
                    }
                }
                
                db.SaveChanges();

                
                // Tạo URL thanh toán VNPay
                var paymentRequest = new VnPaymentRequestModel
                {
                    OrderId = (int)transactionId, // Sử dụng transaction ID thay vì donHangId
                    FullName = diaChi.tenNguoiNhan,
                    Description = $"Thanh toán đơn hàng #{donHangId}",
                    Amount = tongTienSauGiam,
                    CreatedDate = DateTime.Now
                };

                var paymentUrl = _vnPayService.taoPaymentUrl(HttpContext, paymentRequest);

                // Lưu thông tin đơn hàng vào session để xử lý callback
                HttpContext.Session.Set(Settings.donHangDangThanhToanKey, donHangId);

                return Redirect(paymentUrl);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra khi tạo đơn hàng: " + ex.Message;
                return RedirectToAction("Index", new { area = "" });
            }
        }

        // Action xử lý callback từ VNPay
        public IActionResult ThanhToan()
        {
            var gioHang = GioHang;

            ViewBag.soLuongSPMua = gioHang.Count();
            ViewBag.tongTien = gioHang.Sum(p => p.thanhTien);
            ViewBag.tienShip = Settings.tienShip;
            try
            {
                var response = _vnPayService.paymentExcute(Request.Query);

                if (response.Success && response.VnPayResponseCode == "00")
                {
                    // Lấy transaction ID từ response và tìm donHangId tương ứng
                    if (int.TryParse(response.OrderId, out var transactionId))
                    {
                        // Tìm donHangId từ database dựa trên transaction ID
                        var donHangId = (int?)null;
                        var hoaDonFromDb = db.HoaDons.FirstOrDefault(h => h.MaHoaDon == transactionId);
                        if (hoaDonFromDb != null)
                        {
                            donHangId = hoaDonFromDb.MaDonHang;
                        }
                        else
                        {
                            // Fallback: tìm đơn hàng chưa thanh toán gần nhất
                            var hoaDonByDate = db.HoaDons
                                .Where(h => h.NgayLap == DateOnly.FromDateTime(DateTime.Now) && h.TrangThaiTt != true)
                                .OrderByDescending(h => h.MaHoaDon)
                                .FirstOrDefault();
                            
                            if (hoaDonByDate != null)
                            {
                                donHangId = hoaDonByDate.MaDonHang;
                            }
                        }
                        
                        if (donHangId.HasValue)
                        {
                            // Cập nhật trạng thái thanh toán
                            var hoaDon = db.HoaDons.FirstOrDefault(h => h.MaDonHang == donHangId.Value);
                            if (hoaDon != null)
                            {
                                // Kiểm tra xem đơn hàng đã được thanh toán chưa
                                if (hoaDon.TrangThaiTt == true)
                                {
                                    TempData["Success"] = $"Đơn hàng đã được thanh toán trước đó! Mã đơn hàng: {donHangId.Value}";
                                    return View();
                                }

                                hoaDon.TrangThaiTt = true;
                                
                                // Trừ số lượng tồn kho cho từng sản phẩm trong đơn hàng
                                var chiTietDonHangs = db.ChiTietDonHangs.Where(ct => ct.MaDonHang == donHangId.Value).ToList();
                                foreach (var chiTiet in chiTietDonHangs)
                                {
                                    var sanPham = db.SanPhams.FirstOrDefault(sp => sp.MaSanPham == chiTiet.MaSanPham);
                                    if (sanPham != null && sanPham.SoLuongTon.HasValue)
                                    {
                                        sanPham.SoLuongTon = Math.Max(0, sanPham.SoLuongTon.Value - (chiTiet.SoLuong ?? 0));
                                    }
                                }
                                
                                db.SaveChanges();

                                // Xóa giỏ hàng và các session liên quan
                                HttpContext.Session.Remove(Settings.gioHangKey);
                                HttpContext.Session.Remove(Settings.diaChiChonKey);
                                HttpContext.Session.Remove(Settings.phieuGiamGiaKey);
                                // Giữ lại donHangDangThanhToanKey để tránh tạo đơn hàng trùng lặp

                                TempData["Success"] = $"Thanh toán thành công! Mã đơn hàng: {donHangId.Value}";
                                return View();
                            }
                            else
                            {
                                TempData["Error"] = "Không tìm thấy hóa đơn tương ứng với đơn hàng này.";
                                return View();
                            }
                        }
                        else
                        {
                            TempData["Error"] = "Không tìm thấy thông tin đơn hàng. Vui lòng liên hệ hỗ trợ.";
                            return View();
                        }
                    }
                    else
                    {
                        TempData["Error"] = "Không thể xử lý thông tin giao dịch từ VNPay.";
                        return View();
                    }
                }
                else
                {
                    // VNPay response không thành công
                    var errorMessage = "Thanh toán thất bại!";
                    if (response.VnPayResponseCode != "00")
                    {
                        errorMessage += $" Mã lỗi: {response.VnPayResponseCode}";
                    }
                    TempData["Error"] = errorMessage;
                    return View();
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra: " + ex.Message;
                return View();
            }
        }


    }
}
