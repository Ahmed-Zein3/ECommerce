using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ECommerce.Data
{
     public class ECommerceDbContextFactory : IDesignTimeDbContextFactory<ECommerceDbContext>
    {
        public ECommerceDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder =
                new DbContextOptionsBuilder<ECommerceDbContext>();

            optionsBuilder.UseSqlServer(
                "Server=.;Database=ECommerceDb;Trusted_Connection=True;TrustServerCertificate=True")
                .LogTo(Console.WriteLine)
                .EnableSensitiveDataLogging();
            

            return new ECommerceDbContext(optionsBuilder.Options);
        }
    }


}
