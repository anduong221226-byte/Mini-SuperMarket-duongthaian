using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models
{
    // Thực thể Chi tiết hóa đơn - ánh xạ bảng OrderDetails trong SQL Server
    [Table("OrderDetails")]
    public class OrderDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderDetailId { get; set; }

        // Khóa ngoại tới bảng Orders
        public int OrderId { get; set; }

        // Khóa ngoại tới bảng Products
        public int ProductId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Số lượng mua tối thiểu là 1!")]
        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; } // Đơn giá tại thời điểm bán

        [Column(TypeName = "decimal(18,2)")]
        public decimal LineTotal { get; set; } // = Quantity * UnitPrice

        [ForeignKey("OrderId")]
        [JsonIgnore] // Tránh lặp vòng khi serialize JSON
        public virtual Order? Order { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }
    }
}
