using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Gateway.Clientes;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using JwtRegisteredClaimNames = Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames;

namespace Gateway
{
    public sealed class TokenProvider(IConfiguration configuration)
    {
        public string Create(Cliente cliente)
        {
            var secret_key = configuration["Jwt:Secret"];
            var security_key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret_key));

            var credentials = new SigningCredentials(security_key, SecurityAlgorithms.HmacSha256);

            var token_descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(
                [
                    new Claim(JwtRegisteredClaimNames.Sub, cliente.id.ToString()),
                    new Claim(JwtRegisteredClaimNames.Sub, cliente.getEmail()),
                    new Claim("email_verified", cliente.is_verified().ToString())        
                ]),
                Expires = DateTime.UtcNow.AddMinutes(configuration.GetValue<int>("Jwt:Expires")),
                SigningCredentials = credentials,
                Issuer = configuration["Jwt:Issuer"],
                Audience = configuration["Jwt:Audience"]
            };

            var handler = new JsonWebTokenHandler();
            string token = handler.CreateToken(token_descriptor);

            return "";
        }
    }
    
}