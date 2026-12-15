namespace CommerceShop.Models.Interfaces.Identity
{
    public interface IUserRepository : IGenaricRepository<ApplicationUser>
    {
        Task<PagedResult<UserDto>> GetUserAll(
            PaginationQuery page, 
            CancellationToken cancellationToken = default);
        //Task<UserDto> GetUserDetailsAsync(
        //    string userId,
        //    int page = 1,
        //    int pageSize = 10,
        //    CancellationToken cancellationToken = default);
        Task<UserDto> GetUserDetailsAsync(
            string userId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Finds a Role by its name (e.g. "SuperAdmin", "ContentManager").
        /// Returns null if the role does not exist.
        /// </summary>
        Task<Role?> GetRoleByNameAsync(
            string roleName,
            CancellationToken cancellationToken = default);
        /// <summary>
        /// Updates the LastLoginAt timestamp for a given user.
        /// Issues a direct UPDATE — no entity load required.
        /// </summary>
        Task UpdateLastLoginAsync(
            string userId,
            CancellationToken cancellationToken = default);
    }
}