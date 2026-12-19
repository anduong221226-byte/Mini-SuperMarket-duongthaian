using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models
{
    // Thực thể Hóa đơn bán lẻ - ánh xạ bảng Orders trong SQL Server
    [Table("Orders")]
    public class Order
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderId { get; set; }

        [Required]
        [StringLength(50)]
        public string OrderCode { get; set; } = string.Empty; // Mã in trên hóa đơn, VD: HD20261001-001 (Unique)

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Khóa ngoại tới bảng Customers
        public int CustomerId { get; set; }

        [Required]
        [StringLength(50)]
        public string CashierUsername { get; set; } = string.Empty; // Thu ngân lập hóa đơn

        public int TotalItems { get; set; } // Tổng số lượng món hàng

        [Column(TypeName = "decimal(18,2)")]
        public decimal FinalAmount { get; set; } // Tổng tiền thanh toán

        public int RewardPoints { get; set; } = 0; // Điểm thưởng cộng cho khách từ hóa đơn này

        [ForeignKey("CustomerId")]
        public virtual Customer? Customer { get; set; }

        // Quan hệ 1 - N: Một hóa đơn có nhiều dòng chi tiết
        public virtual ICollection<OrderDetail>? OrderDetails { get; set; }
    }
}
