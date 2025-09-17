using Microsoft.IdentityModel.Tokens;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SpreeXp.API.Utiliy
{
    using System;
    using System.Data;
    using System.IdentityModel.Tokens.Jwt;
    using System.Security.Claims;
    using System.Security.Cryptography;
    using System.Text;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.Extensions.Configuration;
    using Microsoft.IdentityModel.Tokens;
    using SpreeXp.API.Models.Domain;
    using StackExchange.Redis;

    public class TokenService
    {
        private readonly IConfiguration _configuration;

        private readonly string _issuer;
        private readonly string _audience;
        private readonly string _key;
        private readonly ECDsa _privateKey;
        private readonly ECDsa _publicKey;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
            _issuer = _configuration["Jwt:Issuer"];
            _audience = _configuration["Jwt:Audience"];
            _key = _configuration["Jwt:Key"];
            // Load private and public keys from configuration or secure storage
            _privateKey = ECDsa.Create(ECCurve.NamedCurves.nistP256); 
            _publicKey = ECDsa.Create(ECCurve.NamedCurves.nistP256);  
        }

        public string GenToken(string username, List<string>? roles)
        {
            var issuer = _issuer;
            var audience = _audience;
            var key = Encoding.UTF8.GetBytes(_key);
            /*
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                        new Claim("Id", Guid.NewGuid().ToString()),
                        new Claim(JwtRegisteredClaimNames.Sub, username),
                        new Claim(JwtRegisteredClaimNames.Email, username),
                        new Claim(JwtRegisteredClaimNames.Jti,
                        Guid.NewGuid().ToString())
                    }),
                Expires = DateTime.UtcNow.AddMinutes(10),
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials
                (new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha512Signature)
            };

          
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            var jwtToken = tokenHandler.WriteToken(token);
            var stringToken = tokenHandler.WriteToken(token);
            return (stringToken);
            */

            // Create claims
            /*
            IdentityUser user = new IdentityUser();
            var claims = new List<Claim>();
            List<string> roles = new List<string>();    

            claims.Add(new Claim(ClaimTypes.Email, user.Email));

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }*/

            var claims = new List<Claim>();
            if (roles != null)
            {
                claims.Add(new Claim(ClaimTypes.Email, username));

                foreach (var role in roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }
            }

            var symetricSecurityKey = new SymmetricSecurityKey(key);
            var credentials = new SigningCredentials(symetricSecurityKey, SecurityAlgorithms.HmacSha512Signature);

            var token = new JwtSecurityToken(
                issuer,
                audience,
                //claims,
                expires: DateTime.Now.AddMinutes(15),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);

        }

        public string GenerateJwtToken(string username, List<string>? roles)
        {
            // Define the key
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));

            // Create signing credentials
            var signingCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature);

            // Define claims
            /*var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, "user_id"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };*/

            // Define claims
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, "username"), // Subject (e.g., user ID or username)
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), // JWT ID, unique identifier for the token
                new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64), // Issued At
                new Claim(JwtRegisteredClaimNames.Exp, DateTimeOffset.UtcNow.AddMinutes(30).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64), // Expiration Time
                new Claim(JwtRegisteredClaimNames.Iss, _issuer), // Issuer
                new Claim(JwtRegisteredClaimNames.Aud, _audience) // Audience
            };



            // Add custom roles as claims
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role)); // Use ClaimTypes.Role to add roles
            }


            // Add custom claims (if needed)
            claims.Add(new Claim("custom-claim-type", "custom-claim-value"));

            // Create token descriptor
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(30),
                SigningCredentials = signingCredentials,
                Issuer = _issuer,
                Audience = _audience,
            };

            // Create token handler
            var tokenHandler = new JwtSecurityTokenHandler();

            // Create token
            var token = tokenHandler.CreateToken(tokenDescriptor);

            // Write token to string
            return tokenHandler.WriteToken(token);
        }

        public string GenTokenSpecial (string username)
        {
            var issuer = _issuer;
            var audience = _audience;
            var key = Encoding.UTF8.GetBytes(_key);
          
         
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                new Claim("Id", Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Sub, username),
                new Claim(JwtRegisteredClaimNames.Email, username),
                new Claim(JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString())
            }),
                Expires = DateTime.UtcNow.AddMinutes(15),
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials
                (new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha512Signature)
            };
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var jwtToken = tokenHandler.WriteToken(token);
            var stringToken = tokenHandler.WriteToken(token);
            return stringToken;
 
        }

        public string GetUsernameFromToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_key);

            // Validate and parse the token
            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _issuer,
                ValidAudience = _audience,
                IssuerSigningKey = new SymmetricSecurityKey(key)
            };

            /*  SecurityToken validatedToken;
              var principal = tokenHandler.ValidateToken(token, validationParameters, out validatedToken);

              // Extract the username claim
              var usernameClaim = principal.FindFirst(JwtRegisteredClaimNames.Sub);
              return usernameClaim?.Value;*/

            var handler = new JwtSecurityTokenHandler();

            //validating
            try
            {
                var principal = handler.ValidateToken(token, validationParameters, out var validatedToken);
                //return principal;
            }
            catch (Exception)
            {
                // Handle validation failure
                //return null;
            }

            // Parse the JWT token without validation
            var jsonToken = handler.ReadJwtToken(token);

            // Extract claims
            var claims = jsonToken.Claims;

            // Get the email claim
            var emailClaim = claims.FirstOrDefault(c => c.Type == "email")?.Value;

            return emailClaim;
            /*try
            {
                SecurityToken validatedToken;
                var principal = tokenHandler.ValidateToken(token, validationParameters, out validatedToken);

                // Extract the username claim
                var usernameClaim = principal.FindFirst(JwtRegisteredClaimNames.Sub);
                return usernameClaim?.Value;
            }
            catch (Exception ex)
            {
                // Log the exception or handle errors
                Console.WriteLine($"Token validation failed: {ex.Message}");
                return null;
            }*/
        }




        public class User
        {
            public int Id { get; set; }
            public string Username { get; set; }
        }
    }

}
