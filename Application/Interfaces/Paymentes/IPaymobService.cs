namespace CommerceShop.Application.Interfaces.Paymentes
{
    public interface IPaymobService
    {
        Task<string> GetAuthTokenAsync();
        bool IsValidHmac(JsonElement obj, string? receivedHmac);
        Task<int> CreateOrderAsync(string token, Order order, Payment payment);
        Task<string> CreatePaymentKeyAsync(string token, int orderId, Order order, int integrationId);
        Task<string> Pay(int orderId, int paymentMethodId, string userId);
        Task<int> DetermineIntegrationId(int PaymentMethodid);
    }
}
