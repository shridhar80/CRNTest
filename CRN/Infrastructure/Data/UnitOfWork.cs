using Application.Interfaces;
using Infrastructure.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public IProductRepository Products { get; }
        public IItemRepository Items { get; }
        public IUserRepository Users { get; }

        public UnitOfWork(
        ApplicationDbContext context,
        IProductRepository productRepository,
        IItemRepository itemRepository,
        IUserRepository users)
        {
            _context = context;
            Products = productRepository;
            Items = itemRepository;
            Users = users;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
