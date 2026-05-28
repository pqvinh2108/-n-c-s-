
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalonHair.Models
{
    public class Order
    {
        public int Id { get; set; }

        // ===== FK mới =====
        [Display(Name = "Khách hàng")]
        public int? CustomerId { get; set; }

        [ForeignKey("CustomerId")]
        public Customer? Customer { get; set; }

        // ===== Giữ field cũ để tránh lỗi =====
        [Display(Name = "Tên khách hàng")]
        [Required(ErrorMessage = "Vui lòng nhập tên")]
        public required string CustomerName { get; set; }

        [Display(Name = "Số điện thoại")]
        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        public required string Phone { get; set; }

        [Display(Name = "Địa chỉ nhận hàng")]
        [Required(ErrorMessage = "Vui lòng nhập địa chỉ")]
        public required string Address { get; set; }

        [Display(Name = "Ngày đặt")]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Display(Name = "Tổng tiền")]
        public double TotalAmount { get; set; }

        // ===== Loyalty Points and Discount =====
        [Display(Name = "Điểm tích lũy nhận")]
        public int PointsEarned { get; set; } = 0;

        [Display(Name = "Điểm tích lũy đã dùng")]
        public int PointsUsed { get; set; } = 0;

        [Display(Name = "Số tiền giảm giá")]
        public double DiscountAmount { get; set; } = 0;

        [Display(Name = "Tổng thanh toán")]
        public double FinalAmount { get; set; } = 0;

        // Navigation
        public List<OrderDetail> OrderDetails { get; set; } = new();
    }
}
