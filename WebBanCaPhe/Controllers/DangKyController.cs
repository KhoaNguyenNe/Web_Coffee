using Microsoft.AspNetCore.Mvc;
using WebBanCaPhe.Data;
using WebBanCaPhe.Helpers;
using WebBanCaPhe.ViewModels;

namespace WebBanCaPhe.Controllers
{
    public class DangKyController : Controller
    {
        private readonly QlbanCaPheContext db;

        public DangKyController(QlbanCaPheContext context)
        {
            db = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(DangKyVM model)
        {
            if (ModelState.IsValid)
            {
                bool isEmailExit = db.TaiKhoans.Any(p => p.Email == model.email);
                if (isEmailExit)
                {
                    ModelState.AddModelError("email", "Tài khoản này đã tồn tại");
                    return View(model);
                }

                var newId = db.TaiKhoans.Any() ? db.TaiKhoans.Max(p => p.MaNguoiDung) + 1 : 1;

                var randomKey = ThietLap.GenerateRandomKey();

                var taiKhoan = new TaiKhoan
                {
                    MaNguoiDung = newId,
                    Email = model.email,
                    RandomKey = randomKey,
                    MatKhau = MaHoaMatKhau.MaHoaMKSHA256(model.password, randomKey),
                    MaVaiTro = 3,
                    HieuLuc = true,
                };

                db.TaiKhoans.Add(taiKhoan);
                db.SaveChanges();
            return RedirectToAction("Index", "DangNhap", new { area = "" });
            }
            return View();
        }
    }
}
