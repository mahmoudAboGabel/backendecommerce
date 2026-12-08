using CommerceShop.Application.DTOs.OverView;

namespace CommerceShop.Models.Interfaces.Ordere
{
    public interface IOrdereDetailsRepository : IGenaricRepository<OrderItem>
    {
        Task<List<SalesByCategoryDto>> SalesByCate();
    }
}
