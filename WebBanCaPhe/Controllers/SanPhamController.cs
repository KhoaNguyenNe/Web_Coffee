using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanCaPhe.Data;
using WebBanCaPhe.ViewModels;

namespace WebBanCaPhe.Controllers
{
    public class SanPhamController : Controller
    {
        private readonly QlbanCaPheContext db;

        public SanPhamController(QlbanCaPheContext context)
        {
            db = context;
        }

        public IActionResult Index(int? maDanhMuc, int page = 1, int pageSize = 12)
        {
            try
            {
                var cacSanPham = db.SanPhams
                    .Include(p => p.MaDanhMucNavigation)
                    .AsQueryable();
                
                ViewBag.TenDanhMuc = null;

                if(maDanhMuc.HasValue)
                {
                    cacSanPham = cacSanPham.Where(p => p.MaDanhMuc == maDanhMuc.Value);
                    var tenDanhMuc = db.DanhMucs
                        .Where(p => p.MaDanhMuc == maDanhMuc.Value)
                        .Select(p => p.TenDanhMuc)
                        .FirstOrDefault();
                    ViewBag.TenDanhMuc = tenDanhMuc;
                }

                // Phân trang
                var totalItems = cacSanPham.Count();
                var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
           
                var sanPhamList = cacSanPham
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                
                var ketQua = sanPhamList.Select(p => new SanPhamVM
                {
                    maSP = p.MaSanPham,
                    tenSP = p.TenSanPham ?? "",
                    donGia = p.DonGia ?? 0,
                    donVi = p.DonVi ?? "",
                    danhGia = (float)(p.DanhGia ?? 0),
                    imageData = p.ImageData,
                    tenDanhMucChuaSP = p.MaDanhMucNavigation?.TenDanhMuc ?? ""
                });

                // Thông tin phân trang
                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = totalPages;
                ViewBag.PageSize = pageSize;
                ViewBag.TotalItems = totalItems;
                ViewBag.MaDanhMuc = maDanhMuc;

                try
                {
                    ViewBag.MaxGiaSanPham = db.SanPhams.Where(p => p.DonGia.HasValue).Max(p => p.DonGia) ?? 0;
                }
                catch
                {
                    ViewBag.MaxGiaSanPham = 0;
                }

                return View(ketQua);
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == -2) // Timeout
            {
                ViewBag.ErrorMessage = "Hệ thống đang quá tải. Vui lòng thử lại sau.";
                return View(new List<SanPhamVM>());
            }
            catch (Exception)
            {
                ViewBag.ErrorMessage = "Có lỗi xảy ra khi tải dữ liệu. Vui lòng thử lại.";
                return View(new List<SanPhamVM>());
            }
        }

        public IActionResult TimKiem(string? tenSanPham, string? tenDanhMuc, string? giaCanTim_min, string? giaCanTim_max, int page = 1, int pageSize = 12)
        {
            try
            {
                var cacSanPham = db.SanPhams
                    .Include(p => p.MaDanhMucNavigation)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(tenSanPham))
                {
                    cacSanPham = cacSanPham.Where(p => p.TenSanPham != null && p.TenSanPham.Contains(tenSanPham));
                }

                if (!string.IsNullOrEmpty(tenDanhMuc))
                {
                    cacSanPham = cacSanPham.Where(p => p.MaDanhMucNavigation != null && p.MaDanhMucNavigation.TenDanhMuc != null && p.MaDanhMucNavigation.TenDanhMuc.Contains(tenDanhMuc));
                }    

                if(!string.IsNullOrEmpty(giaCanTim_min) && !string.IsNullOrEmpty(giaCanTim_max))
                {
                    int min = int.Parse(giaCanTim_min.Replace(".", "").Replace("₫", "").Trim());
                    int max = int.Parse(giaCanTim_max.Replace(".", "").Replace("₫", "").Trim());

                    cacSanPham = cacSanPham.Where(p => p.DonGia >= min && p.DonGia <= max);
                }

                // Thêm phân trang
                var totalItems = cacSanPham.Count();
                var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
                
                var sanPhamList = cacSanPham
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                
                var ketQua = sanPhamList.Select(p => new SanPhamVM
                {
                    maSP = p.MaSanPham,
                    tenSP = p.TenSanPham ?? "",
                    donGia = p.DonGia ?? 0,
                    donVi = p.DonVi ?? "",
                    danhGia = (float)(p.DanhGia ?? 0),
                    imageData = p.ImageData,
                    tenDanhMucChuaSP = p.MaDanhMucNavigation?.TenDanhMuc ?? ""
                });

                // Thông tin phân trang
                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = totalPages;
                ViewBag.PageSize = pageSize;
                ViewBag.TotalItems = totalItems;
                ViewBag.TenSanPham = tenSanPham;
                ViewBag.TenDanhMuc = tenDanhMuc;
                ViewBag.GiaCanTim_Min = giaCanTim_min;
                ViewBag.GiaCanTim_Max = giaCanTim_max;

                try
                {
                    ViewBag.MaxGiaSanPham = db.SanPhams.Where(p => p.DonGia.HasValue).Max(p => p.DonGia) ?? 0;
                }
                catch
                {
                    ViewBag.MaxGiaSanPham = 0;
                }

                return View(ketQua);
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == -2) // Timeout
            {
                ViewBag.ErrorMessage = "Hệ thống đang quá tải. Vui lòng thử lại sau.";
                return View(new List<SanPhamVM>());
            }
            catch (Exception)
            {
                ViewBag.ErrorMessage = "Có lỗi xảy ra khi tìm kiếm. Vui lòng thử lại.";
                return View(new List<SanPhamVM>());
            }
        }

        public IActionResult ChiTietSanPham(int? maSanPham)
        {
            var data = db.SanPhams.Include(p => p.MaDanhMucNavigation)
                .SingleOrDefault(p => p.MaSanPham == maSanPham);

            var sanPham = new SanPhamVM
            {
                maSP = data.MaSanPham,
                tenSP = data.TenSanPham ?? "",
                donGia = data.DonGia ?? 0,
                donVi = data.DonVi ?? "",
                danhGia = (float)(data.DanhGia ?? 0),
                imageData = data.ImageData,
                tenDanhMucChuaSP = data.MaDanhMucNavigation?.TenDanhMuc ?? ""
            };

            var ketQua = new ChiTietSanPhamVM
            {
                sanPham = sanPham,
                moTaNgan = data.MoTaNgan ?? "",
                moTaChiTiet = data.MoTaChiTiet ?? "",
                soLuongTon = data.SoLuongTon ?? 0
            };

            var spCungDanhMucData = db.SanPhams
                .Include(p => p.MaDanhMucNavigation)
                .Where(p => p.MaDanhMuc == data.MaDanhMuc && p.MaSanPham != maSanPham)
                .OrderByDescending(p => p.DonGia)
                .Take(6)
                .ToList();

            List<SanPhamVM> spCungDanhMuc = spCungDanhMucData.Select(p => new SanPhamVM
            {
                maSP = p.MaSanPham,
                tenSP = p.TenSanPham ?? "",
                donGia = p.DonGia ?? 0,
                donVi = p.DonVi ?? "",
                danhGia = (float)(p.DanhGia ?? 0),
                imageData = p.ImageData,
                tenDanhMucChuaSP = data.MaDanhMucNavigation?.TenDanhMuc ?? ""
            }).ToList();

            ketQua.sanPhamCungDanhMuc = spCungDanhMuc;

            return View(ketQua);
        }
    }
}
