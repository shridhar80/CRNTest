using Domain.Entities;
using Infrastructure.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Tests.Jwt
{
    public class JwtServiceTests
    {
        [Fact]
        public void Generate_Token()
        {
            // Arrange
            var jwtSettings = Options.Create(new JwtSettings
            {
                Key = "ThisIsMyVeryStrongSecretKeyForJwtAuthentication12345",
                Issuer = "CRNTech",
                Audience = "CRNTechUsers"
            });

            var service = new JwtService(jwtSettings);

            // Act
            var token = service.GenerateAccessToken(new User
            {
                Id = 1,
                UserName = "Admin",
                Email = "admin@test.com",
                Role = "Admin"
            });

            // Assert
            Assert.NotNull(token);
            Assert.False(string.IsNullOrWhiteSpace(token));
        }
    }
}
