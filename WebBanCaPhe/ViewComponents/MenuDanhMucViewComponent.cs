using Microsoft.AspNetCore.Mvc;
using System.Linq;
using WebBanCaPhe.Data;
using WebBanCaPhe.ViewModels;

namespace WebBanCaPhe.ViewComponents
{
    public class MenuDanhMucViewComponent : ViewComponent
    {
        private readonly QlbanCaPheContext db;

        public MenuDanhMucViewComponent(QlbanCaPheContext context) => db = context;
    
        public IViewComponentResult Invoke()
        {
            try
            {
                var data = db.DanhMucs.Select(danhMuc => new MenuDoanhMucVM
                {
                    maDanhMuc = danhMuc.MaDanhMuc,
                    tenDanhMuc = danhMuc.TenDanhMuc ?? "",
                    moTa = danhMuc.MoTa ?? "",
                    imageData = danhMuc.ImageData ?? new byte[0],
                    soLuong = danhMuc.SanPhams.Count
                }).ToList();

                return View(data); // Mac dinh la return View("Default", data);
            }
            catch (Exception)
            {
                return View(new List<MenuDoanhMucVM>());
            }
        }
    }


}
