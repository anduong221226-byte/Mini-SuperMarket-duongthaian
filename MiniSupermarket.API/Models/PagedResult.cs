using Microsoft.EntityFrameworkCore;

namespace MiniSupermarket.API.Models
{
    // Kết quả phân trang trả về cho client
    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }

        // Phân trang ngay trên SQL Server (COUNT + OFFSET/FETCH) bằng EF Core
        public static async Task<PagedResult<T>> FromQueryAsync(IQueryable<T> query, int page, int pageSize)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            int total = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return new PagedResult<T>
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(total / (double)pageSize)
            };
        }

        public static PagedResult<T> Create(IEnumerable<T> source, int page, int pageSize)
        {
            // Chuẩn hóa tham số: page >= 1, 1 <= pageSize <= 100
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var list = source.ToList();
            int total = list.Count;
            return new PagedResult<T>
            {
                Items = list.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
                TotalCount = total,
                Page = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(total / (double)pageSize)
            };
        }
    }
}
