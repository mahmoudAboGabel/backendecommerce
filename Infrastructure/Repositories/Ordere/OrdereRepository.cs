namespace CommerceShop.Infrastructure.Repositories.Ordere
{
    public class OrdereRepository : GenaricRepository<Order>, IOrdereRepository
    {
        private readonly AppDbContext _context;
        public OrdereRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }
        // using in dachboard to show order table
        public async Task<PagedResult<OrderDto>> GetOrderOverview(PaginationQuery page)
        {
            // OrderByDescending: يرتب الطلبات حسب OrderDate من الأحدث إلى الأقدم.
            // ThenByDescending: لو فيه طلبين ليهم نفس تاريخ الطلب، يرتبهم حسب Id من الأكبر إلى الأصغر.
            return await _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .ThenByDescending(o => o.Id)
                .AsNoTracking()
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
                }).ToPagedResultAsync(page);
        }

        public async Task<OrderDetailsDto?> GetOrderDetailsAsync(string orderNumber,CancellationToken cancellation = default)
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
                        .OrderByDescending(history => history.ChangedAt)
                        .Select(history => new OrderStatusHistoryDto
                        {
                            OrderStatus = history.OrderStatus.Name,

                            Notes = history.Notes,

                            ChangedAt = history.ChangedAt
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync(cancellation);

            return order;
        }
        public async Task<PagedResult<OrderDto>> RecentOrders(PaginationQuery page)
        {
            return await _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .ThenByDescending(x => x.Id)
                .AsNoTracking()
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
                .ToPagedResultAsync(page);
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
