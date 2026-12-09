namespace CommerceShop.Infrastructure.Repositories.Ordere
{
    public class OrdereRepository : GenaricRepository<Order>, IOrdereRepository
    {
        private readonly AppDbContext _context;
        public OrdereRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<string> GetOrderStatus(int id)
        {
            return await _context.ordersatus
                .Where(o => o.Id == id)
                .Select(o => o.Name)
                .FirstOrDefaultAsync();
        }
        public async Task<Order?> GetOrderDetailsByIDAsync(int id)
        {
            return await _context.Orders.Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == id);
        }
        // using in dachboard to show order table
        public async Task<List<OrderDto>> GetOrderOverview()
        {
            return await _context.Orders
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    OrderDate = o.OrderDate,
                    CustomerName = o.User.FullName,
                    CouponCode = o.coupon.Code,
                    Payment = o.PaymentMethod.Name,
                    OrderStatus = o.OrderStatus.Name,
                    TotalAmount = o.TotalAmount,
                    ShippingCost = o.ShippingCost,
                    DiscountAmount = o.DiscountAmount,
                    Notes = o.Notes,
                    SubTotal = o.SubTotal
                }).ToListAsync();
        }

        public async Task<OrderDetailsDto?> GetOrderDetailsAsync(string orderNumber)
        {
            var order = await _context.Orders
                .AsNoTracking()
                .Where(o => o.OrderNumber == orderNumber)
                .Select(o => new OrderDetailsDto
                {
                    // Order Information
                    orderDto = new OrderDto
                    {
                        Id = o.Id,
                        OrderNumber = o.OrderNumber,
                        OrderDate = o.OrderDate,

                        CustomerName = o.User.FullName,

                        Payment = o.PaymentMethod.Name,

                        OrderStatus = o.OrderStatus.Name,

                        Notes = o.Notes,

                        SubTotal = o.SubTotal,

                        DiscountAmount = o.DiscountAmount,

                        ShippingCost = o.ShippingCost,

                        TotalAmount = o.TotalAmount
                    },

                    // Order Items
                    orderitemsdtos = o.OrderItems
                        .Select(item => new OrderItemsDto
                        {
                            OrderNumber = o.OrderNumber,

                            ProductName = item.Product.Name,

                            UnitPrice = item.UnitPrice,

                            Quantity = item.Quantity,

                            DiscountAmount = item.DiscountAmount,

                            FinalPrice = item.FinalPrice
                        })
                        .ToList(),

                    // Order Status History
                    orderstatusHistorydto = o.OrderStatusHistory
                        .OrderBy(history => history.ChangedAt)
                        .Select(history => new OrderStatusHistoryDto
                        {
                            OrderStatus = history.OrderStatus.Name,

                            Notes = history.Notes,

                            ChangedAt = history.ChangedAt
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();

            return order;
        }
        public async Task<List<OrderDto>> RecentOrders()
        {
            return await _context.Orders
                .AsNoTracking()
                .OrderByDescending(x => x.OrderDate)
                //.Take(10)
                .Select(x => new OrderDto
                {
                    OrderNumber = $"ORD-{x.Id}",
                    OrderDate = x.OrderDate,
                    CustomerName = x.User.FullName,
                    Payment = x.PaymentMethod.Name,
                    OrderStatus = x.OrderStatus.Name,
                    Notes = x.Notes,
                    TotalAmount = x.TotalAmount,
                    ShippingCost = x.ShippingCost
                })
                .ToListAsync();
        }
        // الدالة دي للرسم البيانني
        public async Task<List<OrderAmountDto>> GetOrderAmountsAsync(
            DateTime fromUtc, DateTime toUtc, CancellationToken ct = default)
        {
            return await _context.Orders
                .AsNoTracking()
                .Where(o => o.OrderStatusId == 6 // Confirmed
                         && o.OrderDate >= fromUtc
                         && o.OrderDate < toUtc)
                .Select(o => new OrderAmountDto
                {
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                })
                .ToListAsync(ct);
        }
    }
}
