using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using WebBanCaPhe.Data;
using WebBanCaPhe.Helpers;
using WebBanCaPhe.ViewModels;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Net.Http.Headers;

namespace WebBanCaPhe.Controllers
{
    public class ProfileController : Controller
    {
        private readonly QlbanCaPheContext db;

        public ProfileController(QlbanCaPheContext context)
        {
            db = context;
        }

        [Authorize]
        public IActionResult Index()
        {

            var model = new ProfileVM();
            var userIdClaim = User.FindFirst("MaKhachhang")?.Value;
            if(string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            {
                return View(model);
            }

            var taiKhoan = db.TaiKhoans.SingleOrDefault(p => p.MaNguoiDung == userId);
            if (taiKhoan == null)
                return View(model);

            model.Email = taiKhoan.Email;
            model.SoDienThoai = taiKhoan.SoDienThoai;

            return View(model);
        }

        [Authorize]
        [HttpGet]
        public IActionResult EditProfile()
        {
            var userIdClaim = User.FindFirst("MaKhachHang")?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            {
                return RedirectToAction("Index", new { area = "" });
            }

            var taiKhoan = db.TaiKhoans.SingleOrDefault(p => p.MaNguoiDung == userId);
            if (taiKhoan == null)
            {
                return RedirectToAction("Index", new { area = "" });
            }

            var model = new ProfileVM
            {
                tenNguoiDung = taiKhoan.TenNguoiDung,
                SoDienThoai = taiKhoan.SoDienThoai,
                Email = taiKhoan.Email,
                AvatarBase64 = taiKhoan.Avartar != null && taiKhoan.Avartar.Length > 0
                    ? Convert.ToBase64String(taiKhoan.Avartar)
                    : null
            };

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(ProfileVM model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                var userIdClaim = User.FindFirst("MaKhachHang")?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
                {
                    
                    return View(model);
                }

                var taiKhoan = db.TaiKhoans.SingleOrDefault(p => p.MaNguoiDung == userId);
                if (taiKhoan == null)
                {
                    return View(model);
                }

                if (!string.IsNullOrEmpty(model.tenNguoiDung)) taiKhoan.TenNguoiDung = model.tenNguoiDung;
                if (!string.IsNullOrEmpty(model.SoDienThoai)) taiKhoan.SoDienThoai = model.SoDienThoai;
                if (!string.IsNullOrEmpty(model.Email)) taiKhoan.Email = model.Email;

                if (!string.IsNullOrEmpty(model.NewPassword))
                {
                    var randomKey = taiKhoan.RandomKey;
                    taiKhoan.MatKhau = MaHoaMatKhau.MaHoaMKSHA256(model.NewPassword, randomKey ?? "");
                }

                if (model.AvatarFile != null && model.AvatarFile.Length > 0)
                {
                    using var ms = new MemoryStream();
                    await model.AvatarFile.CopyToAsync(ms);
                    taiKhoan.Avartar = ms.ToArray();
                }

                await db.SaveChangesAsync();

                var claims = new List<Claim> 
                {
                    new Claim(ClaimTypes.Email, taiKhoan.Email ?? string.Empty),
                    new Claim(ClaimTypes.Name, taiKhoan.TenNguoiDung ?? string.Empty),
                    new Claim("MaKhachHang", taiKhoan.MaNguoiDung.ToString()),
                    new Claim(ClaimTypes.Role, taiKhoan.MaVaiTroNavigation?.TenVaiTro ?? "Khách hàng")
                };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(new ClaimsPrincipal(identity));

                return RedirectToAction("Index", new { area = "" });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Có lỗi xảy ra: {ex.Message}");
                return View(model);
            }
        }

        
    }
}
