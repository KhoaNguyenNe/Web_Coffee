using System.ComponentModel.DataAnnotations;

namespace WebBanCaPhe.ViewModels
{
    public class DangNhapVM
    {
        [Required(ErrorMessage = "Vui lòng nhập đầy đủ thông tin email")]
        [EmailAddress(ErrorMessage = "Vui lòng nhập đúng định dạng email")]
        [MaxLength(100, ErrorMessage = "Chỉ nhập tối đa 100 ký tự")]
        public string email { get; set; }

        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Vui lòng nhập password")]
        [MaxLength(100, ErrorMessage = "Chỉ được nhập tối đa 100 ký tự")]
        [MinLength(6, ErrorMessage = "Nhập tối thiểu 6 ký tự")]
        public string password { get; set; }

    }
}
