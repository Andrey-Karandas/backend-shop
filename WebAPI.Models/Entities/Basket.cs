using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Entities
{
    [Table("basket")]
    public class Basket
    {
        [Column("basket_id")]
        public int BasketId { get; set; }
        [Column("customer_id")]
        public int CustomerId { get; set; }
    }
}