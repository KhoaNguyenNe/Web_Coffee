using System;
using System.Linq;
 using System.Threading.Tasks;
 using Microsoft.AspNetCore.Mvc;
 using Microsoft.AspNetCore.Http;
 using Microsoft.EntityFrameworkCore;
 using Microsoft.AspNetCore.Mvc.Rendering;
 using WebBanCaPhe.Data;
 using WebBanCaPhe.ViewModels;

namespace WebBanCaPhe.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SanPhamController : Controller
    {
        private readonly QlbanCaPheContext db;

        public SanPhamController(QlbanCaPheContext context)
        {
            db = context;
        }


        public IActionResult Index(string? tenSP)
        {
            var query = db.SanPhams
                .Include(s => s.MaDanhMucNavigation)
                .Select(p => new SanPhamVM
                {
                    maSP = p.MaSanPham,
                    tenSP = p.TenSanPham ?? string.Empty,
                    donVi = p.DonVi ?? string.Empty,
                    donGia = (float)(p.DonGia ?? 0),
                    tenDanhMucChuaSP = p.MaDanhMucNavigation != null ? (p.MaDanhMucNavigation.TenDanhMuc ?? string.Empty) : string.Empty,
                    danhGia = (float)(p.DanhGia ?? 0),
                    imageData = p.ImageData
                });

            if (!string.IsNullOrWhiteSpace(tenSP))
            {
                var keyword = tenSP.Trim().ToLower();
                query = query.Where(x => (x.tenSP ?? string.Empty).ToLower().Contains(keyword));
            }

            ViewBag.tenSP = tenSP;
            var items = query.ToList();
            return View(items);
            
        }

        public IActionResult Create()
        {
            var danhMucVms = db.DanhMucs.AsNoTracking()
                .Select(p => new DanhMucVM
                {
                    maDanhMuc = p.MaDanhMuc,
                    tenDanhMuc = p.TenDanhMuc ?? string.Empty
                })
                .ToList();
            ViewBag.DanhMucItems = danhMucVms.Select(p => new SelectListItem
            {
                Value = p.maDanhMuc.ToString(),
                Text = p.tenDanhMuc
            }).ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(string tenSP, string donVi, int donGia, int maDanhMuc, string? moTaNgan, string? moTaChiTiet, int? soLuongTon, IFormFile? image)
        {
            if (string.IsNullOrWhiteSpace(tenSP))
            {
                ModelState.AddModelError(nameof(tenSP), "Tên sản phẩm không được để trống");
            }

            if (!ModelState.IsValid)
            {
                var danhMucVms = db.DanhMucs.AsNoTracking()
                    .Select(p => new DanhMucVM { maDanhMuc = p.MaDanhMuc, tenDanhMuc = p.TenDanhMuc ?? string.Empty })
                    .ToList();
                ViewBag.DanhMucItems = danhMucVms.Select(p => new SelectListItem
                {
                    Value = p.maDanhMuc.ToString(),
                    Text = p.tenDanhMuc
                }).ToList();
                return View();
            }

            byte[]? imageBytes = null;
            if (image != null && image.Length > 0)
            {
                using var ms = new System.IO.MemoryStream();
                image.CopyTo(ms);
                imageBytes = ms.ToArray();
            }

            var max = db.SanPhams.Max(s => (int?)s.MaSanPham) ?? 0;
            max++;

            var entity = new SanPham
            {
                MaSanPham = max,
                TenSanPham = tenSP,
                DonVi = donVi,
                DonGia = donGia,
                MaDanhMuc = maDanhMuc,
                ImageData = imageBytes,
                MoTaNgan = moTaNgan,
                MoTaChiTiet = moTaChiTiet,
                DanhGia = 0,
                SoLuongTon = soLuongTon ?? 0
            };

            db.SanPhams.Add(entity);
            db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var sp = db.SanPhams.Find(id);
            if (sp == null) return NotFound();

            var danhMucVms = db.DanhMucs.AsNoTracking()
                .Select(p => new DanhMucVM
                {
                    maDanhMuc = p.MaDanhMuc,
                    tenDanhMuc = p.TenDanhMuc ?? string.Empty
                })
                .ToList();
            ViewBag.DanhMucItems = danhMucVms.Select(p => new SelectListItem
            {
                Value = p.maDanhMuc.ToString(),
                Text = p.tenDanhMuc,
                Selected = sp.MaDanhMuc == p.maDanhMuc
            }).ToList();

             var vm = new SanPhamVM
             {
                 maSP = sp.MaSanPham,
                 tenSP = sp.TenSanPham ?? string.Empty,
                 donVi = sp.DonVi ?? string.Empty,
                 donGia = (float)(sp.DonGia ?? 0),
                 tenDanhMucChuaSP = sp.MaDanhMucNavigation?.TenDanhMuc ?? string.Empty,
                 danhGia = (float)(sp.DanhGia ?? 0),
                 imageData = sp.ImageData
             };
             ViewBag.moTaNgan = sp.MoTaNgan;
             ViewBag.moTaChiTiet = sp.MoTaChiTiet;
             ViewBag.soLuongTon = sp.SoLuongTon;

             return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, string tenSP, string donVi, int donGia, int maDanhMuc, string? moTaNgan, string? moTaChiTiet, int? soLuongTon, IFormFile? image)
        {
            var sp = db.SanPhams.Find(id);
            if (sp == null) return NotFound();

            if (string.IsNullOrWhiteSpace(tenSP))
            {
                ModelState.AddModelError(nameof(tenSP), "Tên sản phẩm không được để trống");
            }

            if (!ModelState.IsValid)
            {
                var danhMucVms = db.DanhMucs.AsNoTracking()
                    .Select(p => new DanhMucVM { maDanhMuc = p.MaDanhMuc, tenDanhMuc = p.TenDanhMuc ?? string.Empty })
                    .ToList();
                ViewBag.DanhMucItems = danhMucVms.Select(p => new SelectListItem
                {
                    Value = p.maDanhMuc.ToString(),
                    Text = p.tenDanhMuc,
                    Selected = maDanhMuc == p.maDanhMuc
                }).ToList();

                var vmInvalid = new SanPhamVM
                {
                    maSP = sp.MaSanPham,
                    tenSP = tenSP,
                    donVi = donVi,
                    donGia = donGia,
                    tenDanhMucChuaSP = sp.MaDanhMucNavigation?.TenDanhMuc ?? string.Empty,
                    danhGia = (float)(sp.DanhGia ?? 0),
                    imageData = sp.ImageData
                };
                ViewBag.moTaNgan = moTaNgan;
                ViewBag.moTaChiTiet = moTaChiTiet;
                ViewBag.soLuongTon = soLuongTon;
                return View(vmInvalid);
            }

            sp.TenSanPham = tenSP;
            sp.DonVi = donVi;
            sp.DonGia = donGia;
            sp.MaDanhMuc = maDanhMuc;
            sp.MoTaNgan = moTaNgan;
            sp.MoTaChiTiet = moTaChiTiet;
            sp.SoLuongTon = soLuongTon ?? 0;

            if (image != null && image.Length > 0)
            {
                using var ms = new System.IO.MemoryStream();
                image.CopyTo(ms);
                sp.ImageData = ms.ToArray();
            }

            db.SaveChanges();
            return RedirectToAction("Index");
        }

 
         public IActionResult Delete(int id)
        {
             var sp = db.SanPhams
                .Include(s => s.MaDanhMucNavigation)
                .FirstOrDefault(s => s.MaSanPham == id);
            if (sp == null) return NotFound();
             var vm = new SanPhamVM
             {
                 maSP = sp.MaSanPham,
                 tenSP = sp.TenSanPham ?? string.Empty,
                 donVi = sp.DonVi ?? string.Empty,
                 donGia = (float)(sp.DonGia ?? 0),
                 tenDanhMucChuaSP = sp.MaDanhMucNavigation?.TenDanhMuc ?? string.Empty,
                 danhGia = (float)(sp.DanhGia ?? 0),
                 imageData = sp.ImageData
             };
             return View(vm);
        }


        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var sp = db.SanPhams.Find(id);
            if (sp == null) return NotFound();
            
            try
            {
                db.SanPhams.Remove(sp);
                db.SaveChanges();
                TempData["SuccessMessage"] = $"Đã xóa sản phẩm '{sp.TenSanPham}' thành công.";
                return RedirectToAction("Index");
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("FOREIGN KEY constraint") == true)
            {
                TempData["ErrorMessage"] = $"Không thể xóa sản phẩm '{sp.TenSanPham}' vì sản phẩm này đang được sử dụng trong đơn hàng hoặc dữ liệu khác. Vui lòng kiểm tra và thử lại.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Có lỗi xảy ra khi xóa sản phẩm: {ex.Message}";
                return RedirectToAction("Index");
            }
        }
    }
}


