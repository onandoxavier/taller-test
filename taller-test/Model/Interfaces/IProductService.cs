using taller_test.Model.Commands;
using taller_test.Model.Entities;

namespace taller_test.Model.Interfaces;

public interface IProductService
{
    Task<List<Product>> GetAll();
    Task<Product?> GetById(int id);
    Task<Product> CreateProduct(CreateProductCommand command);
    Task<Product?> UpdateProduct(UpdateProductCommand command);
    Task<bool> DeleteById(int id);
}
