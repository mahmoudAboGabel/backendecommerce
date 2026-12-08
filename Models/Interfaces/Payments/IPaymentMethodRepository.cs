namespace CommerceShop.Models.Interfaces.Payments
{
    public interface IPaymentMethodRepository : IGenaricRepository<PaymentMethod>
    {
        Task<List<PaymentMethoDto>> GetAll();
    }
}
