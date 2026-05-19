using JWTAuthenticationAPI.Data;
using JWTAuthenticationAPI.Entity;

using JWTAuthenticationAPI.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;


namespace JWTAuthenticationAPI.Services {
    public class AuthenticationAPI(UserDbContext context, IConfiguration configuration) : IAuthenticationAPI {

        public async Task<User?> Register(UserDto request) {

            if(await context.Users.AnyAsync(u => u.Name == request.Name)) {
                return null;
            }

            var user = new User();
            var passwordHasher = new PasswordHasher<User>()
              .HashPassword(user, request.Password);

            user.Name = request.Name;
            user.PasswordHash = passwordHasher;

            context.Users.Add(user);
            await context.SaveChangesAsync();

            return user;
        }

        public async Task<TokenResponceDto?> Login(UserDto request) {


            var user = await context.Users.FirstOrDefaultAsync(u => u.Name == request.Name);

            if (user is null) {
                return null;
            }
            if (new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, request.Password)
                == PasswordVerificationResult.Failed) {
                return null;
            }

            return await CreateTokenResponce(user);

        }

        private async Task<TokenResponceDto> CreateTokenResponce(User user) {
            return new TokenResponceDto {

                AccesToken = CreateToken(user),
                RefreshToken = await GenerateAndSaveRefreshToken(user)

            };
        }

        public async Task<TokenResponceDto?> RefreshTokensAsync(RefreshTokenRequestDto request) {
            var user = await ValidateRefreshTokenAsync(request.UserId, request.RefreshToken);
            if (user is null) 
                return null;

            return await CreateTokenResponce(user);
        }

        private async Task<User?> ValidateRefreshTokenAsync(Guid userId, string refreshToken) {
            var user = await context.Users.FindAsync(userId);
            if (user is null || user.RefreshToken != refreshToken
                || user.RefreshTokenExpiryTime <= DateTime.UtcNow) {
                return null;
            }
            return user;
        }

        private string GenerateRefreshToken() {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        private async Task<string> GenerateAndSaveRefreshToken(User user) {
            var refreshToken = GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await context.SaveChangesAsync();
            return refreshToken;    
        }

        private string CreateToken(User user) {
            var claims = new List<Claim> {
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration.GetValue<string>("AppSettings:Token")!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            var tokenDescriptor = new JwtSecurityToken(
                issuer: configuration.GetValue<string>("AppSettings:Issuer"),
                audience: configuration.GetValue<string>("AppSettings:Audience"),
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: creds
                );

            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);

        }

    }

}
