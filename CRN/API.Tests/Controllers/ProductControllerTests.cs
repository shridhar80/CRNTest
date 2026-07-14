using API.Controllers;
using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API.Tests.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Testing;
    using Microsoft.Extensions.Logging;
    using Moq;
    using System.Net;
    using Xunit;

    public class ProductControllerTests
    {
        private readonly Mock<IProductService> _service;
        private readonly Mock<ILogger<ProductsController>> _logger;

        public ProductControllerTests()
        {
            _service = new Mock<IProductService>();
            _logger = new Mock<ILogger<ProductsController>>();
        }

        [Fact]
        public async Task GetAll_ReturnsOkResult()
        {
            _service.Setup(x => x.GetAllProductsAsync(1, 10))
                    .ReturnsAsync(new List<ProductDto>
                    {
                    new ProductDto
                    {
                        Id = 1,
                        ProductName = "Laptop"
                    }
                    });

            var controller = new ProductsController(
                _service.Object,
                _logger.Object);

            var result = await controller.GetAll(1, 10);

            var okResult = Assert.IsType<OkObjectResult>(result);

            var products =
                Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value);

            Assert.Single(products);
        }
    }
}
