using JWTAuthenticationAPI.Entity;
using JWTAuthenticationAPI.Models;

namespace JWTAuthenticationAPI.Services {
    public interface IAuthenticationAPI {

        public Task<User?> Register(UserDto requast);

        public Task<TokenResponceDto?> RefreshTokensAsync(RefreshTokenRequestDto request);

        public Task<TokenResponceDto?> Login(UserDto requast);

    }
}
