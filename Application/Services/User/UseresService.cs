namespace CommerceShop.Application.Services.User
{
    public class UseresService : IUseresService
    {
        private readonly IUserRepository _userRepository;
        private readonly IOrdereRepository _ordereRepository;
        private readonly IorderstatushistoryRepository _orderstatushistoryRepository;
        private readonly IActivityLogsRepo _ActivityLogsRepo;
        private readonly IUserCouponsRepository _UserCouponsRepository;
        private readonly IRefreshTokenRepository _RefreshTokenRepository;
        private readonly IProductReviewRepository _ProductReviewRepository;
        private readonly IFileService _fileService;
        private readonly IUnitOfWork _unitOfWork;
        public UseresService(
            IUserRepository userRepository,
            IOrdereRepository ordereRepository,
            IorderstatushistoryRepository orderstatushistoryRepository,
            IActivityLogsRepo activityLogsRepo,
            IUserCouponsRepository userCouponsRepository,
            IRefreshTokenRepository refreshTokenRepository,
            IProductReviewRepository productReviewRepository,
            IFileService fileService,
            IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _ordereRepository = ordereRepository;
            _RefreshTokenRepository = refreshTokenRepository;
            _orderstatushistoryRepository = orderstatushistoryRepository;
            _ActivityLogsRepo = activityLogsRepo;
            _UserCouponsRepository = userCouponsRepository;
            _ProductReviewRepository = productReviewRepository;
            _fileService = fileService; ;
            _unitOfWork = unitOfWork;
        }
        public async Task<PagedResult<UserDto>> GetUserAll(PaginationQuery page)
        {
            return await _userRepository.GetUserAll(page);
        }
        public async Task<UserDto> GetUserDetail(string userId)
        {
            return await _userRepository.GetUserDetailsAsync(userId);
        }
        public async Task StateUser(string USerId, bool Active)
        {
            var user = await _userRepository.GetByExpretionAsync(u => u.Id == USerId.Trim(),default, r => r.Role);
            if (user == null)
                throw new NotFoundException("User Not Found");
            user.IsActive = Active;
            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync();
        }
        public async Task Delete(string USerId, CancellationToken cancellationToken = default)
        {
            // فحص اذا كان العميل مرتبط بأي طلب ام لا
            var user = await _userRepository.GetByExpretionAsync(u => u.Id == USerId.Trim(), cancellationToken, r => r.Role);

            if (user == null)
                throw new NotFoundException("User Is Not Found");

            // Exist Order coupon
            bool Exist = false;

            Exist = await _ordereRepository.ExistsAsync(x => x.ApplicationUserID == user.Id, cancellationToken);

            if (Exist)
                throw new WrongException($"This User {user.FullName} Is Connected To Orders");

            var productreview = await Pagination.ReadAllPagesAsync(
                (page, size, ct) => _ProductReviewRepository.FindAsync(
                    page, size, x => x.ApplicationUserID == user.Id, ct),
                cancellationToken);
            if (productreview.Count > 0)
                _ProductReviewRepository.Delete(productreview);

            var orderhistory = await Pagination.ReadAllPagesAsync(
                (page, size, ct) => _orderstatushistoryRepository.FindAsync(
                    page, size, x => x.ApplicationUserId == user.Id, ct),
                cancellationToken);
            if (orderhistory.Count > 0)
                _orderstatushistoryRepository.Delete(orderhistory);

            var refrechtoken = await Pagination.ReadAllPagesAsync(
                (page, size, ct) => _RefreshTokenRepository.FindAsync(
                    page, size, x => x.UserId == user.Id, ct),
                cancellationToken);
            if (refrechtoken.Count > 0)
                _RefreshTokenRepository.Delete(refrechtoken);

            var activitylogin = await Pagination.ReadAllPagesAsync(
                (page, size, ct) => _ActivityLogsRepo.FindAsync(
                    page, size, x => x.UserId == user.Id, ct),
                cancellationToken);
            if (activitylogin.Count > 0)
                _ActivityLogsRepo.Delete(activitylogin);

            var usercoupon = await Pagination.ReadAllPagesAsync(
                (page, size, ct) => _UserCouponsRepository.FindAsync(
                    page, size, x => x.UserId == user.Id, ct),
                cancellationToken);
            if (usercoupon.Count > 0)
                _UserCouponsRepository.Delete(usercoupon);

            if (user.ProfileImage != null)
                await _fileService.DeleteFile(user.ProfileImage);

            _userRepository.Delete(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
