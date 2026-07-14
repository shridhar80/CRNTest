using Application.DTOs;
using Application.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Tests.Validaters
{
    public class RegisterValidatorTests
    {
        private readonly RegisterValidator _validator =
            new RegisterValidator();

        [Fact]
        public void Password_Should_Fail()
        {
            var dto = new RegisterDto
            {
                UserName = "Ashok",
                Email = "ashok@test.com",
                Password = "Ashok123"
            };

            var result =
                _validator.Validate(dto);

            Assert.False(result.IsValid);
        }

        [Fact]
        public void Password_Should_Pass()
        {
            var dto = new RegisterDto
            {
                UserName = "Ashok",
                Email = "ashok@test.com",
                Password = "Ashok@123"
            };

            var result =
                _validator.Validate(dto);

            Assert.True(result.IsValid);
        }
    }
}
