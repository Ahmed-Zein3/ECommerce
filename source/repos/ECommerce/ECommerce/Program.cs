using ECommerce.Data;
using ECommerce.Services;

namespace ECommerce
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context =
                new ECommerceDbContextFactory()
                .CreateDbContext(args);

            var seeder = new ECommerceSeeder(context);
            seeder.Seed();

            var queryService = new QueryService(context);

            queryService.DisplayCategoriesAndProducts();
            queryService.DisplayCustomersAndAddresses();
            queryService.DisplayOrders();
            queryService.DisplayOrderTotals();
        }
    }
}