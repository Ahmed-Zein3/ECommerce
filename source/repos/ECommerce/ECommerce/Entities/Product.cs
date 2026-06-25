using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ECommerce.Entities
{
    public class Product
    {

        [Key]
      public int Id { get; set; }

        [Required(ErrorMessage = "Product Name is required")]
        [MaxLength(100, ErrorMessage = "Product Name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "999999999"
            ,ErrorMessage = "Price must be greater than zero")]
        public decimal Price { get; set; }

        public string Description { get; set; } = string.Empty;

        public int CategoryId{ get; set; }
        public Category Category { get; set; } = null!;

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }

}
