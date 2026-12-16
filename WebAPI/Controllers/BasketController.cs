using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebAPI.Core.IServices;
using WebAPI.Models.Entities;

namespace WebAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class BasketController : ControllerBase
    {
        private readonly IBasketService _basketService;

        public BasketController(IBasketService basketService)
        {
            _basketService = basketService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetProducts()
        {
            string? value = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(value, out int customerId))
            {
                return Unauthorized();
            }

            return Ok(_basketService.GetProductsInBasket(customerId));
        }

        [HttpPost]
        public IActionResult AddProduct([FromBody] int productId)
        {
            string? value = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(value, out int customerId))
            {
                return Unauthorized();
            }

            _basketService.AddProductToBasket(customerId, productId);

            return Ok();
        }
    }
}