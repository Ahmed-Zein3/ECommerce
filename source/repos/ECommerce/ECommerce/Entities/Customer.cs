using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ECommerce.Entities
{
  public class Customer
    {
        [Key]
        public int Id { get; set; }

        [Required 
            (ErrorMessage = "First Name is required")]
        [MaxLength
            (30, ErrorMessage = "First Name cannot exceed 30 characters")]
        public string FirstName { get; set; }= string.Empty;

        [Required 
            (ErrorMessage ="Last Name is required")]
        [MaxLength
            (30, ErrorMessage = "Last Name cannot exceed 30 characters")]
        public string LastName { get; set; } = string.Empty;

        [Required 
            (ErrorMessage = "Email is required")]
        [EmailAddress 
            (ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; } = string.Empty;

        // 1 - 1 relationship
        public ShippingAddress ShippingAddress { get; set; } = null!;

        // 1 - Many relationship
        public ICollection<Order> Orders { get; set; } = new List<Order>();

    }
}
