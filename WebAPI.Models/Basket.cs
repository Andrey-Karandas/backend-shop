using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.Models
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
