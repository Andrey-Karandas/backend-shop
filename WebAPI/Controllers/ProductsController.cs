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
    public ActionResult<IEnumerable<ProductResponse>> GetAll()
    {
        return _productService.GetAllProduct().ToList();
    }
            ImageUrl = $"{Request.Scheme}://{Request.Host}{Request.PathBase}{p.ImageUrl}",
            Discount = p.Discount
        }).ToList();
    }
            ImageUrl = $"{Request.Scheme}://{Request.Host}{Request.PathBase}{p.ImageUrl}",
            Discount = p.Discount
        }).ToList();
    }

        return Ok(products);
    }
}

