namespace CommerceShop.Models.Interfaces.Identity
{
    public interface IUserRepository : IGenaricRepository<ApplicationUser>
    {
        Task<List<UserDto>> GetUserAll();
        //Task<UserDto> GetUserDetailsAsync(
        //    string userId,
        //    int page = 1,
        //    int pageSize = 10,
        //    CancellationToken cancellationToken = default);
        Task<UserDto> GetUserDetailsAsync(
            string userId,
            CancellationToken cancellationToken = default);
        // Add user
        Task AddAsync(ApplicationUser User, CancellationToken cancellationToken = default);
        /// <summary>
        /// Checks whether a user with the given email already exists (active or not).
        /// Used during registration to prevent duplicate accounts.
        /// </summary>
        Task<bool> EmailExistsAsync(
            string email,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Finds a Role by its name (e.g. "SuperAdmin", "ContentManager").
        /// Returns null if the role does not exist.
        /// </summary>
        Task<Role?> GetRoleByNameAsync(
            string roleName,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Finds a Role by its name (e.g. "SuperAdmin", "ContentManager").
        /// Returns null if the role does not exist.
        /// </summary>
        Task<Role?> GetRoleByIDAsync(
            int roleid,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Finds an active user by email address.
        /// Includes the Role navigation property.
        /// Returns null if not found or inactive.
        /// </summary>
        Task<ApplicationUser?> GetUserByEmailAsync(
            string email,
            CancellationToken cancellationToken = default);

        Task<ApplicationUser?> GetUserByIdAsync(
            string Id,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Finds a user by ID and includes the Role navigation property.
        /// Returns null if not found.
        /// </summary>
        Task<ApplicationUser?> GetUserWithRoleAsync(
            string userId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Finds a user by ID and includes the Role navigation property.
        /// Returns null if not found.
        /// </summary>
        Task<string?> GetUserByRefreshTokenAsync(
            string RefreshToken,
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