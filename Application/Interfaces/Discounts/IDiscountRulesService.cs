namespace CommerceShop.Application.Interfaces.Discounts
{
    public interface IDiscountRulesService
    {
        Task<List<DiscountRuleDto>> GetAllAsync();
        Task AddDiscount(DiscountRuleDto Dto);
        Task UpdateAddDiscount(int Id, DiscountRuleDto Dto);
        Task DeleteDiscount(int Id);
    }
}
