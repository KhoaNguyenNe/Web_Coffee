using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebBanCaPhe.Data;
using WebBanCaPhe.Helpers;
using WebBanCaPhe.ViewModels;

namespace WebBanCaPhe.Controllers
{
    public class DangNhapController : Controller
    {
        private readonly QlbanCaPheContext db;

        public DangNhapController(QlbanCaPheContext context)
        {
            db = context;
        }

        [HttpGet]
        public IActionResult Index(string? returnUrl)
        {
            ViewBag.returnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(DangNhapVM model, string? returnUrl)
        {
            ViewBag.returnUrl = returnUrl;
            if(ModelState.IsValid)
            {
                var taiKhoan = db.TaiKhoans.Include(p => p.MaVaiTroNavigation).SingleOrDefault(p => p.Email == model.email);

                if(taiKhoan != null)
                {
                    if (!taiKhoan.HieuLuc ?? false)
                    {
                        ModelState.AddModelError("email", "Tài khoản đã bị khóa! Vui lòng liên hệ Admin");
                    } 
                    else
                    {
                        var randomKey = taiKhoan.RandomKey ?? "";

                        if (string.Equals(taiKhoan.MatKhau, MaHoaMatKhau.MaHoaMKSHA256(model.password, randomKey)))
                        {
                            //Lấy thông tin tài khoản
                            var claims = new List<Claim>
                            {
                                new Claim(ClaimTypes.Email, taiKhoan.Email ?? string.Empty),
                                new Claim(ClaimTypes.Name, taiKhoan.TenNguoiDung ?? string.Empty),
                                new Claim("MaKhachHang", taiKhoan.MaNguoiDung.ToString()),
                                new Claim(ClaimTypes.Role, taiKhoan.MaVaiTroNavigation?.TenVaiTro ?? "Khách hàng")
                            };

                            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                            await HttpContext.SignInAsync(claimsPrincipal);

                            if (taiKhoan.MaVaiTroNavigation?.TenVaiTro == "Quản trị viên")
                                return RedirectToAction("Index", "Home", new { area = "Admin" });

                            if (taiKhoan.MaVaiTroNavigation?.TenVaiTro == "Nhân viên giao hàng")
                                return RedirectToAction("Index", "Home", new { area = "NhanVienGiaoHang" });

                            if (Url.IsLocalUrl(returnUrl))
                            {
                                return Redirect(returnUrl);
                            }    
                            else
                            {
                                return RedirectToAction("Index", "SanPham", new { area = "" });
                            }    
                        }
                        else
                        {
                            ModelState.AddModelError("password", "Bạn nhập sai mật khẩu");
                        }
                    }
                }    
                else
                {
                    ModelState.AddModelError("email", "Bạn nhập sai email");
                }    
            }    
            return View();
        }

        [Authorize]
        public async Task<IActionResult> DangXuat()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Index", "DangNhap", new { area = "" });
        }
    }
}
