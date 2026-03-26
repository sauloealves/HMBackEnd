using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HMAcademia.Application.Services;
using HMAcademia.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace HMAcademia.Infrastructure.Auth;

public class TokenService : ITokenService
{
    private readonly IConfiguration _configuration;

    public TokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(Aluno aluno)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        
        // This key should be in appsettings.json, defaulting to a hardcoded one for boilerplate
        var keyString = _configuration["Jwt:Key"] ?? "8B2Y7A3C4D5F6G7H8J9K0L1M2N3P4Q5R6S7T8V9W0X1Y2Z";
        var key = Encoding.ASCII.GetBytes(keyString);
        
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, aluno.Id.ToString()),
            new Claim(ClaimTypes.Email, aluno.Email),
            new Claim(ClaimTypes.Name, aluno.Nome),
            new Claim(ClaimTypes.Role, aluno.Perfil.ToString())
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddHours(8),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
            Issuer = _configuration["Jwt:Issuer"] ?? "HMAcademia",
            Audience = _configuration["Jwt:Audience"] ?? "HMAcademia"
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
