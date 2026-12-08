namespace CommerceShop.Application.Services.OverView
{
    public class OverViewServic : IOverViewService
    {
        private static readonly TimeZoneInfo Cairo = TimeZoneInfo.FindSystemTimeZoneById("Africa/Cairo");
        private readonly IOrdereDetailsRepository _ordereDetailsRepository;
        private readonly IOrdereRepository _OrdereRepository;
        private readonly IUserRepository _UserRepository;
        private readonly IProductsRepository _ProductsRepository;
        public OverViewServic(
            IOrdereDetailsRepository ordereDetailsRepository,
            IOrdereRepository ordereRepository,
            IUserRepository userRepository,
            IProductsRepository products)
        {
            _ordereDetailsRepository = ordereDetailsRepository;
            _OrdereRepository = ordereRepository;
            _UserRepository = userRepository;
            _ProductsRepository = products;
        }
        // حساب أجمالي الربح على حسب مل فئة
        public async Task<List<SalesByCategoryDto>> SalesByCate()
        {
            return await _ordereDetailsRepository.SalesByCate();
        }
        public async Task<List<ProductDto>> GetLowProduct()
        {
            return await _ProductsRepository.GetLowProduct();
        }

        public async Task<OverViewDto> KPIs()
        {
            OverViewDto overViewDto = new OverViewDto();
            // Total Sales
            overViewDto.TotalSales = await _OrdereRepository.SumAsync(
                x => x.TotalAmount,
                x => x.OrderStatusId != 1 && x.OrderStatusId != 5
            );

            overViewDto.TotalCustomer = await _UserRepository.CountAsync();

            overViewDto.TotalOrder = await _OrdereRepository.CountAsync();

            overViewDto.TotalCOGS = await _ProductsRepository.SumAsync(
                    x => x.PurchasePrice
            );

            overViewDto.LowStock = await _ProductsRepository.CountAsync(
                    x => x.StockQuantity <= 10
                );
            return overViewDto;
        }
        public async Task<List<OrderDto>> Recentorders()
        {
            return await _OrdereRepository.RecentOrders();
        }
        public async Task<List<TopRatedProductDto>> GetTopRatedProductsAsync(
            decimal minAverageRating,
            int top)
        {
            return await _ProductsRepository.GetTopRatedAsync(minAverageRating,top);
        }

        // ---------------
        // الدالة دي للرسم البيانني
        public async Task<RevenueOverviewDto> GetRevenueOverviewAsync(
            int days, CancellationToken ct = default)
        {
            var today = DateOnly.FromDateTime(
                TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Cairo));

            var currentStart = today.AddDays(-(days - 1));
            var previousStart = currentStart.AddDays(-days);

            // استعلام واحد للفترتين
            var orders = await _OrdereRepository.GetOrderAmountsAsync(
                ToUtc(previousStart), ToUtc(today.AddDays(1)), ct);

            var totals = orders
                .GroupBy(o => DateOnly.FromDateTime(
                    TimeZoneInfo.ConvertTimeFromUtc(o.OrderDate, Cairo)))
                .ToDictionary(g => g.Key, g => g.Sum(o => o.TotalAmount));

            var points = Enumerable.Range(0, days)
                .Select(i => currentStart.AddDays(i))
                .Select(d => new DailyRevenueDto
                {
                    Date = d,
                    Day = d.ToString("ddd", CultureInfo.InvariantCulture),
                    Amount = totals.GetValueOrDefault(d)
                })
                .ToList();

            var currentTotal = points.Sum(p => p.Amount);
            var previousTotal = totals
                .Where(t => t.Key < currentStart)
                .Sum(t => t.Value);

            return new RevenueOverviewDto
            {
                Currency = "EGP",
                GrossSales = currentTotal,
                GrowthPercentage = CalculateGrowth(currentTotal, previousTotal),
                Points = points
            };

        }
        private static DateTime ToUtc(DateOnly date)
        {
            var local = date.ToDateTime(TimeOnly.MinValue);

            // يوم بداية التوقيت الصيفي في مصر الساعة 12 بالليل مش موجودة
            if (Cairo.IsInvalidTime(local))
                local = local.AddHours(1);

            return TimeZoneInfo.ConvertTimeToUtc(local, Cairo);
        }

        private static decimal? CalculateGrowth(decimal current, decimal previous) =>
            previous == 0 ? null : Math.Round((current - previous) / previous * 100, 1);
    }
}
