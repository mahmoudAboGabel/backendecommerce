namespace CommerceShop.Application.Services
{
    // =============================================================================
    // Implementation
    // =============================================================================
    public sealed class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly ICitieRepo _CitieRepo;
        private readonly IRefreshTokenRepository _refreshTokenRepo;
        private readonly IPendingRegistrationRepo _pendingRegistrationRepo;
        private readonly IJwtService _jwtService;
        private readonly IEmailService _emailService;
        private readonly IFileService _FileService;
        private readonly IUnitOfWork _UnitOfWork;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            IUserRepository userRepo,
            ICitieRepo citieRepo,
            IRefreshTokenRepository refreshTokenRepo,
            IPendingRegistrationRepo pendingRegistrationRepo,
            IJwtService jwtService,
            IEmailService emailService,
            IFileService fileService,
            ILogger<AuthService> logger,
            IUnitOfWork unitOfWork)
        {
            _userRepo = userRepo;
            _CitieRepo = citieRepo;
            _refreshTokenRepo = refreshTokenRepo;
            _pendingRegistrationRepo = pendingRegistrationRepo;
            _jwtService = jwtService;
            _emailService = emailService;
            _FileService = fileService;
            _logger = logger;
            _UnitOfWork = unitOfWork;
        }
        // =========================================================================
        // REGISTER cUSTOMER
        // =========================================================================
        public async Task<AuthResult<RegisterResponseDto>> RegisterAsync(
            RegisterRequestDto request,
            CancellationToken cancellationToken = default)
        {
            // 1. Passwords match
            if (request.Password != request.ConfirmPassword)
            {
                return AuthResult<RegisterResponseDto>
                    .Fail("Password and ConfirmPassword do not match.");
            }

            // 2. Email uniqueness check
            bool emailTaken = await _userRepo.ExistsAsync(
                u => u.Email == request.Email,
                cancellationToken);

            if (emailTaken)
            {
                _logger.LogWarning(
                    "Registration failed — email already in use: {Email}",
                    request.Email);

                return AuthResult<RegisterResponseDto>
                    .Fail("An account with this email address already exists.");
            }

            // 3. Validate role
            Role? role = await _userRepo.GetRoleByNameAsync(
                request.RoleName,
                cancellationToken);

            if (role is null)
            {
                return AuthResult<RegisterResponseDto>
                    .Fail($"Role '{request.RoleName}' does not exist.");
            }

            // 4. Hash password
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(
                request.Password,
                workFactor: 12);

            // 5. Generate OTP
            string otp = _jwtService.GenerateOtp();

            // 6. Hash OTP before storing it
            string otpHash = BCrypt.Net.BCrypt.HashPassword(otp);

            // save Image Useres in temp folder
            string tempImagePath = await _FileService.SaveImagesAsync(request.FormFile, "temp");

            // 7. Create pending registration
            var pendingRegistration = new PendingRegistration
            {
                Id = Guid.NewGuid(),

                FullName = request.FullName.Trim(),

                Email = request.Email.Trim().ToLowerInvariant(),

                PhoneNumber = request.PhoneNumber.Trim(),

                PasswordHash = passwordHash,

                RoleName = role.Name,

                Area = request.Area,
                CityId = request.CityId,
                Address = request.Address,
                ProfileImage = tempImagePath,

                EmailConfirmed = false,

                OtpHash = otpHash,

                OtpExpiresAt = DateTime.UtcNow.AddMinutes(10),

                OtpAttempts = 0,

                CreatedAt = DateTime.UtcNow
            };

            // التأكد من وجود الصورة
            if (request.FormFile == null)
                return AuthResult<RegisterResponseDto>
                    .Fail("Enter Image ,please");


            // 8. Save pending registration
            await _pendingRegistrationRepo.AddAsync(
                pendingRegistration,
                cancellationToken);

            await _UnitOfWork.SaveChangesAsync();

            // 9. Send OTP to Gmail
            await _emailService.SendRegistrationOtpAsync(
                pendingRegistration.Email,
                pendingRegistration.FullName,
                otp,
                cancellationToken);

            _logger.LogInformation(
                "Registration OTP sent to {Email}",
                pendingRegistration.Email);

            // get city 
            var city = await _CitieRepo.GetByIdAsync(pendingRegistration.CityId);
            // 10. Don't create ApplicationUser yet
            return AuthResult<RegisterResponseDto>.Success(
                new RegisterResponseDto
                {
                    Id = pendingRegistration.Id.ToString(),

                    FullName = pendingRegistration.FullName,

                    Email = pendingRegistration.Email,

                    PhoneNumber = pendingRegistration.PhoneNumber,

                    ProfileImage = pendingRegistration.ProfileImage,

                    Role = role.Name,

                    Citie = city.Name,

                    EmailConfirmed = false,

                    IsActive = false,

                    CreatedAt = pendingRegistration.CreatedAt

                    // لا يوجد Tokens هنا
                });
        }
        // VerifyEmailAsync
        public async Task<AuthResult<AuthResponse>> VerifyEmailAsync(
            VerifyEmailRequestDto request,
            CancellationToken cancellationToken = default)
        {
            // =========================================================
            // 1. Get pending registration
            // =========================================================

            PendingRegistration? pending =
                await _pendingRegistrationRepo.GetByIdAsync(
                    request.RegistrationId,
                    cancellationToken);

            if (pending is null)
            {
                return AuthResult<AuthResponse>
                    .Fail("Registration request was not found or has expired.");
            }


            // =========================================================
            // 2. Check OTP expiration
            // =========================================================

            if (pending.OtpExpiresAt < DateTime.UtcNow)
            {
                return AuthResult<AuthResponse>
                    .Fail("The OTP has expired. Please request a new OTP.");
            }


            // =========================================================
            // 3. Check OTP attempts
            // =========================================================

            const int maxAttempts = 5;

            if (pending.OtpAttempts >= maxAttempts)
            {
                return AuthResult<AuthResponse>
                    .Fail(
                        "Maximum OTP attempts exceeded. Please request a new OTP.");
            }


            // =========================================================
            // 4. Increment attempts
            // =========================================================

            pending.OtpAttempts++;


            // =========================================================
            // 5. Verify OTP
            // =========================================================

            bool otpValid = BCrypt.Net.BCrypt.Verify(
                request.Otp,
                pending.OtpHash);

            if (!otpValid)
            {
                await _UnitOfWork.SaveChangesAsync();

                return AuthResult<AuthResponse>
                    .Fail("Invalid OTP.");
            }


            // =========================================================
            // 6. Check email again
            // =========================================================

            bool emailTaken =
                await _userRepo.ExistsAsync(
                    u => u.Email == pending.Email,
                    cancellationToken);

            if (emailTaken)
            {
                return AuthResult<AuthResponse>
                    .Fail(
                        "An account with this email address already exists.");
            }


            // =========================================================
            // 7. Get Role
            // =========================================================

            Role? role =
                await _userRepo.GetRoleByNameAsync(
                    pending.RoleName,
                    cancellationToken);

            if (role is null)
            {
                return AuthResult<AuthResponse>
                    .Fail(
                        $"Role '{pending.RoleName}' does not exist.");
            }

            // =========================================================
            // 8. Create ApplicationUser
            // =========================================================

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid().ToString(),

                FullName = pending.FullName,

                Email = pending.Email,

                PhoneNumber = pending.PhoneNumber,

                Address = pending.Address,

                Area = pending.Area,

                PasswordHash = pending.PasswordHash,

                RoleId = role.Id,

                CityId = pending.CityId,

                IsActive = true,

                EmailConfirmed = true,

                CreatedAt = DateTime.UtcNow,

                UpdatedAt = DateTime.UtcNow,

                LastLoginAt = DateTime.UtcNow
            };
            // نقل الصورة من فولدر ألى فولدر
            string? finalImagePath =
                await _FileService.MoveRegistrationImageAsync(
                    pending.ProfileImage,
                    user.Id);
            user.ProfileImage = finalImagePath;
            // =========================================================
            // 9. Save ApplicationUser
            // =========================================================
            await _UnitOfWork.BeginTransactionAsync();
            await _userRepo.AddAsync(
                user,
                cancellationToken);

            await _UnitOfWork.SaveChangesAsync();


            // =========================================================
            // 10. Generate Access Token
            // =========================================================

            string accessToken =
               await _jwtService.GenerateAccessToken(user);


            // =========================================================
            // 11. Generate Refresh Token
            // =========================================================

            string refreshToken =
                _jwtService.GenerateRefreshTokenValue();

            string refreshTokenHash =
                _jwtService.HashToken(refreshToken);

            // =========================================================
            // 12. Create RefreshToken entity
            // =========================================================

            var refreshTokenEntity = new RefreshToken
            {
                UserId = user.Id,

                Token = refreshTokenHash,

                CreatedAt = DateTime.UtcNow,

                ExpiresAt = DateTime.UtcNow.AddDays(
                    _jwtService.RefreshTokenLifetimeDays),

            };


            // =========================================================
            // 13. Save Refresh Token
            // =========================================================

            await _refreshTokenRepo.AddAsync(
                refreshTokenEntity);


            // =========================================================
            // 14. Delete Pending Registration
            // =========================================================

            _pendingRegistrationRepo.Remove(pending);


            // =========================================================
            // 15. Save everything
            // =========================================================

            await _UnitOfWork.SaveChangesAsync();
            await _UnitOfWork.CommitTransactionAsync();
            // get user
            //var userdata = await _userRepo.GetByExpretionAsync(
            //    u => u.Id == user.Id.Trim(),
            //    cancellationToken,
            //    u => u.Role);
            // =========================================================
            // 16. Return Auth Response
            // =========================================================
            UserInfoDto userInfo = new UserInfoDto();
            userInfo.Id = user.Id;
            userInfo.FullName = user.FullName;
            userInfo.Email = user.Email;
            userInfo.Role = role.Name;
            // userInfo.Role = user.Role?.Name;
            var response = new AuthResponse
            {
                AccessToken = accessToken,

                RefreshToken = refreshToken,

                ExpiresIn =
                    _jwtService.AccessTokenLifetimeSeconds,

                User = userInfo
            };


            return AuthResult<AuthResponse>
                .Success(response);
        }

        // =========================================================================
        // REGISTER ADMIN
        // =========================================================================

        public async Task<AuthResult<RegisterResponseDto>> CreateUserByAdminAsync(
            RegisterRequestDto request,
            CancellationToken cancellationToken = default)
        {
            // 1. Validate Passwords
            if (request.Password != request.ConfirmPassword)
            {
                return AuthResult<RegisterResponseDto>
                    .Fail("Password and ConfirmPassword do not match.");
            }

            // 2. Validate Email
            if (string.IsNullOrWhiteSpace(request.Email))
            {
                return AuthResult<RegisterResponseDto>
                    .Fail("Email is required.");
            }

            bool emailTaken = await _userRepo.ExistsAsync(
                u => u.Email == request.Email,
                cancellationToken);

            if (emailTaken)
            {
                _logger.LogWarning(
                    "Admin registration failed — email already in use: {Email}",
                    request.Email);

                return AuthResult<RegisterResponseDto>
                    .Fail("An account with this email address already exists.");
            }

            // 3. Get Administrator Role
            // لا نعتمد على RoleId القادم من Frontend
            Role? role = await _userRepo.GetRoleByNameAsync(
                "Administrator",
                cancellationToken);

            if (role is null)
            {
                return AuthResult<RegisterResponseDto>
                    .Fail("Administrator role does not exist.");
            }

            // 4. Hash Password
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(
                request.Password,
                workFactor: 12);

            // 5. Validate Profile Image
            string tempImagePath = "";
            if (request.FormFile != null)
            {
                // 6. Save Image Temporarily
                tempImagePath = await _FileService.SaveImagesAsync(
                    request.FormFile,
                    "temp");
            }
            // 7. Generate OTP
            string otp = _jwtService.GenerateOtp();

            // 8. Hash OTP
            string otpHash = BCrypt.Net.BCrypt.HashPassword(otp);

            // 9. Create Pending Registration
            var pendingRegistration = new PendingRegistration
            {
                Id = Guid.NewGuid(),

                FullName = request.FullName.Trim(),

                Email = request.Email.Trim().ToLowerInvariant(),

                PhoneNumber = request.PhoneNumber.Trim(),

                PasswordHash = passwordHash,

                // Force Administrator Role
                RoleName = role.Name,

                CityId = request.CityId,
                
                Area = request.Area,

                Address = request.Address,

                ProfileImage = tempImagePath,

                EmailConfirmed = false,

                OtpHash = otpHash,

                OtpExpiresAt = DateTime.UtcNow.AddMinutes(10),

                OtpAttempts = 0,

                CreatedAt = DateTime.UtcNow
            };

            // 10. Save Pending Registration
            await _pendingRegistrationRepo.AddAsync(
                pendingRegistration,
                cancellationToken);

            await _UnitOfWork.SaveChangesAsync();

            // 11. Send OTP To Email
            await _emailService.SendRegistrationOtpAsync(
                pendingRegistration.Email,
                pendingRegistration.FullName,
                otp,
                cancellationToken);

            _logger.LogInformation(
                "Administrator registration OTP sent — Email: {Email}",
                pendingRegistration.Email);

            // 12. Return Registration Information
            // No ApplicationUser or Tokens before OTP verification

            return AuthResult<RegisterResponseDto>.Success(
                new RegisterResponseDto
                {
                    Id = pendingRegistration.Id.ToString(),

                    FullName = pendingRegistration.FullName,

                    Email = pendingRegistration.Email,

                    PhoneNumber = pendingRegistration.PhoneNumber,

                    ProfileImage = pendingRegistration.ProfileImage,

                    Role = role.Name,

                    EmailConfirmed = false,

                    IsActive = false,

                    CreatedAt = pendingRegistration.CreatedAt
                });
        }

        // =========================================================================
        // LOGIN
        // =========================================================================

        public async Task<AuthResult<AuthResponse>> LoginAsync(
            LoginRequestDTO request,
            CancellationToken cancellationToken = default)
        {
            // ── 1. Find user by email ────────────────────────────────────────────
            ApplicationUser? user = await _userRepo.GetByExpretionAsync(u => u.Email == request.Email, cancellationToken,u => u.Role);

            if (user is null)
            {
                // Use vague message — don't hint whether it's the email or password
                _logger.LogWarning("Login failed — email not found: {Email}", request.Email);
                return AuthResult<AuthResponse>.Fail("Invalid email or password.");
            }

            // ── 2. Verify password against BCrypt hash ───────────────────────────
            bool passwordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

            if (!passwordValid)
            {
                _logger.LogWarning(
                    "Login failed — wrong password for userId: {UserId}", user.Id);
                return AuthResult<AuthResponse>.Fail("Invalid email or password.");
            }

            // ── 3. Issue tokens ──────────────────────────────────────────────────
            AuthResponse response = await IssueTokensAsync(user, cancellationToken);

            // ── 4. Update LastLoginAt (fire-and-forget — we don't block on it) ──
            await _userRepo.UpdateLastLoginAsync(user.Id, cancellationToken);

            _logger.LogInformation(
                "Login successful — userId: {UserId} | role: {Role}",
                user.Id, user.Role.Name);

            return AuthResult<AuthResponse>.Success(response);
        }

        // =========================================================================
        // REFRESH TOKEN
        /*
        Access Token انتهى ❌
        ↓
        API ترجع 401
                ↓
        Frontend يكتشف 401
                ↓
        يستدعي تلقائيًا
        POST / api / auth / refresh
        */
        // =========================================================================

        public async Task<AuthResult<AuthResponse>> RefreshTokenAsync(
            RefreshTokenRequest request,
            CancellationToken cancellationToken = default)
        {
            // ── 1. Hash the incoming token to look it up in the DB ───────────────
            string tokenHash = _jwtService.HashToken(request.RefreshToken);

            RefreshToken? stored = await _refreshTokenRepo
                .GetActiveTokenAsync(tokenHash);

            if (stored is null)
            {
                _logger.LogWarning("Refresh token not found or inactive.");
                return AuthResult<AuthResponse>.Fail("Invalid or expired refresh token.");
            }

            // ── 2. Rotate — revoke old token, issue a brand-new pair ────────────
            //    Rotation means each refresh token can only be used once.
            await _refreshTokenRepo.RevokeTokenAsync(tokenHash);

            AuthResponse response = await IssueTokensAsync(stored.User, cancellationToken);

            _logger.LogInformation(
                "Token rotated — userId: {UserId}", stored.UserId);

            return AuthResult<AuthResponse>.Success(response);
        }

        // =========================================================================
        // LOGOUT
        // =========================================================================

        public async Task<AuthResult<bool>> LogoutAsync(
            LogoutRequest request,
            CancellationToken cancellationToken = default)
        {
            string tokenHash = _jwtService.HashToken(request.RefreshToken);

            // Revoke the specific token (this session/device only)
            await _refreshTokenRepo.RevokeTokenAsync(tokenHash);

            _logger.LogInformation("Logout — token revoked.");

            return AuthResult<bool>.Success(true);
        }

        // =========================================================================
        // GET CURRENT USER (/me)
        // =========================================================================

        public async Task<AuthResult<CurrentUserResponse>> GetCurrentUserAsync(
            string userId,
            CancellationToken cancellationToken = default)
        {
            // Get User Dat whith Role
            ApplicationUser? user = await _userRepo.GetByExpretionAsync(u => u.Id == userId, cancellationToken, u => u.Role);

            if (user is null)
                return AuthResult<CurrentUserResponse>.Fail("User not found.");

            return AuthResult<CurrentUserResponse>.Success(new CurrentUserResponse
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                ProfileImage = user.ProfileImage,
                Role = user.Role.Name,
                LastLoginAt = user.LastLoginAt
            });
        }

        // =========================================================================
        // Private Helpers
        // =========================================================================

        /// <summary>
        /// Creates a new Access Token + Refresh Token pair,
        /// persists the hashed refresh token, and returns the AuthResponse.
        /// Extracted to avoid duplication between Login and Refresh flows.
        /// </summary>
        private async Task<AuthResponse> IssueTokensAsync(
            ApplicationUser user,
            CancellationToken cancellationToken)
        {
            // Generate access token (JWT — lives in memory on the client)
            string accessToken = await _jwtService.GenerateAccessToken(user);

            // Generate refresh token raw value (sent to client)
            string refreshTokenValue = _jwtService.GenerateRefreshTokenValue();

            // Hash before storing (only the hash lives in DB)
            string refreshTokenHash = _jwtService.HashToken(refreshTokenValue);

            // Persist the refresh token row
            var refreshToken = new RefreshToken
            {
                UserId = user.Id,
                Token = refreshTokenHash,
                ExpiresAt = DateTime.UtcNow.AddDays(_jwtService.RefreshTokenLifetimeDays),
                CreatedAt = DateTime.UtcNow
            };

            await _refreshTokenRepo.AddAsync(refreshToken);
            await _UnitOfWork.SaveChangesAsync();
            ApplicationUser? userRole = await _userRepo.GetByExpretionAsync(u => u.Email == user.Email, cancellationToken, u => u.Role);

            return new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshTokenValue,    // raw value → sent to client
                ExpiresIn = _jwtService.AccessTokenLifetimeSeconds,
                User = new UserInfoDto
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    Role = userRole.Role.Name
                }
            };
        }
    }
}
