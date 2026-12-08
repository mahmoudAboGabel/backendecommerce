namespace CommerceShop.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResult<RegisterResponseDto>> CreateUserByAdminAsync(
            RegisterRequestDto request,
            CancellationToken cancellationToken = default);

        Task<AuthResult<RegisterResponseDto>> RegisterAsync(
            RegisterRequestDto request,
            CancellationToken cancellationToken = default);

        Task<AuthResult<AuthResponse>> VerifyEmailAsync(
            VerifyEmailRequestDto request,
            CancellationToken cancellationToken = default);

        //Task<AuthResult<AuthResponse>> RefrechTokenAsync(
        //    string refreshToken,
        //    CancellationToken cancellationToken = default);

        Task<AuthResult<AuthResponse>> LoginAsync(
            LoginRequestDTO request,
            CancellationToken cancellationToken = default);

        Task<AuthResult<AuthResponse>> RefreshTokenAsync(
            RefreshTokenRequest request,
            CancellationToken cancellationToken = default);

        Task<AuthResult<bool>> LogoutAsync(
            LogoutRequest request,
            CancellationToken cancellationToken = default);

        Task<AuthResult<CurrentUserResponse>> GetCurrentUserAsync(
            string userId,
            CancellationToken cancellationToken = default);
    }
}
