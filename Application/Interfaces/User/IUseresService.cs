namespace CommerceShop.Application.Interfaces.User
{
    public interface IUseresService
    {
        Task<List<UserDto>> GetUserAll();
        Task<UserDto> GetUserDetail(string userId);
        Task StateUser(string USerId, bool Active);
        // soon
        Task Delete(string USerId, CancellationToken cancellationToken = default);
    }
}
