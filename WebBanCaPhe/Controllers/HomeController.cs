using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebBanCaPhe.Controllers
{
    public class HomeController : Controller
    {

        public IActionResult Index()
        {
            if (User.IsInRole("Quản trị viên"))
            {
                return RedirectToAction("Index", "Home", new { area = "Admin" });
            }
            
            if (User.IsInRole("Nhân viên giao hàng"))
            {
                return RedirectToAction("Index", "Home", new { area = "NhanVienGiaoHang" });
            }
            
            return RedirectToAction("Index", "SanPham", new { area = "" });
        }
    }
}
