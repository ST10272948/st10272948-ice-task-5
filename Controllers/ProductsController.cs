using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Contracts.Products;
using WebApplication2.Models;
using WebApplication2.Services;

namespace WebApplication2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly InMemoryStore _store;

    public ProductsController(InMemoryStore store)
    {
        _store = store;
    }

    [AllowAnonymous]
    [HttpGet]
    public ActionResult<IReadOnlyList<Product>> GetProducts()
    {
        return Ok(_store.GetProducts());
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public ActionResult<Product> CreateProduct(CreateProductRequest request)
    {
        var product = _store.AddProduct(request.Name, request.Description ?? string.Empty, request.Price);
        return CreatedAtAction(nameof(GetProducts), new { id = product.Id }, product);
    }
}
