using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Services;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // /api/reports
    [ApiController]
    [Authorize(Roles = "Admin")] // Dữ liệu tài chính: chỉ Admin (lớp bảo vệ thứ 2 sau khi ẩn nút trên Sidebar)
    public class ReportsController : ControllerBase
    {
        // GET /api/reports/quick?date=2026-12-19
        [HttpGet("quick")]
        public IActionResult Quick([FromQuery] DateTime? date)
        {
            var day = (date ?? DateTime.Today).Date;
            var orders = OrderStore.ByDate(day);

            string? best = orders
                .SelectMany(o => o.Lines)
                .GroupBy(l => l.ProductName)
                .OrderByDescending(g => g.Sum(l => l.Quantity))
                .Select(g => g.Key)
                .FirstOrDefault();

            return Ok(new
            {
                totalOrders = orders.Count,
                totalRevenue = orders.Sum(o => o.Total),
                bestSeller = best
            });
        }
    }
}
