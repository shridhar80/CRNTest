using Application.DTOs;
using Application.Interfaces;
using Application.Services;
using AutoMapper;
using Domain.Entities;
using Moq;

namespace Application.Tests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWork;
        private readonly Mock<IMapper> _mapper;

        public ProductServiceTests()
        {
            _unitOfWork = new Mock<IUnitOfWork>();
            _mapper = new Mock<IMapper>();
        }

        [Fact]
        public async Task GetProductById_Returns_Product()
        {
            var product = new Product
            {
                Id = 1,
                ProductName = "Laptop"
            };

            _unitOfWork.Setup(x => x.Products.GetByIdAsync(1))
                .ReturnsAsync(product);

            _mapper.Setup(x => x.Map<ProductDto>(product))
                .Returns(new ProductDto
                {
                    Id = 1,
                    ProductName = "Laptop"
                });

            var service = new ProductService(
                _unitOfWork.Object,
                _mapper.Object);

            var result = await service.GetProductByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
        }
    }
}
