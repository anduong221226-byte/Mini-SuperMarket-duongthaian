using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // /api/products
    [ApiController]
    [Authorize(Roles = "Admin,Cashier,Warehouse")] // Xem / tra mã vạch: nhân viên; thêm-sửa-xóa: Admin, Warehouse (bên dưới)
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context)
        {
            _context = context;
        }

        // GET /api/products
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Products.AsNoTracking()
                .OrderBy(p => p.ProductId)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.Price,
                    p.StockQuantity,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : null
                })
                .ToListAsync();
            return Ok(list);
        }

        // GET /api/products/barcode/{barcode}  (FormPOS quét mã vạch)
        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            var p = await _context.Products.AsNoTracking()
                .Where(x => x.Barcode == barcode)
                .Select(x => new
                {
                    x.ProductId,
                    x.Barcode,
                    x.ProductName,
                    x.Price,
                    x.StockQuantity,
                    x.CategoryId,
                    CategoryName = x.Category != null ? x.Category.CategoryName : null
                })
                .FirstOrDefaultAsync();
            if (p == null) return NotFound(new { message = "Không tìm thấy sản phẩm có mã vạch này!" });
            return Ok(p);
        }

        // POST /api/products
        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] ProductRequest req)
        {
            if (!await _context.Categories.AnyAsync(c => c.CategoryId == req.CategoryId))
                return BadRequest(new { message = "Nhóm hàng không tồn tại!" });
            if (await _context.Products.AnyAsync(p => p.Barcode == req.Barcode))
                return Conflict(new { message = "Mã vạch đã tồn tại!" });

            var product = new Product
            {
                Barcode = req.Barcode,
                ProductName = req.ProductName,
                Price = req.Price,
                StockQuantity = req.StockQuantity,
                CategoryId = req.CategoryId
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return Ok(new { product.ProductId });
        }

        // PUT /api/products/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductRequest req)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound(new { message = "Không tìm thấy sản phẩm cần sửa!" });

            if (!await _context.Categories.AnyAsync(c => c.CategoryId == req.CategoryId))
                return BadRequest(new { message = "Nhóm hàng không tồn tại!" });
            if (await _context.Products.AnyAsync(p => p.Barcode == req.Barcode && p.ProductId != id))
                return Conflict(new { message = "Mã vạch đã tồn tại!" });

            product.Barcode = req.Barcode;
            product.ProductName = req.ProductName;
            product.Price = req.Price;
            product.StockQuantity = req.StockQuantity;
            product.CategoryId = req.CategoryId;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE /api/products/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa!" });

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

    public class ProductRequest
    {
        [Required(ErrorMessage = "Mã vạch không được trống")]
        [StringLength(50)]
        public string Barcode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên sản phẩm không được trống")]
        [StringLength(150)]
        public string ProductName { get; set; } = string.Empty;

        [Range(0, 1000000000, ErrorMessage = "Đơn giá phải từ 0 trở lên")]
        public decimal Price { get; set; }

        [Range(0, 1000000, ErrorMessage = "Tồn kho phải từ 0 trở lên")]
        public int StockQuantity { get; set; }

        public int CategoryId { get; set; }
    }
}
