using ECommerce.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Configurations
{
    public class ShippingAddressConfiguration: IEntityTypeConfiguration<ShippingAddress>
    {
        public void Configure(EntityTypeBuilder<ShippingAddress> builder)
        {

            builder.HasKey(s => s.Id);

            builder.Property(s => s.Street)
                   .IsRequired()
                   .HasMaxLength(80);

            builder.Property(s => s.City)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(s => s.Country)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(s => s.PostalCode)
                   .HasMaxLength(20);

        }
    }
}
