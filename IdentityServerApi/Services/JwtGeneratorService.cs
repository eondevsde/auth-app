using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace IdentityServerApi.Services
{
    public interface IJwtGeneratorService
    {
        string GenerateToken(IEnumerable<Claim> claims, string audience);
    }

    public class JwtGeneratorService : IJwtGeneratorService
    {
        private readonly SymmetricSecurityKey _securityKey;
        private readonly string _issuer;
        private readonly double _expiryInMinutes;

        public JwtGeneratorService(IConfiguration configuration)
        {
            var jwtSettings = configuration.GetSection("JwtSettings");
            var securityKey = jwtSettings["SecurityKey"];
            _securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(securityKey!));
            _issuer = jwtSettings["Issuer"];
            _expiryInMinutes = Convert.ToDouble(jwtSettings["ExpiryInMinutes"]);
        }

        public string GenerateToken(IEnumerable<Claim> claims, string audience)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(_expiryInMinutes),
                Issuer = _issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(_securityKey, SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}