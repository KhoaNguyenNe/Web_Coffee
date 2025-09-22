using Microsoft.AspNetCore.Mvc;
using WebBanCaPhe.Data;
using WebBanCaPhe.ViewModels;

namespace WebBanCaPhe.ViewComponents
{
    public class DanhSachThanhPhoViewComponent : ViewComponent
    {
        private readonly QlbanCaPheContext db;

        public DanhSachThanhPhoViewComponent(QlbanCaPheContext context)
        {
            db = context;
        }

        public IViewComponentResult Invoke()
        {
            try
            {
                var cacThanhPho = db.ThanhPhos.Select(p => new ThanhPhoVM
                {
                    maThanhPho = p.MaThanhPho,
                    tenThanhPho = p.TenThanhPho ?? ""
                }).ToList();

                return View(cacThanhPho);
            }
            catch (Exception)
            {
                return View(new List<ThanhPhoVM>());
            }
        }
    }
}
