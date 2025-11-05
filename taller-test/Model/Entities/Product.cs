using System.ComponentModel.DataAnnotations;
using taller_test.Model.Commands;

namespace taller_test.Model.Entities;

public class Product : EntityBase
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    
    [Range(0.01, double.MaxValue, ErrorMessage = "The value must be greater than 0.")]
    public decimal Price { get; set; }

    public Product() { }
    public Product(CreateProductCommand command)
    {
        Name = command.Name;
        Description = command.Description;
        Price = command.Price;
    }

    public void Update(UpdateProductCommand command)
    {
        Name = command.Name;
        Description = command.Description;
        Price = command.Price;
    }
}
