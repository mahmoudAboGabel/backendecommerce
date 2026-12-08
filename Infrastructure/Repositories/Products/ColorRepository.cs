namespace CommerceShop.Infrastructure.Repositories.Product
{
    public class ColorRepository : GenaricRepository<Color> , IColorRepository
    {
        public ColorRepository(AppDbContext context) : base(context) { }
    }
}
