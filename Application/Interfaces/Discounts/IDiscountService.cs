namespace CommerceShop.Application.Interfaces.Discounts
{
    public interface IDiscountService
    {
        Task<List<DiscountDto>> GetAllAsync();
        Task<List<DiscountDto>> GetAllACtiveAsync();
        Task AddDiscount(DiscountDto Dto);
        Task UpdateAddDiscount(int Id, DiscountUpdateDto Dto);
        Task<AuthResult<Models.Discount.Discounts>> DeleteDiscount(int Id);

        // discount type
        Task<List<DiscountTypeDto>> GetDiscountType();
    }
}
