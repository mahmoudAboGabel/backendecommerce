
namespace CommerceShop
{
    // الكلاس الرئيسي المسؤول عن تشغيل التطبيق وإعداد خدماته.
    public class Program
    {
        // نقطة البداية التي يبدأ منها تنفيذ البرنامج.
        public static void Main(string[] args)
        {
            // ============================================================
            // 1. إنشاء WebApplication Builder
            // ============================================================

            // إنشاء Builder الذي سنستخدمه لتجهيز التطبيق.
            // args تستقبل أي Arguments يتم تمريرها عند تشغيل التطبيق.
            var builder = WebApplication.CreateBuilder(args);

            // ============================================================
            // 2. إضافة MVC / API Controllers
            // ============================================================

            // تسجيل خدمات Controllers داخل Dependency Injection Container.
            // يسمح لنا بإنشاء API Endpoints باستخدام Controllers.
            builder.Services.AddControllers();

            // ============================================================
            // 3. تسجيل AppDbContext
            // ============================================================

            // تسجيل DbContext حتى نتمكن من استخدامه داخل Services وRepositories.
            builder.Services.AddDbContext<AppDbContext>(options =>

                // تحديد أن قاعدة البيانات المستخدمة هي SQL Server.
                options.UseSqlServer(

                    // قراءة Connection String من appsettings.json.
                    // testproject هو اسم Connection String داخل ملف الإعدادات.
                    builder.Configuration.GetConnectionString("testproject")
                )
            );

            // إضافة Distributed Memory Cache.
            // تخزين البيانات مؤقتاً في ذاكرة التطبيق.
            // يُستخدم هنا كوسيلة لتخزين Session Data.
            builder.Services.AddDistributedMemoryCache();

            // ============================================================
            // 4. إعداد Session
            // ============================================================

            // تسجيل خدمة Session داخل التطبيق.
            builder.Services.AddSession(options =>
            {
                // تحديد مدة انتهاء الـ Session بعد 30 دقيقة من عدم النشاط.
                options.IdleTimeout = TimeSpan.FromMinutes(30);

                // منع JavaScript في المتصفح من الوصول إلى Session Cookie.
                // يساعد على الحماية من بعض هجمات XSS.
                options.Cookie.HttpOnly = true;

                // اعتبار Cookie ضرورية للتطبيق حتى مع إعدادات موافقة Cookies.
                options.Cookie.IsEssential = true;
            });

            // ============================================================
            // 5. إعداد CORS
            // ============================================================

            // CORS يسمح للـ Frontend بالتعامل مع الـ API
            // حتى لو كان يعمل على Domain أو Port مختلف.
            builder.Services.AddCors(options =>
            {
                // إنشاء CORS Policy باسم AllowNextJs.
                options.AddPolicy("AllowNextJs", policy =>
                {
                    // تحديد المصادر المسموح لها بالتعامل مع الـ API.
                    policy
                        .WithOrigins(
                            // السماح للـ Next.js الذي يعمل على HTTP.
                            "http://localhost:3000",

                            // السماح للـ Next.js الذي يعمل على HTTPS.
                            "https://localhost:3000"
                        )

                        // السماح بإرسال جميع أنواع HTTP Headers.
                        .AllowAnyHeader()

                        // السماح بجميع HTTP Methods مثل GET وPOST وPUT وDELETE.
                        .AllowAnyMethod();
                });
            });

            // ============================================================
            // 6. قراءة إعدادات JWT
            // ============================================================

            // ربط Section الخاصة بالـ JWT الموجودة في appsettings.json
            // بكلاس JwtSettings حتى يمكن حقنها باستخدام IOptions.
            builder.Services.Configure<JwtSettings>(
                // قراءة القسم الذي يحمل اسم SectionName.
                builder.Configuration.GetSection(JwtSettings.SectionName)
            );

            // ============================================================
            // 7. تحميل JWT Settings
            // ============================================================

            // قراءة إعدادات JWT وتحويلها إلى Object من نوع JwtSettings.
            var jwtSettings = builder.Configuration

                // تحديد القسم الذي يحتوي على إعدادات JWT.
                .GetSection(JwtSettings.SectionName)

                // تحويل الإعدادات الموجودة في Configuration إلى Object.
                .Get<JwtSettings>()

                // إذا لم يتم العثور على الإعدادات يتم إيقاف التطبيق
                // وإظهار Exception بدلاً من تشغيل التطبيق بإعدادات ناقصة.
                ?? throw new InvalidOperationException(
                    "JWT settings are not configured correctly."
                );

            // ============================================================
            // 8. إعداد Authentication باستخدام JWT Bearer
            // ============================================================

            // تسجيل Authentication Services داخل Dependency Injection.
            builder.Services
                .AddAuthentication(options =>
                {
                    // تحديد Authentication Scheme الافتراضي.
                    // سيتم استخدام JWT Bearer للتحقق من هوية المستخدم.
                    options.DefaultAuthenticateScheme =
                        JwtBearerDefaults.AuthenticationScheme;

                    // تحديد Scheme المسؤول عن Challenge.
                    // يتم استخدامه عند عدم وجود Token صالح.
                    options.DefaultChallengeScheme =
                        JwtBearerDefaults.AuthenticationScheme;
                })

                // ========================================================
                // 9. إعداد JWT Bearer Authentication
                // ========================================================

                // تحديد طريقة التحقق من Access Token باستخدام JWT Bearer.
                .AddJwtBearer(options =>
                {
                    // إعداد جميع القواعد المستخدمة للتحقق من صحة JWT.
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        // التأكد من أن الـ Token تم توقيعه باستخدام المفتاح الصحيح.
                        ValidateIssuerSigningKey = true,

                        // إنشاء المفتاح السري المستخدم للتحقق من Signature.
                        IssuerSigningKey = new SymmetricSecurityKey(

                            // تحويل SecretKey من String إلى Byte Array.
                            Encoding.UTF8.GetBytes(jwtSettings.SecretKey)
                        ),

                        // تفعيل التحقق من Issuer.
                        ValidateIssuer = true,

                        // تحديد الـ Issuer الصحيح المتوقع داخل Token.
                        ValidIssuer = jwtSettings.Issuer,

                        // تفعيل التحقق من Audience.
                        ValidateAudience = true,

                        // تحديد الـ Audience الصحيح المتوقع داخل Token.
                        ValidAudience = jwtSettings.Audience,

                        // التأكد من أن Token لم تنتهِ صلاحيته.
                        ValidateLifetime = true,

                        // إلغاء فترة السماح الإضافية بعد انتهاء صلاحية Token.
                        ClockSkew = TimeSpan.Zero,

                        // تحديد نوع Claim المسؤول عن تخزين Role.
                        // مهم حتى تعمل [Authorize(Roles = "Administrator")] بشكل صحيح.
                        RoleClaimType = ClaimTypes.Role
                    };

                    // ====================================================
                    // 10. تخصيص Responses الخاصة بـ JWT
                    // ====================================================

                    // إنشاء Events للتحكم في سلوك JWT Authentication.
                    options.Events = new JwtBearerEvents
                    {
                        // تنفيذ هذا الحدث عند فشل التحقق من JWT.
                        OnAuthenticationFailed = context =>
                        {
                            // طباعة رسالة توضح حدوث فشل في Authentication.
                            Console.WriteLine("========== JWT AUTHENTICATION FAILED ==========");

                            // طباعة تفاصيل الخطأ الذي تسبب في فشل Authentication.
                            Console.WriteLine(context.Exception.Message);

                            // طباعة اسم نوع الـ Exception.
                            Console.WriteLine(context.Exception.GetType().Name);

                            // طباعة نهاية رسالة الخطأ.
                            Console.WriteLine("===============================================");

                            // إخبار التطبيق أن تنفيذ هذا الحدث انتهى.
                            return Task.CompletedTask;
                        },

                        // ------------------------------------------------
                        // 10.1 حالة 401 Unauthorized
                        // ------------------------------------------------

                        // يتم تنفيذ هذا الحدث عندما لا يوجد Token صالح
                        // أو عندما يفشل Authentication.
                        OnChallenge = async context =>
                        {
                            // منع JWT Middleware من إنشاء Response الافتراضي.
                            // لأننا سننشئ Response مخصصاً بأنفسنا.
                            context.HandleResponse();

                            // تحديد HTTP Status Code ليكون 401.
                            context.Response.StatusCode =
                                StatusCodes.Status401Unauthorized;

                            // تحديد نوع البيانات التي سيتم إرجاعها للعميل.
                            context.Response.ContentType = "application/json";

                            // إرسال JSON Response يحتوي على تفاصيل الخطأ.
                            await context.Response.WriteAsync(

                                // تحويل Object إلى JSON String.
                                JsonSerializer.Serialize(new
                                {
                                    // عنوان الخطأ.
                                    title = "Unauthorized",

                                    // كود HTTP الخاص بالخطأ.
                                    status = 401,

                                    // نوع الخطأ الذي حدث أثناء Authentication.
                                    error = context.Error,

                                    // وصف الخطأ.
                                    errorDescription = context.ErrorDescription,

                                    // رابط يوضح تفاصيل الخطأ إن وجد.
                                    errorUri = context.ErrorUri
                                })
                            );
                        },

                        // ------------------------------------------------
                        // 10.2 حالة 403 Forbidden
                        // ------------------------------------------------

                        // يتم تنفيذ هذا الحدث عندما يكون المستخدم مسجل الدخول
                        // ولكنه لا يمتلك Role أو Permission المطلوبة.
                        OnForbidden = async context =>
                        {
                            // تحديد HTTP Status Code ليكون 403.
                            context.Response.StatusCode =
                                StatusCodes.Status403Forbidden;

                            // تحديد نوع البيانات التي سيتم إرجاعها.
                            context.Response.ContentType = "application/json";

                            // إرسال رسالة JSON توضح أن المستخدم لا يمتلك الصلاحية.
                            await context.Response.WriteAsync(
                                """{"title":"Forbidden","status":403}"""
                            );
                        }
                    };
                });

            // ============================================================
            // 11. إضافة Authorization
            // ============================================================

            // تسجيل Authorization Services.
            // مسؤولة عن التحقق من Roles و Policies و Permissions.
            builder.Services.AddAuthorization();

            // ============================================================
            // 12. تسجيل Infrastructure Layer
            // ============================================================

            // تسجيل الخدمات الموجودة في Infrastructure Layer.
            // مثل Repositories و Services و JWT Service وغيرها.
            builder.Services.AddInfrastructure();

            // تسجيل HttpClient Factory.
            // يسمح بإنشاء وإدارة HttpClient لإرسال HTTP Requests
            // إلى APIs أو خدمات خارجية.
            builder.Services.AddHttpClient();

            // ============================================================
            // 13. إعداد Rate Limiting
            // ============================================================

            // تسجيل Rate Limiter للتحكم في عدد Requests.
            builder.Services.AddRateLimiter(options =>

                // إنشاء Fixed Window Limiter باسم api.
                options.AddFixedWindowLimiter("api", opt =>
                {
                    // السماح بحد أقصى 50 Request خلال الفترة المحددة.
                    opt.PermitLimit = 50;

                    // تحديد الفترة الزمنية بدقيقة واحدة.
                    opt.Window = TimeSpan.FromMinutes(1);
                })
            );

            // ============================================================
            // 14. إعداد Output Caching
            // ============================================================

            // تسجيل خدمة Output Cache.
            // تسمح بتخزين HTTP Responses مؤقتاً لتقليل تكرار تنفيذ العمليات.
            builder.Services.AddOutputCache(options =>
            {
                // إنشاء Cache Policy باسم ProductsExportPolicy.
                options.AddPolicy("ProductsExportPolicy", policy =>

                    // تحديد مدة الاحتفاظ بالـ Response في Cache بخمس دقائق.
                    policy.Expire(TimeSpan.FromMinutes(5))
                );
            });

            // ============================================================
            // 15. بناء الـ Application
            // ============================================================

            // إنشاء التطبيق النهائي باستخدام الإعدادات والخدمات السابقة.
            var app = builder.Build();

            // ============================================================
            // 16. إعداد Middleware Pipeline
            // ============================================================

            // تفعيل Output Cache Middleware.
            // يجب استخدامه حتى يتم تطبيق سياسات الـ Output Cache.
            app.UseOutputCache();

            // تشغيل Global Exception Middleware.
            // مسؤولة عن التقاط Exceptions غير المعالجة
            // وإرجاع Response مناسب بدلاً من إظهار تفاصيل الأخطاء للمستخدم.
            app.UseMiddleware<GlobalExceptionMiddleware>();

            // تفعيل Session Middleware.
            // يسمح للـ Controllers باستخدام HttpContext.Session.
            app.UseSession();

            // إجبار Requests التي تستخدم HTTP على التحويل إلى HTTPS.
            app.UseHttpsRedirection();

            // تفعيل Static Files Middleware.
            // يسمح بعرض الملفات الثابتة مثل الصور وCSS وJavaScript.
            app.UseStaticFiles();

            // تفعيل CORS باستخدام Policy التي أنشأناها سابقاً.
            // السماح للـ Next.js بالتعامل مع الـ API.
            app.UseCors("AllowNextJs");

            // تفعيل Authentication.
            // التحقق من هوية المستخدم باستخدام JWT Token.
            app.UseAuthentication();

            // تفعيل Authorization.
            // التحقق من صلاحيات المستخدم بعد معرفة هويته.
            app.UseAuthorization();

            // ربط Controllers بالـ Application.
            // يجعل جميع API Endpoints الموجودة في Controllers متاحة.
            app.MapControllers();

            // تفعيل Rate Limiting Middleware.
            // يسمح بتطبيق حدود عدد Requests على Endpoints
            // التي تم تحديد سياسة Rate Limiting لها.
            app.UseRateLimiter();

            // ============================================================
            // 17. تشغيل التطبيق
            // ============================================================

            // تشغيل Web Application والاستمرار في استقبال Requests.
            app.Run();
        }
    }
}
