using Microsoft.AspNetCore.Mvc;
using TianJi.Application.Commands;
using MediatR;

namespace TianJi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(ILogger<ProductsController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Get all products and packaging options
    /// </summary>
    [HttpGet]
    public IActionResult GetProducts()
    {
        var products = new[]
        {
            new 
            { 
                Code = "CE", 
                Name = "Shampoo", 
                Packages = new[] 
                { 
                    new { Size = 3, Price = 15.00m },
                    new { Size = 5, Price = 20.00m },
                    new { Size = 9, Price = 30.00m }
                }
            },
            new 
            { 
                Code = "HM", 
                Name = "Conditioner", 
                Packages = new[] 
                { 
                    new { Size = 3, Price = 12.00m },
                    new { Size = 5, Price = 18.00m },
                    new { Size = 9, Price = 27.00m }
                }
            }
        };

        return Ok(products);
    }
}