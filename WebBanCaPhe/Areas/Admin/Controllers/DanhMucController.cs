using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using WebBanCaPhe.Data;
using WebBanCaPhe.ViewModels;

namespace WebBanCaPhe.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DanhMucController : Controller
    {
        private readonly QlbanCaPheContext db;

        public DanhMucController(QlbanCaPheContext context)
        {
            db = context;
        }

        // GET: Admin/DanhMuc
        public IActionResult Index(string? q)
        {
            var query = db.DanhMucs.AsNoTracking()
                .Select(p => new DanhMucVM
                {
                    maDanhMuc = p.MaDanhMuc,
                    tenDanhMuc = p.TenDanhMuc ?? string.Empty,
                    imageData = p.ImageData
                });

            if (!string.IsNullOrWhiteSpace(q))
            {
                var keyword = q.Trim().ToLower();
                query = query.Where(p => (p.tenDanhMuc ?? string.Empty).ToLower().Contains(keyword));
            }

            ViewBag.q = q;
            var items = query.ToList();
            return View(items);
        }

        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(string tenDanhMuc, string? moTa, IFormFile? image)
        {
            if (string.IsNullOrWhiteSpace(tenDanhMuc))
            {
                ModelState.AddModelError(nameof(tenDanhMuc), "Tên danh mục không được để trống");
            }

            if (!ModelState.IsValid)
            {
                return View();
            }

            byte[]? imageBytes = null;
            if (image != null && image.Length > 0)
            {
                using var ms = new System.IO.MemoryStream();
                image.CopyTo(ms);
                imageBytes = ms.ToArray();
            }

            var max = db.DanhMucs.Max(p => (int?)p.MaDanhMuc) ?? 0;
            max++;

            var entity = new DanhMuc
            {
                MaDanhMuc = max,
                TenDanhMuc = tenDanhMuc,
                MoTa = moTa,
                ImageData = imageBytes
            };

            db.DanhMucs.Add(entity);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

 
        public IActionResult Edit(int id)
        {
            var dm = db.DanhMucs.Find(id);
            if (dm == null) return NotFound();
            var vm = new DanhMucVM { maDanhMuc = dm.MaDanhMuc, tenDanhMuc = dm.TenDanhMuc ?? string.Empty };
            ViewBag.moTa = dm.MoTa;
            ViewBag.imageData = dm.ImageData;
            return View(vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, string tenDanhMuc, string? moTa, IFormFile? image)
        {
            var dm = db.DanhMucs.Find(id);
            if (dm == null) return NotFound();

            if (string.IsNullOrWhiteSpace(tenDanhMuc))
            {
                ModelState.AddModelError(nameof(tenDanhMuc), "Tên danh mục không được để trống");
            }

            if (!ModelState.IsValid)
            {
                var vmInvalid = new DanhMucVM { maDanhMuc = dm.MaDanhMuc, tenDanhMuc = tenDanhMuc ?? string.Empty };
                ViewBag.moTa = moTa;
                ViewBag.imageData = dm.ImageData;
                return View(vmInvalid);
            }

            dm.TenDanhMuc = tenDanhMuc;
            dm.MoTa = moTa;
            if (image != null && image.Length > 0)
            {
                using var ms = new System.IO.MemoryStream();
                image.CopyTo(ms);
                dm.ImageData = ms.ToArray();
            }

            db.SaveChanges();
            return RedirectToAction("Index");
        }


        public IActionResult Delete(int id)
        {
            var dm = db.DanhMucs.Find(id);
            if (dm == null) return NotFound();
            var vm = new DanhMucVM { maDanhMuc = dm.MaDanhMuc, tenDanhMuc = dm.TenDanhMuc ?? string.Empty };
            ViewBag.moTa = dm.MoTa;
            ViewBag.imageData = dm.ImageData;
            return View(vm);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var dm = db.DanhMucs.Find(id);
            if (dm == null) return NotFound();
            var sanPhams = db.SanPhams.Where(p => p.MaDanhMuc == id).ToList();
            foreach (var p in sanPhams)
            {
                p.MaDanhMuc = null;
                p.MaDanhMucNavigation = null;
            }

            db.DanhMucs.Remove(dm);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}


