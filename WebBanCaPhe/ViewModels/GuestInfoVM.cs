using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace WebBanCaPhe.ViewModels
{
    public class GuestInfoVM
    {
        [Required(ErrorMessage = "Vui lòng nhập tên đầy đủ")]
        [MaxLength(100, ErrorMessage = "Nhập tối đa 100 ký tự")]
        public string? tenNguoiDung { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string? SoDienThoai { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Nhập tối thiểu 6 ký tự")]
        public string? NewPassword { get; set; }

        [Display(Name = "Avatar")]
        public IFormFile? AvatarFile { get; set; }
    }
}


