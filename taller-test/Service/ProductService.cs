using taller_test.Model.Commands;
using taller_test.Model.Entities;
using taller_test.Model.Interfaces;

namespace taller_test.Service;

public class ProductService : IProductService
{
    public readonly IProductRepository _productRepository;
    
    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<List<Product>> GetAll()
    {
        var result = await _productRepository.GetAll();
        return result;        
    }

    public async Task<Product?> GetById(int id)
    {
        var result = await _productRepository.GetById(id);
        return result;
    }

    public async Task<Product> CreateProduct(CreateProductCommand command)
    {
        var rnd = new Random();
        var nextId = rnd.Next(1, 1000);
        var product = new Product(command) { Id = nextId };
        await Add(product);
        return product;
    }

    public async Task<Product?> UpdateProduct (UpdateProductCommand command)
    {
        var product = await _productRepository.GetById(command.Id);
        if (product == null)
        {
            return null;
        }
        product.Update(command);
        return product;
    }

    private async Task Add(Product product) => await _productRepository.Add(product);

    public async Task<bool> DeleteById(int id) 
    {
        var product = _productRepository.GetById(id);
        if (product == null)         
            return false;       

        return await _productRepository.DeleteById(id);        
    }
}
