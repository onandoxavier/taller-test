using taller_test.Model.Entities;

namespace taller_test.Model.Interfaces;

public interface IProductRepository
{
    Task<List<Product>> GetAll();
    Task<Product?> GetById(int id);
    Task Add(Product product);
    Task<bool> DeleteById(int id);
}
