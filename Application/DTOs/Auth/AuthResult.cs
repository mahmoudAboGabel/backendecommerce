namespace CommerceShop.Application.DTOs.Auth
{
    public sealed record AuthResult<T>
    {
        public T? Value { get; init; }
        public string? ErrorMessage { get; init; }
        public bool IsSuccess => ErrorMessage is null;

        public static AuthResult<T> Success(T value) => new() { Value = value };
        public static AuthResult<T> Fail(string error) => new() { ErrorMessage = error };
    }
}
