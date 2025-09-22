using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using WebBanCaPhe.Data;

namespace WebBanCaPhe.ViewModels
{
    public class ThanhPhoVM
    {
        public int maThanhPho { get; set; }
        public string tenThanhPho { get; set; } = string.Empty;
    }

    public class DiaChiVM
    {
        public int maDiaChi { get; set; }

        [DisplayName("Tên người nhận")]
        [Required(ErrorMessage = "Vui lòng điền tên")]
        [MinLength(2, ErrorMessage = "Vui lòng điền tên với ít nhất 2 ký tự")]
        [MaxLength(100, ErrorMessage = "Chỉ điền tối đa 100 ký tự")]
        public string tenNguoiNhan { get; set; } = string.Empty;

        [DisplayName("Số điện thoại")]
        [Required(ErrorMessage = "Vui lòng điền số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [MinLength(10, ErrorMessage = "Số điện thoại phải có ít nhất 10 số")]
        public string soDienThoai { get; set; } = string.Empty;

        [DisplayName("Địa chỉ")]
        [Required(ErrorMessage = "Vui lòng điền địa chỉ")]
        [MaxLength(255, ErrorMessage = "Địa chỉ không được quá 255 ký tự")]
        public string diaChi { get; set; } = string.Empty;

        [DisplayName("Thành phố")]
        [Required(ErrorMessage = "Vui lòng chọn thành phố")]
        public string tenThanhPho { get; set; } = string.Empty;
    }

    public class ShipPageVM
    {
        public IEnumerable<DiaChiVM> DanhSachDiaChi { get; set; } = new List<DiaChiVM>();
        public DiaChiVM DiaChiMoi { get; set; } = new DiaChiVM();
    }
}
