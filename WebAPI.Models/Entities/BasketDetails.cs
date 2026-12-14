using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Entities
{
    [PrimaryKey(nameof(BasketId), nameof(ProductId))]
    [Table("basket_details")]
    public class BasketDetails
    {
        [Column("basket_id")]
        public int BasketId { get; set; }
        [Column("product_id")]
        public int ProductId { get; set; }
        [Column("quantity")]
        public int Quantity { get; set; }
    }
}