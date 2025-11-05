using TesteApp.Data;
using TesteApp.Entities;
using Microsoft.EntityFrameworkCore;

namespace TesteApp.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _db;
        public ProductRepository(AppDbContext db) => _db = db;

        public async Task<List<Product>> GetAllAsync() =>
            await _db.Products.AsNoTracking().OrderBy(p => p.Name).ToListAsync();

        public async Task<Product?> GetByIdAsync(int id) =>
            await _db.Products.FindAsync(id);

        public async Task<Product> CreateAsync(Product p)
        {
            await _db.Products.AddAsync(p);
            await _db.SaveChangesAsync();
            return p;
        }

        public async Task UpdateAsync(Product p)
        {
            _db.Products.Update(p);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var p = await _db.Products.FindAsync(id);
            if (p is null) return;
            _db.Products.Remove(p);
            await _db.SaveChangesAsync();
        }
    }
}
