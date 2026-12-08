namespace CommerceShop.Application.Services.Ordere
{
    public class OrderDachboardService : IOrderDachboardService
    {
        private readonly IOrdereRepository _ordereRepository;
        private readonly IOrderStatsRepository _OrderStatsRepository;
        private readonly IorderstatushistoryRepository _orderstatushistoryRepository;
        private readonly IUnitOfWork _UnitOfWork;

        public OrderDachboardService(
            IOrdereRepository ordereRepository,
            IOrderStatsRepository orderStatsRepository,
            IorderstatushistoryRepository orderstatushistoryRepository,
            IUnitOfWork unitOfWork)
        {
            _ordereRepository = ordereRepository;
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
            // update history order
            OrderStatusHistory history = new OrderStatusHistory();
            history.OrderId = order.Id;
            history.OrderStatusId = order.OrderStatusId;
            history.ApplicationUserId = order.ApplicationUserID;
            if (order.OrderStatusId == 1) // Pending
            {
                history.Notes = "Your order has been placed and is waiting for confirmation.";
            }
            else if (order.OrderStatusId == 2) // Paid
            {
                history.Notes = "Payment has been received for your order.";
            }
            else if (order.OrderStatusId == 3) // Shipped
            {
                history.Notes = "Your order has been shipped and is on it's way to your address.";
            }
            else if (order.OrderStatusId == 4) // Delivered
            {
                history.Notes = "Your order has been delivered successfully.";
            }
            else if (order.OrderStatusId == 5) // Cancelled
            {
                history.Notes = "Your order has been cancelled.";
            }
            else if (order.OrderStatusId == 6) // Confirmed
            {
                history.Notes = "Your order has been confirmed and is being prepared.";
            }
            _orderstatushistoryRepository.Update(history);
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
            order.Notes = dto.Notes;
            await _orderstatushistoryRepository.AddAsync(order);
            await _UnitOfWork.SaveChangesAsync();
        }
    }
}
