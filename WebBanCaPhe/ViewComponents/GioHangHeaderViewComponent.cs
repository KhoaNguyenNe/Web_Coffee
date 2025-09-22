using Microsoft.AspNetCore.Mvc;
using WebBanCaPhe.Helpers;
using WebBanCaPhe.ViewModels;

namespace WebBanCaPhe.ViewComponents
{
    public class GioHangHeaderViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            List<GioHangVM> GioHang = HttpContext.Session.Get<List<GioHangVM>>(Settings.gioHangKey) ?? new List<GioHangVM>();
            PhieuGiamGiaVM phieuGiamGia = HttpContext.Session.Get<PhieuGiamGiaVM>(Settings.phieuGiamGiaKey) ?? new PhieuGiamGiaVM();

            ViewBag.tienShip = Settings.tienShip;

            if(GioHang != null && GioHang.Count >= 1)
            {
                var tongTienTatCa = GioHang.Sum(p => p.thanhTien) + Settings.tienShip;
                var soTienGiam = TinhToanGiamGia(phieuGiamGia, tongTienTatCa);
                
                ViewBag.soTienGiam = soTienGiam;
                ViewBag.tongTienSauGiam = tongTienTatCa - soTienGiam;
                
                return View(new GioHangHeaderVM
                {
                    gioHangVM = GioHang,
                    soLuong = GioHang.Count(),
                    tongTien = GioHang.Sum(p => p.thanhTien)
                }) ;
            }

            return View(new GioHangHeaderVM
            {
                gioHangVM = GioHang,
                soLuong = 0,
                tongTien = 0
            });
        }

        private double TinhToanGiamGia(PhieuGiamGiaVM phieuGiamGia, double tongTienTatCa)
        {
            if (phieuGiamGia == null || phieuGiamGia.MaPgg == 0)
                return 0;

            if (phieuGiamGia.DonToiThieu > tongTienTatCa)
                return 0;

            double soTienGiam = 0;

            if (phieuGiamGia.kieuGiam == "Giảm giá trực tiếp")
            {
                soTienGiam = phieuGiamGia.MucGiam;
            }
            else if (phieuGiamGia.kieuGiam == "Giảm phần trăm")
            {
                soTienGiam = (tongTienTatCa * phieuGiamGia.MucGiam) / 100;
            }

            if (soTienGiam > phieuGiamGia.GiamToiDa)
            {
                soTienGiam = phieuGiamGia.GiamToiDa;
            }

            if (soTienGiam > tongTienTatCa)
            {
                soTienGiam = tongTienTatCa;
            }

            return soTienGiam;
        }
    }
}
