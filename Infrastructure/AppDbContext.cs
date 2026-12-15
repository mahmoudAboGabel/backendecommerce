namespace CommerceShop.Infrastructure
{
    public class AppDbContext : DbContext
    {
        // Connect to Database by my sittings
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options){}
        // produts
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<ProductReview> ProductReviews { get; set; }
        public DbSet<ProductVideo> ProductVideos { get; set; }

        public DbSet<Size> Sizes { get; set; }
        public DbSet<Color> Colors { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<SubCategory> SubCategory { get; set; }

        // useres
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }
        public DbSet<PendingRegistration> PendingRegistrations { get; set; }
        public DbSet<Citie> Cities { get; set; }

        // orders
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<OrderStatus> ordersatus { get; set; }
        public DbSet<OrderStatusHistory> orderstatushistory { get; set; }

        // Discount
        public DbSet<DiscountRule> DiscountRules { get; set; }
        public DbSet<Discounts> discounts { get; set; }
        public DbSet<DiscountType> discountType { get; set; }

        // coupon
        public DbSet<Coupon> Coupons{ get; set; }
        public DbSet<UserCoupon> UserCoupons { get; set; }

        // coupon
        public DbSet<Payment> Payments { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Coupon>()
                .HasIndex(c => c.Code)
                .IsUnique();

            modelBuilder.Entity<Product>()
                .Property(p => p.PurchasePrice)
                .HasDefaultValue(0.01m);

            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Slug)
                .IsUnique();
            modelBuilder.Entity<Coupon>()
                .HasIndex(p => p.Slug)
                .IsUnique();
            modelBuilder.Entity<Discounts>()
                .HasIndex(p => p.Slug)
                .IsUnique();
            modelBuilder.Entity<Brand>()
                .HasIndex(p => p.Slug)
                .IsUnique();
            modelBuilder.Entity<Category>()
                .HasIndex(p => p.Slug)
                .IsUnique();
            modelBuilder.Entity<SubCategory>()
                .HasIndex(p => p.Slug)
                .IsUnique();
            modelBuilder.Entity<DiscountType>()
                .Property(x => x.Code)
                .IsRequired()
                .HasDefaultValue("test");
            //modelBuilder.Entity<DiscountType>().HasData(
            //    new DiscountType
            //    {
            //        Name = "خصم بنسبة مئوية (Percentage Discount)",
            //        Code = "PERCENTAGE",
            //        IsActive = true
            //    },
            //    new DiscountType
            //    {
            //        Name = "خصم بقيمة ثابتة (Fixed Amount Discount)",
            //        Code = "FIXED_AMOUNT",
            //        IsActive = true
            //    },
            //    new DiscountType
            //    {
            //        Name = "اشتري واحد واحصل على الآخر (Buy One Get One)",
            //        Code = "BOGO",
            //        IsActive = true
            //    },
            //    new DiscountType
            //    {
            //        Name = "خصم الكمية (Bulk / Quantity Discount)",
            //        Code = "BULK",
            //        IsActive = true
            //    }
            //);
        }
    }
}