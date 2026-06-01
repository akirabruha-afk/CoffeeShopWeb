using Microsoft.AspNetCore.Mvc;
using CoffeeShopWeb.Data;

namespace CoffeeShopWeb.Controllers
{
    public class MenuController : Controller
    {
        public IActionResult Index()
        {
            var menuItems = MockData.MenuItems;
            return View(menuItems);
        }
    }
}
