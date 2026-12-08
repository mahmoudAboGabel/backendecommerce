namespace CommerceShop.Infrastructure
{
    // السبب المحتمل هو إن الـ Dependency Injection بيشتغل على مستوى إنشاء الـ Controller، مش على مستوى الـ Endpoint فقط.
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            // Files (Image - Vedios)
            services.AddScoped<IFileService, FileService>();

            // Products Repo
            services.AddScoped<IProductsRepository, ProductsRepository>();
            services.AddScoped<IBrandRepository, BrandRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IColorRepository, ColorRepository>();
            services.AddScoped<IProductImageRepository, ProductImageRepository>();
            services.AddScoped<IProductVedioRepository, ProductVedioRepository>();
            services.AddScoped<ISizeRepository, SizeRepository>();
            services.AddScoped<ISubCategoryRepository, SubCategoryRepository>();

            // Products Service
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IBrandService, BrandService>();
            services.AddScoped<ICategoryService, CategoriesService>();
            services.AddScoped<IColorService, ColorsService>();
            services.AddScoped<IProductVediosService, ProductVideosService>();
            services.AddScoped<ISizeService, SizesService>();
            services.AddScoped<ISubCategoryService, SubCategoryService>();

            // user authenticate
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ICitieService, CitieService>();
            services.AddScoped<IUseresService,UseresService> ();
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IActivityLogsRepo, ActivityLogsRepo>();
            
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddScoped<IPendingRegistrationRepo, PendingRegistrationRepo>();
            services.AddScoped<ICitieRepo, CitieRepo>();

            // product review
            services.AddScoped<IProductReviewRepository, ProductReviewRepository>();
            services.AddScoped<IProductReviewService, ProductReviewService>();
            // Discounts
            services.AddScoped<IDiscountRepo, DiscountRepo>();
            services.AddScoped<IDiscountRulesRepo, DiscountRulesRepo>();
            services.AddScoped<IDiscountTypeRepo, DiscountTypeRepo>();
            services.AddScoped<IDiscountService, DiscountService>();
            services.AddScoped<IDiscountRulesService, DiscountRulesService>();

            //coupons
            services.AddScoped<ICouponRepo, CouponRepo>();
            services.AddScoped<IUserCouponsRepository, UserCouponsRepository>();
            services.AddScoped<ICouponService, CouponService>();

            // Orders 
            services.AddScoped<IOrdereRepository, OrdereRepository>();
            services.AddScoped<IOrdereDetailsRepository, OrdereDetailsRepository>();
            services.AddScoped<IorderstatushistoryRepository, orderstatushistoryRepository>();
            services.AddScoped<IOrdereDetailsRepository, OrdereDetailsRepository>();
            services.AddScoped<IOrderStatsRepository, OrderStatsRepository>();
            services.AddScoped<IOrdereService, OrdereService>();
            services.AddScoped<IOrderDachboardService, OrderDachboardService>();

            // Payment 
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<IPaymentMethodRepository, PaymentMethodRepository>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<IPaymobService, PaymobService>();

            // order view
            
            services.AddScoped<IOverViewService,OverViewServic>();

            // Save Change in Database
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            return services;
        }
    }
}
