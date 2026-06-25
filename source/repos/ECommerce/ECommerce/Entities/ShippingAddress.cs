using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ECommerce.Entities
{
    public class ShippingAddress
    {
        [Key]

        public int Id { get; set; }

        [Required(ErrorMessage = "Street is required")]
        [MaxLength(80, ErrorMessage = "Street cannot exceed 80 characters")]
        public string Street { get; set; } = string.Empty;

        [Required (ErrorMessage = "City is required")]
        [MaxLength(50, ErrorMessage = "City cannot exceed 50 characters")]
        public string City { get; set; } = string.Empty;
        
        [Required (ErrorMessage = "Country is required")]
        [MaxLength(50, ErrorMessage = "Country cannot exceed 50 characters")]
        public string Country  { get; set; } = string.Empty;
        public string PostalCode { get; set;} = string.Empty;

        public int CustomerId { get; set; }
        //navigation property
        public Customer Customer { get; set; } = null!;
    }
}


