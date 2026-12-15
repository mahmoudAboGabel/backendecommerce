namespace CommerceShop.Infrastructure.Repositories.Useres
{
    public class UserRepository : GenaricRepository<ApplicationUser>, IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context) : base(context) 
        {
            _context = context;
        }
        public async Task<PagedResult<UserDto>> GetUserAll(
            PaginationQuery page,
            CancellationToken cancellationToken = default)
        {
            return await _context.ApplicationUsers
                .OrderByDescending(u => u.CreatedAt)
                .ThenBy(u => u.Id)
                .AsNoTracking()
                .Select(p => new UserDto
                {
                    Id = p.Id,
                    Name = p.FullName,
                    Email = p.Email,
                    ProfileImage = p.ProfileImage,
                    PhoneNumber = p.PhoneNumber,
                    Address = p.Address,
                    Area = p.Area,
                    Joined = p.CreatedAt,
                    CityName = p.Citie.Name,
                    CountOrders = p.Orders.Where(o => o.OrderStatusId != 1 && o.OrderStatusId != 5).Count(),
                    Lifetimespend = p.Orders.Where(o => o.OrderStatusId != 1 && o.OrderStatusId != 5).Sum(s => s.TotalAmount),
                    RoleName = p.Role.Name,
                    IsActive = p.IsActive,
                    Details = p.Orders.Select(s => new OrdersHistoryDto
                    {
                        OrderNumber = $"ORD-{s.Id}-{s.OrderDate}",
                        Notes = s.Notes,
                        OrderDate = s.OrderDate,
                        Price = s.TotalAmount,
                        ordersatus = s.OrderStatus.Name
                    } ?? null).ToList()
                })
                .ToPagedResultAsync(page);
        }
        public async Task<UserDto> GetUserDetailsAsync(
            string userId,
            CancellationToken cancellationToken = default)
        {
            var userDto = await _context.ApplicationUsers
                .Where(u => u.Id == userId.Trim())
                .AsNoTracking()
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Name = u.FullName,
                    Email = u.Email,
                    ProfileImage = u.ProfileImage,
                    PhoneNumber = u.PhoneNumber,
                    Address = u.Address,
                    Area = u.Area,
                    CityName = u.Citie.Name,
                    RoleName = u.Role.Name,
                    IsActive = u.IsActive,
                    Joined = u.CreatedAt,
                    CountOrders = u.Orders.Where(o => o.OrderStatusId != 1 && o.OrderStatusId != 5).Count(),
                    Lifetimespend = u.Orders.Where(o => o.OrderStatusId != 1 && o.OrderStatusId != 5).Sum(s => s.TotalAmount),
                    Details = u.Orders
                        .OrderByDescending(o => o.OrderDate)
                        .ThenByDescending(o => o.Id)
                        .Select(o => new OrdersHistoryDto
                        {
                            OrderNumber = $"ORD-{o.Id}",
                            Notes = o.Notes,
                            OrderDate = o.OrderDate,
                            Price = o.TotalAmount,
                            ordersatus = o.OrderStatus.Name
                        } ?? null)
                        .ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);

            return userDto ?? throw new NotFoundException("User Not Found");
        }

        /// <inheritdoc/>
        /// This method For Just Roles مش لازم نعمل ملف RoleRepo
        public async Task<Role?> GetRoleByNameAsync(
            string roleName,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                return null;

            return await _context.Set<Role>()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    r => r.Name == roleName.Trim(),
                    cancellationToken);
        }
        public async Task<Role?> GetRoleByIDAsync(
        int roleid,
        CancellationToken cancellationToken = default)
        {
            if (roleid == 0)
                return null;

            return await _context.Set<Role>()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    r => r.Id == roleid,
                    cancellationToken);
        }
        /// <inheritdoc/>
        public async Task<string?> GetUserByRefreshTokenAsync(
            string refreshToken,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return null;

            refreshToken = refreshToken.Trim();

            return await _context.RefreshTokens
                .AsNoTracking()
                .Where(rt =>
                    rt.Token == refreshToken &&
                    rt.ExpiresAt > DateTime.UtcNow &&
                    rt.RevokedAt == null)
                .Select(rt => rt.UserId)
                .FirstOrDefaultAsync(cancellationToken);
        }

        /// <inheritdoc/>
        public async Task UpdateLastLoginAsync(
            string userId,
            CancellationToken cancellationToken = default)
        {
            // Direct UPDATE — no round-trip to load the entity
            await _context.ApplicationUsers
                .Where(u => u.Id == userId)
                .ExecuteUpdateAsync(
                    s => s.SetProperty(u => u.LastLoginAt, DateTime.UtcNow),
                    cancellationToken);
        }
    }
}
