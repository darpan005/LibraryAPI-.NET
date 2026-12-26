using LibraryApi.DTOs;

namespace LibraryApi.Services
{
    public interface IAuthService
    {
        Task<string?> RegisterAsync(RegisterDto dto);
        Task<LoginResult?> LoginAsync(LoginDto dto);
    }
}
namespace LibraryApi.Services
{
    public record LoginResult(string Token, string Role);
}
