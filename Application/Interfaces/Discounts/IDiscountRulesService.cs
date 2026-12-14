namespace CommerceShop.Application.Interfaces.Discounts
{
    public interface IDiscountRulesService
    {
        Task<PagedResult<DiscountRuleDto>> GetAllAsync(
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default);
        Task AddDiscount(DiscountRuleDto Dto, CancellationToken cancellationToken = default);
        Task UpdateAddDiscount(int Id, DiscountRuleDto Dto, CancellationToken cancellationToken = default);
        Task DeleteDiscount(int Id, CancellationToken cancellationToken = default);
    }
}
