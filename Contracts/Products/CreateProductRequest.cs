using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Contracts.Products;

public class CreateProductRequest
{
    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(400)]
    public string? Description { get; set; }

    [Range(0.01, 999999)]
    public decimal Price { get; set; }
}
