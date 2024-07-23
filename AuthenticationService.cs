// AuthenticationService.cs
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace AuthenticationLibrary
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly string _jwtKey;

        public AuthenticationService(string jwtKey)
        {
            _jwtKey = jwtKey;
        }

        public string GenerateJwtToken(string userId, string userName)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtKey);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, userId),
                    new Claim(ClaimTypes.Name, userName)
                }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public bool ValidateCredentials(string username, string password)
        {
            
            return password == "password" && username == "Ana Rodríguez";
        }
    }
}

// IAuthenticationService.cs
namespace AuthenticationLibrary
{
    public interface IAuthenticationService
    {
        string GenerateJwtToken(string userId, string userName);
        bool ValidateCredentials(string username, string password);
    }
}