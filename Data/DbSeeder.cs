using Smartproject.Models;

namespace Smartproject.Data
{
    public static class DbSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            if (!context.Products.Any())
            {
                context.Products.AddRange(
                    new Product
                    {
                        Name = "HP Laptop",
                        Description = "Business Laptop",
                        Price = 55000,
                        Stock = 10
                    },
                    new Product
                    {
                        Name = "Dell Laptop",
                        Description = "Professional Laptop",
                        Price = 60000,
                        Stock = 8
                    },
                    new Product
                    {
                        Name = "Wireless Mouse",
                        Description = "Bluetooth Mouse",
                        Price = 1200,
                        Stock = 20
                    },
                    new Product
                    {
                        Name = "Keyboard",
                        Description = "Wireless Keyboard",
                        Price = 2000,
                        Stock = 15
                    }
                );

                context.SaveChanges();
            }
        }
    }
}