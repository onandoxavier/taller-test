using taller_test.Model.Entities;
using taller_test.Model.Interfaces;

namespace taller_test.Data;

public class ProductRepository : IProductRepository
{
    public readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Laptop", Description = "A high-performance laptop", Price = 999.99M, CreatedDate = DateTime.Now },
        new Product { Id = 2, Name = "Smartphone", Description = "A latest model smartphone", Price = 699.99M, CreatedDate = DateTime.Now },
        new Product { Id = 3, Name = "Headphones", Description = "Noise-cancelling headphones", Price = 199.99M, CreatedDate = DateTime.Now }
    };

    public async Task<List<Product>> GetAll()
    {
        return _products;
    }

    public async Task<Product?> GetById(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null)
        {
            return null;
        }

        return product;
    }

    public async Task Add(Product product) => _products.Add(product);

    public async Task<bool> DeleteById(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        
        if (product == null)        
            return false;
        
        _products.Remove(product);
        return true;
    }
}
