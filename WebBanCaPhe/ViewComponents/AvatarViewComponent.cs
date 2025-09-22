using Microsoft.AspNetCore.Mvc;
using WebBanCaPhe.Data;
using WebBanCaPhe.ViewModels;

namespace WebBanCaPhe.ViewComponents
{
    public class AvatarViewComponent : ViewComponent
    {
        private readonly QlbanCaPheContext db;

        public AvatarViewComponent(QlbanCaPheContext context)
        {
            db = context;
        }

        public IViewComponentResult Invoke(string className)
        {
            string? base64 = null;

            try
            {
                var userIdClaim = HttpContext.User.FindFirst("MaKhachHang")?.Value;
                if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out var userId))
                {
                    var taiKhoan = db.TaiKhoans.SingleOrDefault(p => p.MaNguoiDung == userId);
                    if (taiKhoan?.Avartar != null && taiKhoan.Avartar.Length > 0)
                    {
                        base64 = Convert.ToBase64String(taiKhoan.Avartar);
                    }
                }
            }
            catch (Exception)
            {
                base64 = null;
            }

            var model = new AvatarVM
            {
                Base64 = base64,
                ClassName = className
            };

            return View(model);
        }
    }
}


