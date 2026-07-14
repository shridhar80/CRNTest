using Application.DTOs;
using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Tests.Services
{
    public class AuthServiceTests
    {
        [Fact]
        public async Task Register_User()
        {
            var repo = new Mock<IUserRepository>();

            var jwt = new Mock<IJwtService>();

            repo.Setup(x => x.GetByEmailAsync(It.IsAny<string>()))
                .ReturnsAsync((User)null);

            var service =
                new AuthService(repo.Object, jwt.Object);

            var dto = new RegisterDto
            {
                UserName = "Admin",
                Email = "admin@test.com",
                Password = "Admin@123"
            };

            var result =
                await service.RegisterAsync(dto);

            Assert.Equal(
                "User registered successfully.",
                result);
        }
    }
}
