namespace CommerceShop.Controllers
{
    /// <summary>
    /// Admin authentication controller.
    /// Base route: /api/admin/auth
    /// Endpoints:
    ///   POST   /api/admin/auth/login           → issue Access + Refresh token
    ///   POST   /api/admin/auth/refresh-token   → rotate refresh token
    ///   POST   /api/admin/auth/logout          → revoke refresh token
    ///   GET    /api/admin/auth/me              → current user info [Authorize]
    /// </summary>
    [ApiController]
    [Route("api/admin/auth")]
    [Produces("application/json")]
    public sealed class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            IAuthService authService,
            ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }
        // =========================================================================
        // POST /api/admin/auth/Register
        // =========================================================================

        /// <summary>
        /// Creates a new admin user account.
        /// Rules:
        ///   - Anyone call this endpoint.
        ///   - Email must be unique across all users (active or not).
        ///   - Password and ConfirmPassword must match.
        ///   - RoleName must be a valid existing role.
        ///   - The new account is active by default.
        ///   - No tokens are issued — the new user must log in separately.
        /// </summary>
        [HttpPost("Register")]
        [ProducesResponseType(typeof(RegisterResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> RegisterAsync(
            [FromForm] RegisterRequestDto request,
            CancellationToken cancellationToken = default)
        {
            // [ApiController] handles [Required], [EmailAddress], [MinLength] automatically.
            // Password == ConfirmPassword and role existence are validated in the service.

            var result = await _authService.RegisterAsync(
                request,
                cancellationToken);

            if (!result.IsSuccess)
            {
                // Distinguish duplicate email (409) from other validation errors (400)
                bool isConflict = result.ErrorMessage!
                    .Contains("already exists", StringComparison.OrdinalIgnoreCase);

                if (isConflict)
                    return Conflict(new ProblemDetails
                    {
                        Title = "Email already in use.",
                        Detail = result.ErrorMessage,
                        Status = StatusCodes.Status409Conflict
                    });

                return BadRequest(new ProblemDetails
                {
                    Title = "Registration failed.",
                    Detail = result.ErrorMessage,
                    Status = StatusCodes.Status400BadRequest
                });
            }
            // 
            _logger.LogInformation(
                "New admin registered by {RegisteredBy} — newUserId: {NewUserId}",
                User.FindFirstValue(ClaimTypes.Email),
                result.Value!.Id);

            // 201 Created with the Location header pointing to the new user
            return Ok(result);
        }
        [HttpPost("VerifyEmail")]
        public async Task<IActionResult> VerifyEmail(
            [FromBody] VerifyEmailRequestDto request,
            CancellationToken cancellationToken)
        {
            var result = await _authService.VerifyEmailAsync(
                request,
                cancellationToken);

            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
        // =========================================================================
        // POST /api/admin/auth/register
        // =========================================================================

        /// <summary>
        /// Creates a new admin user account.
        ///
        /// Rules:
        ///   - Only SuperAdmin can call this endpoint.
        ///   - Email must be unique across all users (active or not).
        ///   - Password and ConfirmPassword must match.
        ///   - RoleName must be a valid existing role.
        ///   - The new account is active by default.
        ///   - No tokens are issued — the new user must log in separately.
        /// </summary>
        [HttpPost("CreateUserByAdmin")]
        [Authorize(Roles = "Administrator")]
        [ProducesResponseType(typeof(RegisterResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateUserByAdminAsync(
            RegisterRequestDto request,
            CancellationToken cancellationToken = default)
        {
            // [ApiController] handles [Required], [EmailAddress], [MinLength] automatically.
            // Password == ConfirmPassword and role existence are validated in the service.

            var result = await _authService.CreateUserByAdminAsync(request, cancellationToken);

            if (!result.IsSuccess)
            {
                // Distinguish duplicate email (409) from other validation errors (400)
                bool isConflict = result.ErrorMessage!
                    .Contains("already exists", StringComparison.OrdinalIgnoreCase);

                if (isConflict)
                    return Conflict(new ProblemDetails
                    {
                        Title = "Email already in use.",
                        Detail = result.ErrorMessage,
                        Status = StatusCodes.Status409Conflict
                    });

                return BadRequest(new ProblemDetails
                {
                    Title = "Registration failed.",
                    Detail = result.ErrorMessage,
                    Status = StatusCodes.Status400BadRequest
                });
            }

            _logger.LogInformation(
                "New admin registered by {RegisteredBy} — newUserId: {NewUserId}",
                User.FindFirstValue(ClaimTypes.Email),
                result.Value!.Id);

            // 201 Created with the Location header pointing to the new user
            return StatusCode(StatusCodes.Status201Created, result.Value);
        }
        // =========================================================================
        // POST api/admin/auth/login
        // =========================================================================

        /// <summary>
        /// Authenticates an admin user and returns an Access Token + Refresh Token.
        /// The Access Token is a short-lived JWT (30 min).
        /// The Refresh Token is a long-lived opaque token (7 days).
        /// </summary>
        [HttpPost("login")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login(
            LoginRequestDTO request,
            CancellationToken cancellationToken = default)
        {
            // Model validation (Required, EmailAddress, MinLength) is handled
            // automatically by [ApiController] — returns 400 if invalid.

            var result = await _authService.LoginAsync(request, cancellationToken);

            if (!result.IsSuccess)
            {
                // Return 401 — don't reveal whether it was the email or the password
                return Unauthorized(new ProblemDetails
                {
                    Title = "Authentication failed.",
                    Detail = result.ErrorMessage,
                    Status = StatusCodes.Status401Unauthorized
                });
            }

            return Ok(result.Value);
        }

        // =========================================================================
        // POST /api/admin/auth/refresh-token
        // =========================================================================

        /// <summary>
        /// Exchanges a valid Refresh Token for a new Access Token + rotated Refresh Token.
        /// The old refresh token is revoked immediately (token rotation).
        /// </summary>
        [HttpPost("refresh-token")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> RefreshToken(
            [FromBody] RefreshTokenRequest request,
            CancellationToken cancellationToken = default)
        {
            var result = await _authService.RefreshTokenAsync(request, cancellationToken);

            if (!result.IsSuccess)
            {
                return Unauthorized(new ProblemDetails
                {
                    Title = "Token refresh failed.",
                    Detail = result.ErrorMessage,
                    Status = StatusCodes.Status401Unauthorized
                });
            }

            return Ok(result.Value);
        }

        // =========================================================================
        // POST /api/admin/auth/logout
        // =========================================================================

        /// <summary>
        /// Revokes the provided Refresh Token, ending the current session.
        /// The Access Token remains technically valid until it expires naturally
        /// (max 30 min) — this is acceptable given its short lifetime.
        /// For immediate invalidation of Access Tokens, implement a token blocklist.
        /// </summary>
        [HttpPost("logout")]
        [AllowAnonymous]   // We accept the refresh token in the body — no JWT needed
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Logout(
            LogoutRequest request,
            CancellationToken cancellationToken = default)
        {
            // We always return 204 even if the token was already expired/revoked.
            // This prevents token enumeration attacks.
            await _authService.LogoutAsync(request, cancellationToken);

            return NoContent();
        }

        // =========================================================================
        // GET /api/admin/auth/me
        // =========================================================================

        /// <summary>
        /// Returns the authenticated admin's profile and role.
        /// Requires a valid JWT Access Token in the Authorization header:
        ///   Authorization: Bearer {accessToken}
        /// </summary>

        [HttpGet("me")]
        [Authorize]
        [ProducesResponseType(typeof(CurrentUserResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Me(
            CancellationToken cancellationToken = default)
        {
            string? userIdClaim = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            Console.WriteLine($"userIdClaim: {userIdClaim}");

            if (!Guid.TryParse(userIdClaim, out Guid userId))
            {
                return Unauthorized(new ProblemDetails
                {
                    Title = "Invalid token claims.",
                    Status = StatusCodes.Status401Unauthorized
                });
            }

            var result = await _authService.GetCurrentUserAsync(
                userId.ToString(),
                cancellationToken
            );

            if (!result.IsSuccess)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "User not found.",
                    Detail = result.ErrorMessage,
                    Status = StatusCodes.Status404NotFound
                });
            }

            return Ok(result.Value);
        }


        // https://localhost:7227/api/admin/auth/TestAuth
        [HttpGet("TestAuth")]
        [Authorize(Roles = "Administrator")]
        public IActionResult TestAuth()
        {
            return Ok(new
            {
                IsAuthenticated = User.Identity?.IsAuthenticated,

                Name = User.Identity?.Name,

                UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value,

                Email = User.FindFirst(ClaimTypes.Email)?.Value,

                Role = User.FindFirst(ClaimTypes.Role)?.Value,

                Roles = User.Claims
                    .Where(c => c.Type == ClaimTypes.Role)
                    .Select(c => c.Value)
                    .ToList()
            });
        }
    }
}
