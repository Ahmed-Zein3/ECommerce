using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ECommerce.Entities
{
    public class OrderItem
    {
        [Key]
        public int Id { get; set; }

        [Range(1, int.MaxValue,
                  ErrorMessage = "Quantity must be greater than zero")]
        public int Quantity { get; set; }

        [Range(typeof(decimal),
               "0.01",
               "999999999",
               ErrorMessage = "Unit Price must be greater than zero")]
        public decimal UnitPrice { get; set; }

        public int ProductId { get; set; }
        //Navigation Property
        public Product Product { get; set; } = null!;
     
        public int OrderId { get; set; }
        
        //Navigation Property
        public Order Order { get; set; } = null!;

    }
}
