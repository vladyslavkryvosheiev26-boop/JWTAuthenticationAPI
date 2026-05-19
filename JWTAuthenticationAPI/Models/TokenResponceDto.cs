namespace JWTAuthenticationAPI.Models {
    public class TokenResponceDto {

        public required string AccesToken { get; set; }

        public required string RefreshToken { get; set; }

    }
}
