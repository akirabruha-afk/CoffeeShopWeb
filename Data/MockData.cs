using CoffeeShopWeb.Models;

namespace CoffeeShopWeb.Data
{
    public static class MockData
    {
        public static List<MenuItem> MenuItems = new List<MenuItem>
        {
            new MenuItem { Id = 1, Name = "Artisan Espresso", Description = "Rich and bold single origin double shot of coffee with a thick, golden crema.", Price = 3.50m, Category = "Coffee", ImageUrl = "/images/espresso.png" },
            new MenuItem { Id = 2, Name = "Velvet Cappuccino", Description = "Perfectly balanced espresso topped with velvety steamed milk and a signature thick micro-foam layer.", Price = 4.50m, Category = "Coffee", ImageUrl = "/images/cappuccino.png" },
            new MenuItem { Id = 3, Name = "Classic Caffè Latte", Description = "Smooth, creamy espresso combined with steamed organic milk and a delicate layer of custom latte art.", Price = 4.75m, Category = "Coffee", ImageUrl = "/images/latte.png" },
            new MenuItem { Id = 4, Name = "Decadent Caffè Mocha", Description = "Rich espresso blended with dark single-origin chocolate, steamed milk, topped with freshly whipped cream.", Price = 5.25m, Category = "Coffee", ImageUrl = "/images/mocha.png" }
        };
    }
}
