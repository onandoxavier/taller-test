using System.ComponentModel.DataAnnotations;

namespace taller_test.Model.Commands;

public class UpdateProductCommand
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    public string Description { get; set; } = string.Empty;
    
    [Range(0.01, double.MaxValue, ErrorMessage = "The value must be greater than 0.")]
    public decimal Price { get; set; }
}
