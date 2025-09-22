using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanCaPhe.Data;
using WebBanCaPhe.Areas.Admin.Models;

namespace WebBanCaPhe.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Quản trị viên")]
    public class KhuyenMaiController : Controller
    {
        private readonly QlbanCaPheContext db;

        public KhuyenMaiController(QlbanCaPheContext context)
        {
            db = context;
        }

        // GET: Admin/KhuyenMai
        public async Task<IActionResult> Index(string? tenPgg, int? maKieuGiam, DateTime? ngayBatDau, DateTime? ngayHetHan)
        {
            var query = db.PhieuGiamGia.Include(p => p.MaKieuGiamNavigation).AsQueryable();

            // Áp dụng bộ lọc tìm kiếm
            if (!string.IsNullOrEmpty(tenPgg))
            {
                query = query.Where(p => p.TenPgg != null && p.TenPgg.Contains(tenPgg));
            }

            if (maKieuGiam.HasValue)
            {
                query = query.Where(p => p.MaKieuGiam == maKieuGiam.Value);
            }

            if (ngayBatDau.HasValue)
            {
                query = query.Where(p => p.NgayBatDau >= DateOnly.FromDateTime(ngayBatDau.Value));
            }

            if (ngayHetHan.HasValue)
            {
                query = query.Where(p => p.NgayHetHan <= DateOnly.FromDateTime(ngayHetHan.Value));
            }

            var phieuGiamGia = await query.OrderByDescending(p => p.MaPgg).ToListAsync();

            var viewModel = new List<KhuyenMaiVM>();
            foreach (var pgg in phieuGiamGia)
            {
                viewModel.Add(new KhuyenMaiVM
                {
                    MaPgg = pgg.MaPgg,
                    TenPgg = pgg.TenPgg,
                    NgayBatDau = pgg.NgayBatDau?.ToDateTime(TimeOnly.MinValue),
                    NgayHetHan = pgg.NgayHetHan?.ToDateTime(TimeOnly.MinValue),
                    MaKieuGiam = pgg.MaKieuGiam,
                    TenKieuGiam = pgg.MaKieuGiamNavigation?.TenKieuGiam,
                    SoLuong = pgg.SoLuong,
                    DonToiThieu = pgg.DonToiThieu,
                    GiamToiDa = pgg.GiamToiDa,
                    MucGiam = pgg.MucGiam
                });
            }

            ViewBag.SearchParams = new { tenPgg, maKieuGiam, ngayBatDau, ngayHetHan };
            ViewBag.KieuGiams = await db.KieuGiams.ToListAsync();

            return View(viewModel);
        }

        // GET: Admin/KhuyenMai/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var phieuGiamGia = await db.PhieuGiamGia
                .Include(p => p.MaKieuGiamNavigation)
                .FirstOrDefaultAsync(m => m.MaPgg == id);

            if (phieuGiamGia == null)
            {
                return NotFound();
            }

            var viewModel = new KhuyenMaiVM
            {
                MaPgg = phieuGiamGia.MaPgg,
                TenPgg = phieuGiamGia.TenPgg,
                NgayBatDau = phieuGiamGia.NgayBatDau?.ToDateTime(TimeOnly.MinValue),
                NgayHetHan = phieuGiamGia.NgayHetHan?.ToDateTime(TimeOnly.MinValue),
                MaKieuGiam = phieuGiamGia.MaKieuGiam,
                TenKieuGiam = phieuGiamGia.MaKieuGiamNavigation?.TenKieuGiam,
                SoLuong = phieuGiamGia.SoLuong,
                DonToiThieu = phieuGiamGia.DonToiThieu,
                GiamToiDa = phieuGiamGia.GiamToiDa,
                MucGiam = phieuGiamGia.MucGiam
            };

            return View(viewModel);
        }

        // GET: Admin/KhuyenMai/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.KieuGiams = await db.KieuGiams.ToListAsync();
            return View();
        }

        // POST: Admin/KhuyenMai/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(KhuyenMaiVM model)
        {
            // Validation bổ sung
            if (model.NgayBatDau.HasValue && model.NgayHetHan.HasValue)
            {
                if (model.NgayBatDau >= model.NgayHetHan)
                {
                    ModelState.AddModelError("NgayHetHan", "Ngày hết hạn phải sau ngày bắt đầu");
                }
            }

            if (ModelState.IsValid)
            {
                // Tạo mã phiếu giảm giá mới
                var maxId = await db.PhieuGiamGia.MaxAsync(p => (int?)p.MaPgg) ?? 0;
                var newId = maxId + 1;

                var phieuGiamGia = new PhieuGiamGium
                {
                    MaPgg = newId,
                    TenPgg = model.TenPgg,
                    NgayBatDau = model.NgayBatDau.HasValue ? DateOnly.FromDateTime(model.NgayBatDau.Value) : null,
                    NgayHetHan = model.NgayHetHan.HasValue ? DateOnly.FromDateTime(model.NgayHetHan.Value) : null,
                    MaKieuGiam = model.MaKieuGiam,
                    SoLuong = model.SoLuong,
                    DonToiThieu = model.DonToiThieu,
                    GiamToiDa = model.GiamToiDa,
                    MucGiam = model.MucGiam
                };

                db.Add(phieuGiamGia);
                await db.SaveChangesAsync();

                TempData["SuccessMessage"] = "Tạo khuyến mãi thành công!";
                return RedirectToAction("Index");
            }

            ViewBag.KieuGiams = await db.KieuGiams.ToListAsync();
            return View(model);
        }

        // GET: Admin/KhuyenMai/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var phieuGiamGia = await db.PhieuGiamGia.FindAsync(id);
            if (phieuGiamGia == null)
            {
                return NotFound();
            }

            var viewModel = new KhuyenMaiVM
            {
                MaPgg = phieuGiamGia.MaPgg,
                TenPgg = phieuGiamGia.TenPgg,
                NgayBatDau = phieuGiamGia.NgayBatDau?.ToDateTime(TimeOnly.MinValue),
                NgayHetHan = phieuGiamGia.NgayHetHan?.ToDateTime(TimeOnly.MinValue),
                MaKieuGiam = phieuGiamGia.MaKieuGiam,
                SoLuong = phieuGiamGia.SoLuong,
                DonToiThieu = phieuGiamGia.DonToiThieu,
                GiamToiDa = phieuGiamGia.GiamToiDa,
                MucGiam = phieuGiamGia.MucGiam
            };

            ViewBag.KieuGiams = await db.KieuGiams.ToListAsync();
            return View(viewModel);
        }

        // POST: Admin/KhuyenMai/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, KhuyenMaiVM model)
        {
            if (id != model.MaPgg)
            {
                return NotFound();
            }

            // Validation bổ sung
            if (model.NgayBatDau.HasValue && model.NgayHetHan.HasValue)
            {
                if (model.NgayBatDau >= model.NgayHetHan)
                {
                    ModelState.AddModelError("NgayHetHan", "Ngày hết hạn phải sau ngày bắt đầu");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var phieuGiamGia = await db.PhieuGiamGia.FirstOrDefaultAsync(p => p.MaPgg == id);
                    if (phieuGiamGia == null)
                    {
                        return NotFound();
                    }

                    phieuGiamGia.TenPgg = model.TenPgg;
                    phieuGiamGia.NgayBatDau = model.NgayBatDau.HasValue ? DateOnly.FromDateTime(model.NgayBatDau.Value) : null;
                    phieuGiamGia.NgayHetHan = model.NgayHetHan.HasValue ? DateOnly.FromDateTime(model.NgayHetHan.Value) : null;
                    phieuGiamGia.MaKieuGiam = model.MaKieuGiam;
                    phieuGiamGia.SoLuong = model.SoLuong;
                    phieuGiamGia.DonToiThieu = model.DonToiThieu;
                    phieuGiamGia.GiamToiDa = model.GiamToiDa;
                    phieuGiamGia.MucGiam = model.MucGiam;

                    db.Update(phieuGiamGia);
                    await db.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Cập nhật khuyến mãi thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PhieuGiamGiaExists(model.MaPgg))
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
                    TempData["ErrorMessage"] = $"Lỗi khi cập nhật khuyến mãi: {ex.Message}";
                    ViewBag.KieuGiams = await db.KieuGiams.ToListAsync();
                    return View(model);
                }
                return RedirectToAction("Index");
            }

            ViewBag.KieuGiams = await db.KieuGiams.ToListAsync();
            return View(model);
        }

        // GET: Admin/KhuyenMai/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var phieuGiamGia = await db.PhieuGiamGia
                .Include(p => p.MaKieuGiamNavigation)
                .FirstOrDefaultAsync(m => m.MaPgg == id);

            if (phieuGiamGia == null)
            {
                return NotFound();
            }

            var viewModel = new KhuyenMaiVM
            {
                MaPgg = phieuGiamGia.MaPgg,
                TenPgg = phieuGiamGia.TenPgg,
                NgayBatDau = phieuGiamGia.NgayBatDau?.ToDateTime(TimeOnly.MinValue),
                NgayHetHan = phieuGiamGia.NgayHetHan?.ToDateTime(TimeOnly.MinValue),
                MaKieuGiam = phieuGiamGia.MaKieuGiam,
                TenKieuGiam = phieuGiamGia.MaKieuGiamNavigation?.TenKieuGiam,
                SoLuong = phieuGiamGia.SoLuong,
                DonToiThieu = phieuGiamGia.DonToiThieu,
                GiamToiDa = phieuGiamGia.GiamToiDa,
                MucGiam = phieuGiamGia.MucGiam
            };

            return View(viewModel);
        }

        // POST: Admin/KhuyenMai/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var phieuGiamGia = await db.PhieuGiamGia.FindAsync(id);
                if (phieuGiamGia != null)
                {
                    db.PhieuGiamGia.Remove(phieuGiamGia);
                    await db.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Xóa khuyến mãi thành công!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Không tìm thấy khuyến mãi để xóa!";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi khi xóa khuyến mãi: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Search(string tenPgg)
        {
            if (string.IsNullOrEmpty(tenPgg))
            {
                return RedirectToAction("Index");
            }

            var phieuGiamGia = await db.PhieuGiamGia
                .Include(p => p.MaKieuGiamNavigation)
                .FirstOrDefaultAsync(p => p.TenPgg == tenPgg);

            if (phieuGiamGia == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy khuyến mãi với tên này!";
                return RedirectToAction("Index");
            }

            var viewModel = new KhuyenMaiVM
            {
                MaPgg = phieuGiamGia.MaPgg,
                TenPgg = phieuGiamGia.TenPgg,
                NgayBatDau = phieuGiamGia.NgayBatDau?.ToDateTime(TimeOnly.MinValue),
                NgayHetHan = phieuGiamGia.NgayHetHan?.ToDateTime(TimeOnly.MinValue),
                MaKieuGiam = phieuGiamGia.MaKieuGiam,
                TenKieuGiam = phieuGiamGia.MaKieuGiamNavigation?.TenKieuGiam,
                SoLuong = phieuGiamGia.SoLuong,
                DonToiThieu = phieuGiamGia.DonToiThieu,
                GiamToiDa = phieuGiamGia.GiamToiDa,
                MucGiam = phieuGiamGia.MucGiam
            };

            return View("Details", viewModel);
        }

        private bool PhieuGiamGiaExists(int id)
        {
            return db.PhieuGiamGia.Any(e => e.MaPgg == id);
        }
    }
}