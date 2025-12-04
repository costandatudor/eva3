using DepozitApp.Models;
namespace DepozitApp.Seed
{
    public class DbSeeder
    {
        public static void Seed(DepozitContext context)
        {
            if (!context.Products.Any())
            {
                var products = new List<Product>
                {
                    new Product { Name = "Laptop", Category = "Electronics", Price = 1200, Quantity = 10, CreatedAt = DateTime.Now },
                    new Product { Name = "Smartphone", Category = "Electronics", Price = 800, Quantity = 20, CreatedAt = DateTime.Now },
                    new Product { Name = "Desk Chair", Category = "Furniture", Price = 150, Quantity = 15, CreatedAt = DateTime.Now }
                };
                context.Products.AddRange(products);
                context.SaveChanges();
            }
        }
    }
}
