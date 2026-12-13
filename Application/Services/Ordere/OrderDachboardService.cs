namespace CommerceShop.Application.Services.Ordere
{
    public class OrderDachboardService : IOrderDachboardService
    {
        private readonly IOrdereRepository _ordereRepository;
        private readonly IPaymentRepository _PaymentRepository;
        private readonly IOrderStatsRepository _OrderStatsRepository;
        private readonly IorderstatushistoryRepository _orderstatushistoryRepository;
        private readonly IUnitOfWork _UnitOfWork;

        public OrderDachboardService(
            IOrdereRepository ordereRepository,
            IPaymentRepository paymentRepository,
            IOrderStatsRepository orderStatsRepository,
            IorderstatushistoryRepository orderstatushistoryRepository,
            IUnitOfWork unitOfWork)
        {
            _ordereRepository = ordereRepository;
            _PaymentRepository = paymentRepository;
            _OrderStatsRepository = orderStatsRepository;
            _orderstatushistoryRepository = orderstatushistoryRepository;
            _UnitOfWork = unitOfWork;
        }
        public async Task<List<OrderDto>> GetOrderOverview()
        {
            return await _ordereRepository.GetOrderOverview();
        }
        public async Task<List<OrderStatsDto>> GetOrderStutsAsync()
        {
            return await _OrderStatsRepository.GetOrderStutsAsync();
        }
        public async Task UpdateStatusAsync(int Id,int orderstatusId)
        {
            var order = await _ordereRepository.GetByIdAsync(Id);
            if (order == null)
                throw new NotFoundException("Order is Not Found ,Plese Don't Try Agian!");

            order.OrderStatusId = orderstatusId;
            _ordereRepository.Update(order);
            await _UnitOfWork.SaveChangesAsync();
        }
        public async Task<OrderDetailsDto> GetOrderDetailsAsync(string OrderNumber)
        {
            var data = await _ordereRepository.GetOrderDetailsAsync(OrderNumber);
            if(data == null)
            {
                throw new NotFoundException("Order is not Found , pleaee do not try again");
            }
            return data;
        }
        public async Task AddStatusHistory(StatusHistoryDto dto)
        {
            var order = new OrderStatusHistory();
            order.ApplicationUserId = dto.UserId;
            order.OrderStatusId = dto.OrderStutsId;
            order.OrderId = dto.OrderId;
            var payment = await _PaymentRepository.GetByExpretionAsync(p => p.OrderId == order.OrderId);
            if (dto.Notes == null || dto.Notes == "")
            {
                if (order.OrderStatusId == 1) // Pending
                {

                    dto.Notes = "Your order has been placed and is waiting for confirmation.";
                }
                else if (order.OrderStatusId == 2) // Paid
                {
                    dto.Notes = "Payment has been received for your order.";
                }
                else if (order.OrderStatusId == 3) // Shipped
                {
                    dto.Notes = "Your order has been shipped and is on it's way to your address.";
                }
                else if (order.OrderStatusId == 4) // Delivered
                {
                    dto.Notes = "Your order has been delivered successfully.";
                }
                else if (order.OrderStatusId == 5) // Cancelled
                {
                    dto.Notes = "Your order has been cancelled.";
                }
                else if (order.OrderStatusId == 6) // Confirmed
                {
                    dto.Notes = "Your order has been confirmed and is being prepared.";
                }
            }
            order.Notes = dto.Notes;
            await _orderstatushistoryRepository.AddAsync(order);
            await _UnitOfWork.SaveChangesAsync();
        }
    }
}
