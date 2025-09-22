using System.ComponentModel.DataAnnotations;

namespace WebBanCaPhe.Areas.Admin.Models
{
    public class KhuyenMaiVM
    {
        public int MaPgg { get; set; }

        [Required(ErrorMessage = "Tên khuyến mãi không được để trống")]
        [StringLength(255, ErrorMessage = "Tên khuyến mãi tối đa 255 ký tự")]
        public string? TenPgg { get; set; }

        [Display(Name = "Ngày bắt đầu")]
        public DateTime? NgayBatDau { get; set; }

        [Display(Name = "Ngày hết hạn")]
        public DateTime? NgayHetHan { get; set; }

        [Display(Name = "Kiểu giảm")]
        [Required(ErrorMessage = "Vui lòng chọn kiểu giảm")]
        public int? MaKieuGiam { get; set; }

        [Display(Name = "Số lượng")]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng không hợp lệ")]
        public int? SoLuong { get; set; }

        [Display(Name = "Đơn tối thiểu")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá trị không hợp lệ")]
        public double? DonToiThieu { get; set; }

        [Display(Name = "Giảm tối đa")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá trị không hợp lệ")]
        public double? GiamToiDa { get; set; }

        [Display(Name = "Mức giảm")]
        [Range(0.0, double.MaxValue, ErrorMessage = "Mức giảm phải > 0")]
        public double? MucGiam { get; set; }
        public string? TenKieuGiam { get; set; }
    }
}


