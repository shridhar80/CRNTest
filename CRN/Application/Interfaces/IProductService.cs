using Application.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllProductsAsync(int pageNumber = 1, int pageSize = 10);
        Task<ProductDto?> GetProductByIdAsync(int id);

        Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto);

        Task<bool> UpdateProductAsync(int id, UpdateProductDto updateProductDto);

        Task<bool> DeleteProductAsync(int id);
        Task<ProductDto?> GetProductByNameAsync(string name);
    }
}
