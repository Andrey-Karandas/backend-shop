using Microsoft.AspNetCore.Mvc;
using WebAPI.Core.IServices;
using WebAPI.DataAccess;
using WebAPI.Models;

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
    public ActionResult<IEnumerable<Product>> GetAll()
    {
        return _productService.GetAllProduct().ToList();
    }

}

