namespace CommerceShop.Application.Services.Coupons
{
    public class CouponService : ICouponService
    {
        private readonly ICouponRepo _CouponRepo;
        private readonly IUserCouponsRepository _UserCouponsRepository;
        private readonly IOrdereRepository _ordereRepository;
        private readonly IUnitOfWork _unitOfWork;
        public CouponService(
            ICouponRepo couponRepo,
            IUserCouponsRepository userCouponsRepository,
            IOrdereRepository ordereRepository,
            IUnitOfWork unitOfWork) 
        {
            _CouponRepo = couponRepo;
            _UserCouponsRepository = userCouponsRepository;
            _ordereRepository = ordereRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<List<CouponDto>> GetCouponsaAllAsync()
        {
            await CheckCouponsaAllAsync();
            var data = await _CouponRepo.GetCouponsaAllAsync();
            return data;
        }
        public async Task CheckCouponsaAllAsync()
        {
            var data = await _CouponRepo.GetCouponsaAllAsync();
            foreach (var item in data)
            {
                if (item.MaxUsage > 0)
                {
                    if (item.MaxUsage <= item.UserUsed)
                    {
                        var coupon = await _CouponRepo.GetByIdAsync(item.Id);
                        coupon.IsActive = false;
                        _CouponRepo.Update(coupon);
                        await _unitOfWork.SaveChangesAsync();
                    }
                }
            }
        }
        public async Task AddCoupon(CouponDto dto)
        {
            var coupon = new Coupon();
            coupon.Code = dto.Code;
            coupon.Slug = dto.slug;
            coupon.MaxUsage = dto.MaxUsage;
            coupon.Description = dto.Description;
            coupon.DiscountValue = dto.discountValue;
            coupon.isPercentage = dto.isPercentage;
            coupon.ExpiryDate = dto.ExpiryDate;
            coupon.IsActive = dto.IsActive;
            var item = await _CouponRepo.Unique(coupon.Slug);
            if(item != null)
                throw new WrongException($"Slug Is Already Exist , coupon {item.Code}");
            await _CouponRepo.AddAsync(coupon);
            await _unitOfWork.SaveChangesAsync();
        }
        public async Task UpdateCoupon(int Id,CouponDto dto)
        {
            var coupon = await _CouponRepo.GetByIdAsync(Id);

            if (coupon == null)
                throw new NotFoundException("Coupon Is Not Found!");
            // Exist slug
            var item = await _CouponRepo.Unique(dto.slug);
            // يتم فحص اذا كان ال slug موجود في اي منتج في الجدول ولا لاء عدا المنتج نفسو
            if (item != null)
            {
                if (item.Id != Id)
                    throw new WrongException($"Slug Is Already Exist , coupon {item.Code}");
            }
            coupon.Code = dto.Code;
            coupon.MaxUsage = dto.MaxUsage;
            coupon.Description = dto.Description;
            coupon.Slug = dto.slug;
            coupon.DiscountValue = dto.discountValue;
            coupon.ExpiryDate = dto.ExpiryDate;
            coupon.isPercentage = dto.isPercentage;
            coupon.IsActive = dto.IsActive;
            _CouponRepo.Update(coupon);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteCoupon(int Id, CancellationToken cancellationToken = default)
        {
            var coupon = await _CouponRepo.GetByIdAsync(Id, cancellationToken);
            // Exist Coupon
            if (coupon == null)
                throw new NotFoundException("Coupon Is Not Found!");
            // Exist Order coupon
            bool Exist = false;
            Exist = await _ordereRepository.ExistsAsync(x => x.CodeId == coupon.Id, cancellationToken);
            if (Exist)
                throw new WrongException($"This Coupon {coupon.Code} Is Connected To Orders");

            var usercoupon = await Pagination.ReadAllPagesAsync(
                (page, size, ct) => _UserCouponsRepository.FindAsync(
                    page, size, x => x.CouponId == coupon.Id, ct),
                cancellationToken);
            _CouponRepo.Delete(coupon);
            // مسح كل الكوبونات المتعلقة بالجدول
            if (usercoupon.Count > 0)
                _UserCouponsRepository.Delete(usercoupon);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
