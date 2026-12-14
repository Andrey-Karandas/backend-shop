using Microsoft.AspNetCore.Mvc;
using WebAPI.Core.IServices;
using WebAPI.Models.DTOs.Products;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public ActionResult<IEnumerable<ProductResponse>> GetAll()
    {
        var products = _productService.GetAllProduct().ToList();

        foreach (var product in products)
        {
            product.ImageUrl = $"{Request.Scheme}://{Request.Host}{Request.PathBase}{product.ImageUrl}";
        }

        return Ok(products);
    }
}

