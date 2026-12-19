using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Services;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // /api/orders
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class OrdersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public OrdersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // POST /api/orders/checkout  (FormPOS thanh toán)
        // Bản đơn giản của Buổi 4: trừ tồn kho + cộng điểm + ghi nhận hóa đơn trong bộ nhớ.
        // Buổi 5 sẽ làm lại bằng SqlTransaction (ACID) và lưu hóa đơn vào SQL Server.
        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequest req)
        {
            if (req.Items == null || req.Items.Count == 0)
                return BadRequest(new { message = "Giỏ hàng đang trống!" });

            // Gộp các dòng trùng sản phẩm
            var wanted = req.Items
                .GroupBy(i => i.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
                .ToList();

            if (wanted.Any(w => w.Quantity <= 0))
                return BadRequest(new { message = "Số lượng phải lớn hơn 0!" });

            var ids = wanted.Select(w => w.ProductId).ToList();
            var products = await _context.Products.Where(p => ids.Contains(p.ProductId)).ToListAsync();

            decimal total = 0;
            var lines = new List<OrderLineRecord>();
            foreach (var w in wanted)
            {
                var product = products.FirstOrDefault(p => p.ProductId == w.ProductId);
                if (product == null)
                    return BadRequest(new { message = $"Sản phẩm ID = {w.ProductId} không tồn tại!" });
                if (product.StockQuantity < w.Quantity)
                    return BadRequest(new { message = $"Sản phẩm \"{product.ProductName}\" chỉ còn {product.StockQuantity} trong kho!" });

                product.StockQuantity -= w.Quantity;
                total += product.Price * w.Quantity; // Dùng giá trên Server, không tin giá client gửi lên
                lines.Add(new OrderLineRecord { ProductId = product.ProductId, ProductName = product.ProductName, Quantity = w.Quantity });
            }

            // Tích điểm: 1 điểm / 10.000 đ (nếu có SĐT khách hàng thân thiết)
            if (!string.IsNullOrWhiteSpace(req.CustomerPhone))
            {
                var phone = req.CustomerPhone.Trim();
                var customer = await _context.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == phone);
                if (customer != null) customer.RewardPoints += (int)(total / 10000m);
            }

            await _context.SaveChangesAsync();

            int orderId = OrderStore.Add(new OrderRecord
            {
                CreatedAt = DateTime.Now,
                Cashier = User.Identity?.Name ?? req.CashierUsername ?? string.Empty,
                Total = total,
                Lines = lines
            });

            return Ok(new { orderId, total });
        }
    }

    public class CheckoutRequest
    {
        public string? CashierUsername { get; set; }
        public string? CustomerPhone { get; set; }
        public List<CheckoutItem> Items { get; set; } = new();
    }

    public class CheckoutItem
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; } // Chỉ để tham khảo, Server tính lại theo giá trong CSDL
    }
}
