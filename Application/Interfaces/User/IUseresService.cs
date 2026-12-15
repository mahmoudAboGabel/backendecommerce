namespace CommerceShop.Application.Interfaces.User
{
    public interface IUseresService
    {
        Task<PagedResult<UserDto>> GetUserAll(PaginationQuery page);
        Task<UserDto> GetUserDetail(string userId);
        Task StateUser(string USerId, bool Active);
        // soon
        Task Delete(string USerId, CancellationToken cancellationToken = default);
    }
}
