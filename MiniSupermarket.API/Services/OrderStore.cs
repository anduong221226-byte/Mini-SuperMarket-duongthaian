namespace MiniSupermarket.API.Services
{
    public class OrderLineRecord
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }

    public class OrderRecord
    {
        public int OrderId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Cashier { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public List<OrderLineRecord> Lines { get; set; } = new();
    }

    // Lưu hóa đơn trong bộ nhớ để FormQuickReport có số liệu demo.
    // Buổi 5 sẽ thay bằng bảng Orders/OrderDetails + SqlTransaction + Stored Procedure.
    public static class OrderStore
    {
        private static readonly object _lock = new();
        private static readonly List<OrderRecord> _orders = new();
        private static int _nextId = 1;

        public static int Add(OrderRecord order)
        {
            lock (_lock)
            {
                order.OrderId = _nextId++;
                _orders.Add(order);
                return order.OrderId;
            }
        }

        public static List<OrderRecord> ByDate(DateTime date)
        {
            lock (_lock) return _orders.Where(o => o.CreatedAt.Date == date.Date).ToList();
        }
    }
}
