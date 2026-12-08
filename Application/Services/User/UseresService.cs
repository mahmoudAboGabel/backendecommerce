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
        public async Task<List<UserDto>> GetUserAll()
        {
            return await _userRepository.GetUserAll();
        }
        public async Task<UserDto> GetUserDetail(string userId)
        {
            return await _userRepository.GetUserDetailsAsync(userId);
        }
        public async Task StateUser(string USerId, bool Active)
        {
            var user = await _userRepository.GetUserByIdAsync(USerId);
            if (user == null)
                throw new NotFoundException("User Not Found");
            user.IsActive = Active;
            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync();
        }
        public async Task Delete(string USerId)
        {
            // فحص اذا كان العميل مرتبط بأي طلب ام لا
            var user = await _userRepository.GetUserByIdAsync(USerId);

            if (user == null)
                throw new NotFoundException("User Is Not Found");

            // Exist Order coupon
            bool Exist = false;

            Exist = await _ordereRepository.ExistsAsync(x => x.ApplicationUserID == user.Id);

            if (Exist)
                throw new WrongException($"This User {user.FullName} Is Connected To Orders");

            var productreview = await _ProductReviewRepository.FindAsync(x => x.ApplicationUserID == user.Id);
            if (productreview != null)
                _ProductReviewRepository.Delete(productreview);

            var orderhistory = await _orderstatushistoryRepository.FindAsync(x => x.ApplicationUserId == user.Id);
            if (orderhistory != null)
                _orderstatushistoryRepository.Delete(orderhistory);

            var refrechtoken = await _RefreshTokenRepository.FindAsync(x => x.UserId == user.Id);
            if (refrechtoken != null)
                _RefreshTokenRepository.Delete(refrechtoken);

            var activitylogin = await _ActivityLogsRepo.FindAsync(x => x.UserId == user.Id);
            if (activitylogin != null)
                _ActivityLogsRepo.Delete(activitylogin);

            var usercoupon = await _UserCouponsRepository.FindAsync(x => x.UserId == user.Id);
            if (usercoupon != null)
                _UserCouponsRepository.Delete(usercoupon);

            if (user.ProfileImage != null)
                await _fileService.DeleteFile(user.ProfileImage);

            _userRepository.Delete(user);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
