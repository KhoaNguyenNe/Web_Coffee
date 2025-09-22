using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanCaPhe.Data;
using WebBanCaPhe.ViewModels;
using WebBanCaPhe.Areas.Admin.Models;
using WebBanCaPhe.Helpers;

namespace WebBanCaPhe.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Quản trị viên")]
    public class TaiKhoanController : Controller
    {
        private readonly QlbanCaPheContext db;

        public TaiKhoanController(QlbanCaPheContext context)
        {
            db = context;
        }

        public async Task<IActionResult> Index(string? email, string? tenNguoiDung, int? maVaiTro, bool? hieuLuc)
        {
            var query = db.TaiKhoans.Include(t => t.MaVaiTroNavigation).AsQueryable();

            // Áp dụng bộ lọc tìm kiếm
            if (!string.IsNullOrEmpty(email))
            {
                query = query.Where(t => t.Email != null && t.Email.Contains(email));
            }

            if (!string.IsNullOrEmpty(tenNguoiDung))
            {
                query = query.Where(t => t.TenNguoiDung != null && t.TenNguoiDung.Contains(tenNguoiDung));
            }

            if (maVaiTro.HasValue)
            {
                query = query.Where(t => t.MaVaiTro == maVaiTro.Value);
            }

            if (hieuLuc.HasValue)
            {
                query = query.Where(t => t.HieuLuc == hieuLuc.Value);
            }

            var taiKhoans = await query.ToListAsync();

            var viewModel = new List<TaiKhoanVM>();
            foreach (var tk in taiKhoans)
            {
                viewModel.Add(new TaiKhoanVM
                {
                    MaNguoiDung = tk.MaNguoiDung,
                    TenNguoiDung = tk.TenNguoiDung,
                    Email = tk.Email,
                    SoDienThoai = tk.SoDienThoai,
                    MaVaiTro = tk.MaVaiTro,
                    TenVaiTro = tk.MaVaiTroNavigation?.TenVaiTro,
                    HieuLuc = tk.HieuLuc ?? false,
                    RandomKey = tk.RandomKey,
                    Avatar = tk.Avartar,
                    AvatarBase64 = tk.Avartar != null ? Convert.ToBase64String(tk.Avartar) : null
                });
            }

            ViewBag.SearchParams = new { email, tenNguoiDung, maVaiTro, hieuLuc };
            ViewBag.VaiTros = await db.VaiTros.ToListAsync();

            return View(viewModel);
        }


        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var taiKhoan = await db.TaiKhoans
                .Include(t => t.MaVaiTroNavigation)
                .FirstOrDefaultAsync(m => m.MaNguoiDung == id);

            if (taiKhoan == null)
            {
                return NotFound();
            }

            var viewModel = new TaiKhoanVM
            {
                MaNguoiDung = taiKhoan.MaNguoiDung,
                TenNguoiDung = taiKhoan.TenNguoiDung,
                Email = taiKhoan.Email,
                SoDienThoai = taiKhoan.SoDienThoai,
                MaVaiTro = taiKhoan.MaVaiTro,
                TenVaiTro = taiKhoan.MaVaiTroNavigation?.TenVaiTro,
                HieuLuc = taiKhoan.HieuLuc ?? false,
                RandomKey = taiKhoan.RandomKey,
                Avatar = taiKhoan.Avartar,
                AvatarBase64 = taiKhoan.Avartar != null ? Convert.ToBase64String(taiKhoan.Avartar) : null
            };

            return View(viewModel);
        }


        public async Task<IActionResult> Create()
        {
            ViewBag.VaiTros = await db.VaiTros.ToListAsync();
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TaiKhoanVM model)
        {
            // Thêm validation cho mật khẩu khi tạo mới
            if (string.IsNullOrEmpty(model.MatKhau))
            {
                ModelState.AddModelError("MatKhau", "Mật khẩu không được để trống");
            }
            else if (model.MatKhau.Length < 6)
            {
                ModelState.AddModelError("MatKhau", "Mật khẩu phải có ít nhất 6 ký tự");
            }

            if (ModelState.IsValid)
            {
                // Kiểm tra email đã tồn tại chưa
                var existingAccount = await db.TaiKhoans
                    .FirstOrDefaultAsync(t => t.Email == model.Email);

                if (existingAccount != null)
                {
                    ModelState.AddModelError("Email", "Email này đã được sử dụng");
                    ViewBag.VaiTros = await db.VaiTros.ToListAsync();
                    return View(model);
                }

                // Tạo mã người dùng mới
                var maxId = await db.TaiKhoans.MaxAsync(t => (int?)t.MaNguoiDung) ?? 0;
                var newId = maxId + 1;

                var taiKhoan = new TaiKhoan
                {
                    MaNguoiDung = newId,
                    TenNguoiDung = model.TenNguoiDung,
                    Email = model.Email,
                    MatKhau = MaHoaMatKhau.MaHoaMKSHA256(model.MatKhau ?? "", Guid.NewGuid().ToString().Substring(0, 10)),
                    SoDienThoai = model.SoDienThoai,
                    MaVaiTro = model.MaVaiTro,
                    HieuLuc = model.HieuLuc,
                    RandomKey = Guid.NewGuid().ToString().Substring(0, 10)
                };

                db.Add(taiKhoan);
                await db.SaveChangesAsync();

                TempData["SuccessMessage"] = "Tạo tài khoản thành công!";
                return RedirectToAction("Index");
            }

            ViewBag.VaiTros = await db.VaiTros.ToListAsync();
            return View(model);
        }


        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var taiKhoan = await db.TaiKhoans.FindAsync(id);
            if (taiKhoan == null)
            {
                return NotFound();
            }

            var viewModel = new TaiKhoanVM
            {
                MaNguoiDung = taiKhoan.MaNguoiDung,
                TenNguoiDung = taiKhoan.TenNguoiDung,
                Email = taiKhoan.Email,
                SoDienThoai = taiKhoan.SoDienThoai,
                MaVaiTro = taiKhoan.MaVaiTro ?? 0,
                HieuLuc = taiKhoan.HieuLuc ?? false,
                RandomKey = taiKhoan.RandomKey
            };

            ViewBag.VaiTros = await db.VaiTros.ToListAsync();
            return View(viewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TaiKhoanVM model)
        {
            if (id != model.MaNguoiDung)
            {
                return NotFound();
            }

            // Debug ModelState
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                TempData["ErrorMessage"] = $"Dữ liệu không hợp lệ: {string.Join(", ", errors)}";
                ViewBag.VaiTros = await db.VaiTros.ToListAsync();
                return View(model);
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var taiKhoan = await db.TaiKhoans.FirstOrDefaultAsync(t => t.MaNguoiDung == id);
                    if (taiKhoan == null)
                    {
                        return NotFound();
                    }

                    // Kiểm tra email đã tồn tại chưa (trừ tài khoản hiện tại)
                    var existingAccount = await db.TaiKhoans
                        .FirstOrDefaultAsync(t => t.Email == model.Email && t.MaNguoiDung != id);

                    if (existingAccount != null)
                    {
                        ModelState.AddModelError("Email", "Email này đã được sử dụng");
                        ViewBag.VaiTros = await db.VaiTros.ToListAsync();
                        return View(model);
                    }

                    taiKhoan.TenNguoiDung = model.TenNguoiDung;
                    taiKhoan.Email = model.Email;
                    taiKhoan.SoDienThoai = model.SoDienThoai;
                    taiKhoan.MaVaiTro = model.MaVaiTro;

                    db.Update(taiKhoan);
                    await db.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Cập nhật tài khoản thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TaiKhoanExists(model.MaNguoiDung))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Lỗi khi cập nhật tài khoản: {ex.Message}";
                    ViewBag.VaiTros = await db.VaiTros.ToListAsync();
                    return View(model);
                }
                return RedirectToAction("Index");
            }

            ViewBag.VaiTros = await db.VaiTros.ToListAsync();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, string? returnUrl = null)
        {
            try
            {
                var taiKhoan = await db.TaiKhoans.FindAsync(id);
                if (taiKhoan == null)
                {
                    return NotFound();
                }

                // Lưu trạng thái ban đầu trước khi đảo ngược
                var trangThaiBanDau = taiKhoan.HieuLuc ?? false;
                
                // Đảo ngược trạng thái (xử lý nullable bool)
                var trangThaiMoi = !trangThaiBanDau;
                taiKhoan.HieuLuc = trangThaiMoi;
                
                // Sử dụng Entry để đảm bảo Entity Framework tracking đúng
                db.Entry(taiKhoan).Property(x => x.HieuLuc).IsModified = true;
                var result = await db.SaveChangesAsync();

                // Hiển thị thông báo dựa trên trạng thái ban đầu
                var status = trangThaiBanDau ? "khóa" : "kích hoạt";
                TempData["SuccessMessage"] = $"Đã {status} tài khoản thành công! (Đã cập nhật {result} bản ghi)";

                // Redirect về trang hiện tại hoặc Index nếu không có returnUrl
                if (!string.IsNullOrEmpty(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi khi cập nhật tài khoản: {ex.Message}";
                
                // Redirect về trang hiện tại hoặc Index nếu không có returnUrl
                if (!string.IsNullOrEmpty(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                return RedirectToAction("Index");
            }
        }

        public async Task<IActionResult> Search(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("Index");
            }

            var taiKhoan = await db.TaiKhoans
                .Include(t => t.MaVaiTroNavigation)
                .FirstOrDefaultAsync(t => t.Email == email);

            if (taiKhoan == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy tài khoản với email này!";
                return RedirectToAction("Index");
            }

            var viewModel = new TaiKhoanVM
            {
                MaNguoiDung = taiKhoan.MaNguoiDung,
                TenNguoiDung = taiKhoan.TenNguoiDung,
                Email = taiKhoan.Email,
                SoDienThoai = taiKhoan.SoDienThoai,
                MaVaiTro = taiKhoan.MaVaiTro,
                TenVaiTro = taiKhoan.MaVaiTroNavigation?.TenVaiTro,
                HieuLuc = taiKhoan.HieuLuc ?? false,
                RandomKey = taiKhoan.RandomKey,
                Avatar = taiKhoan.Avartar,
                AvatarBase64 = taiKhoan.Avartar != null ? Convert.ToBase64String(taiKhoan.Avartar) : null
            };

            return View("Details", viewModel);
        }

        public async Task<IActionResult> ResetPassword(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var taiKhoan = await db.TaiKhoans.FindAsync(id);
            if (taiKhoan == null)
            {
                return NotFound();
            }

            return RedirectToAction("Details", new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(int id, string newPassword)
        {
            try
            {
                var taiKhoan = await db.TaiKhoans.FindAsync(id);
                if (taiKhoan == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy tài khoản!";
                    return RedirectToAction("Details", new { id });
                }

                if (string.IsNullOrEmpty(newPassword) || newPassword.Length < 6)
                {
                    TempData["ErrorMessage"] = "Mật khẩu mới phải có ít nhất 6 ký tự!";
                    return RedirectToAction("Details", new { id });
                }

                // Cập nhật mật khẩu
                taiKhoan.MatKhau = MaHoaMatKhau.MaHoaMKSHA256(newPassword, taiKhoan.RandomKey ?? Guid.NewGuid().ToString().Substring(0, 10));
                db.Update(taiKhoan);
                await db.SaveChangesAsync();

                TempData["SuccessMessage"] = "Đã reset mật khẩu thành công!";
                return RedirectToAction("Details", new { id });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi khi reset mật khẩu: {ex.Message}";
                return RedirectToAction("Details", new { id });
            }
        }

        private bool TaiKhoanExists(int id)
        {
            return db.TaiKhoans.Any(e => e.MaNguoiDung == id);
        }
    }
}
