using System.ComponentModel.DataAnnotations;

namespace WebBanCaPhe.Areas.Admin.Models
{
    public class TaiKhoanVM
    {
        // Thuộc tính hiển thị
        public int MaNguoiDung { get; set; }
        
        [Required(ErrorMessage = "Tên người dùng không được để trống")]
        [StringLength(100, ErrorMessage = "Tên người dùng không được vượt quá 100 ký tự")]
        public string? TenNguoiDung { get; set; }
        
        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [StringLength(100, ErrorMessage = "Email không được vượt quá 100 ký tự")]
        public string? Email { get; set; }
        
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [StringLength(10, ErrorMessage = "Số điện thoại không được vượt quá 10 ký tự")]
        public string? SoDienThoai { get; set; }
        
        [Required(ErrorMessage = "Vai trò không được để trống")]
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn vai trò")]
        public int? MaVaiTro { get; set; }
        
        public string? TenVaiTro { get; set; }
        public bool HieuLuc { get; set; }
        public string? RandomKey { get; set; }
        public byte[]? Avatar { get; set; }
        public string? AvatarBase64 { get; set; }
        
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
        public string? MatKhau { get; set; }
    }
}
