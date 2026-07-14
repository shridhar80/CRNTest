using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Tests.Repositories
{
    public class ProductRepositoryTests
    {
        [Fact]
        public async Task Add_Product()
        {
            var options =
                new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase("CRNTech")
                .Options;

            using var context =
                new ApplicationDbContext(options);

            var repo =
                new ProductRepository(context);

            await repo.AddAsync(new Product
            {
                ProductName = "Laptop"
            });

            await context.SaveChangesAsync();

            Assert.Equal(1, context.Products.Count());
        }
    }
}
