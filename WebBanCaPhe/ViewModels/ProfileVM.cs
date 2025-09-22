using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace WebBanCaPhe.ViewModels
{
    public class ProfileVM
    {
        [MaxLength(100, ErrorMessage ="Nhập tối đa 100 ký tự")]
        public string? tenNguoiDung { get; set; }

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string? Email { get; set; }

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string? SoDienThoai { get; set; }

        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage ="Nhập tối thiểu 6 ký tự")]
        public string? NewPassword { get; set; }

        [Display(Name = "Avatar")]
        public IFormFile? AvatarFile { get; set; }

        public string? AvatarBase64 { get; set; }
    }
}
