using System.ComponentModel.DataAnnotations;

namespace WebBanCaPhe.ViewModels
{
    public class DangKyVM
    {

        [Required(ErrorMessage ="Vui lòng nhập đầy đủ thông tin email")]
        [EmailAddress(ErrorMessage = "Chưa nhập đúng định dạng email nhé")]
        [MaxLength(100, ErrorMessage = "Chỉ được nhập tối đa 100 ký tự")]
        public string email { get; set; }


        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Vui lòng nhập password")]
        [MaxLength(100, ErrorMessage = "Chỉ được nhập tối đa 100 ký tự")]
        [MinLength(6, ErrorMessage = "Mật khẩu nhập tối thiểu 6 ký tự")]
        public string password { get; set; }

        [DataType(DataType.Password)]
        [Compare("password", ErrorMessage = "Mật khẩu nhập lại không khớp")]
        public string confirmPassword { get; set; }
    }
}
