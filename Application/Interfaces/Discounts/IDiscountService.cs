namespace CommerceShop.Application.Interfaces.Discounts
{
    public interface IDiscountService
    {
        Task<PagedResult<DiscountDto>> GetAllAsync(
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default);
        Task<PagedResult<DiscountDto>> GetAllACtiveAsync(
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default);
        Task AddDiscount(DiscountDto Dto, CancellationToken cancellationToken = default);
        Task UpdateAddDiscount(int Id, DiscountUpdateDto Dto, CancellationToken cancellationToken = default);
        Task<AuthResult<Models.Discount.Discounts>> DeleteDiscount(int Id, CancellationToken cancellationToken = default);

        // discount type
        Task<List<DiscountTypeDto>> GetDiscountType(CancellationToken cancellationToken = default);
    }
}
