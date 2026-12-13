namespace CommerceShop
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // ============================================================
            // 1. إنشاء WebApplication Builder
            // ============================================================
            // الـ Builder مسؤول عن إعداد الـ Application و Dependency Injection
            // وقراءة الـ Configuration من appsettings.json و Environment Variables.
            var builder = WebApplication.CreateBuilder(args);


            // ============================================================
            // 2. إضافة MVC / API Controllers
            // ============================================================
            // يسمح للتطبيق باستخدام Controllers لإنشاء الـ API Endpoints.
            builder.Services.AddControllers();


            // ============================================================
            // 3. تسجيل AppDbContext في Dependency Injection
            // ============================================================
            // ربط الـ Entity Framework Core بقاعدة بيانات SQL Server.
            // Connection String يتم قراءته من appsettings.json
            // باستخدام المفتاح "testproject".
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("testproject")
                )
            );
            builder.Services.AddDistributedMemoryCache();

            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);

                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // ============================================================
            // 4. إعداد CORS
            // ============================================================
            // CORS يسمح للـ Frontend الموجود على Domain/Port مختلف
            // بالتعامل مع الـ API.
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowNextJs", policy =>
                {
                    policy
                        .WithOrigins(
                            "http://localhost:3000",
                            "https://localhost:3000"
                        )
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });


            // ============================================================
            // 5. قراءة إعدادات JWT من appsettings.json
            // ============================================================
            // Configure<T> يقوم بربط Section الخاصة بالـ JWT
            // مع كلاس JwtSettings لاستخدامها عن طريق IOptions<JwtSettings>.
            builder.Services.Configure<JwtSettings>(
                builder.Configuration.GetSection(JwtSettings.SectionName)
            );


            // ============================================================
            // 6. تحميل JWT Settings لاستخدامها في إعداد Authentication
            // ============================================================
            // هنا نقوم بقراءة قيم JWT مثل:
            // SecretKey
            // Issuer
            // Audience
            // من appsettings.json.
            var jwtSettings = builder.Configuration
                .GetSection(JwtSettings.SectionName)
                .Get<JwtSettings>()
                ?? throw new InvalidOperationException(
                    "JWT settings are not configured correctly."
                );


            // ============================================================
            // 7. إعداد Authentication باستخدام JWT Bearer
            // ============================================================
            // يحدد أن الـ API سيستخدم JWT Access Token
            // للتحقق من هوية المستخدم.
            builder.Services
                .AddAuthentication(options =>
                {
                    // تحديد Authentication Scheme الافتراضي.
                    options.DefaultAuthenticateScheme =
                        JwtBearerDefaults.AuthenticationScheme;

                    // تحديد Scheme المسؤول عن Challenge عند عدم وجود
                    // Access Token أو عندما يكون الـ Token غير صالح.
                    options.DefaultChallengeScheme =
                        JwtBearerDefaults.AuthenticationScheme;
                })

                // ========================================================
                // 8. إعداد JWT Bearer Authentication
                // ========================================================
                .AddJwtBearer(options =>
                {
                    // إعدادات التحقق من صحة الـ JWT Token.
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        // التأكد أن الـ Token تم توقيعه بالمفتاح الصحيح.
                        ValidateIssuerSigningKey = true,

                        // المفتاح السري المستخدم للتحقق من Signature.
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwtSettings.SecretKey)
                        ),

                        // التحقق من Issuer.
                        ValidateIssuer = true,
                        ValidIssuer = jwtSettings.Issuer,

                        // التحقق من Audience.
                        ValidateAudience = true,
                        ValidAudience = jwtSettings.Audience,

                        // التحقق من انتهاء صلاحية الـ Token.
                        ValidateLifetime = true,

                        // عدم السماح بأي وقت إضافي بعد انتهاء الـ Token.
                        ClockSkew = TimeSpan.Zero,
                        // مهم جدًا للـ [Authorize(Roles = "...")]
                        RoleClaimType = ClaimTypes.Role

                    };


                    // ====================================================
                    // 9. تخصيص Responses الخاصة بـ JWT Authentication
                    // ====================================================
                    options.Events = new JwtBearerEvents
                    {
                        OnAuthenticationFailed = context =>
                        {
                            Console.WriteLine("========== JWT AUTHENTICATION FAILED ==========");
                            Console.WriteLine(context.Exception.Message);
                            Console.WriteLine(context.Exception.GetType().Name);
                            Console.WriteLine("===============================================");

                            return Task.CompletedTask;
                        },
                        // ------------------------------------------------
                        // 9.1 المستخدم غير مصرح له Authentication
                        // ------------------------------------------------
                        // يتم تنفيذ هذا الحدث عندما لا يوجد Token صالح
                        // أو عندما يكون الـ Token غير صالح.
                        OnChallenge = async context =>
                        {
                            context.HandleResponse();

                            context.Response.StatusCode =
                                StatusCodes.Status401Unauthorized;

                            context.Response.ContentType = "application/json";

                            await context.Response.WriteAsync(
                                JsonSerializer.Serialize(new
                                {
                                    title = "Unauthorized",
                                    status = 401,
                                    error = context.Error,
                                    errorDescription = context.ErrorDescription,
                                    errorUri = context.ErrorUri
                                })
                            );
                        },


                        // ------------------------------------------------
                        // 9.2 المستخدم Authenticated لكن ليس لديه صلاحية
                        // ------------------------------------------------
                        // يتم تنفيذ هذا الحدث عندما يكون المستخدم مسجل دخول
                        // ولكنه لا يمتلك الـ Role/Permission المطلوبة.
                        OnForbidden = async context =>
                        {
                            // HTTP Status Code = 403 Forbidden.
                            context.Response.StatusCode =
                                StatusCodes.Status403Forbidden;

                            // تحديد نوع البيانات التي سيتم إرسالها.
                            context.Response.ContentType = "application/json";

                            // إرسال JSON Response.
                            await context.Response.WriteAsync(
                                """{"title":"Forbidden","status":403}"""
                            );
                        }
                    };
                });


            // ============================================================
            // 10. إضافة Authorization
            // ============================================================
            // Authorization مسؤولة عن تطبيق الـ Roles / Policies
            // الموجودة على الـ Controllers و Endpoints.
            builder.Services.AddAuthorization();


            // ============================================================
            // 11. تسجيل Infrastructure Layer
            // ============================================================
            // يقوم بتسجيل الخدمات الموجودة في Infrastructure Layer
            // مثل:
            // Repositories
            // Services
            // JWT Service
            // Refresh Token Repository
            // وغيرها.
            builder.Services.AddInfrastructure();

            builder.Services.AddHttpClient();
            // Save Server from Repet Response
            builder.Services.AddRateLimiter(o =>
            o.AddFixedWindowLimiter("api", opt =>
            {
                opt.PermitLimit = 50;
                opt.Window = TimeSpan.FromMinutes(1);
            }));
            // Save Data in to Ram
            builder.Services.AddOutputCache(options =>
            {
                options.AddPolicy("ProductsExportPolicy", policy =>
                    policy.Expire(TimeSpan.FromMinutes(5)));
            });
            // ============================================================
            // 12. بناء الـ Application
            // ============================================================
            var app = builder.Build();
            app.UseOutputCache();
            app.UseMiddleware<GlobalExceptionMiddleware>();
            app.UseSession();

            app.UseHttpsRedirection();

            app.UseStaticFiles();

            app.UseCors("AllowNextJs");

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.UseRateLimiter();
            
            // ============================================================
            // 18. تشغيل الـ Application
            // ============================================================
            app.Run();
        }
    }
}
