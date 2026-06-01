namespace CoffeeShopWeb.Models
{
    public class CartItem
    {
        public required MenuItem Product { get; set; }
        public int Quantity { get; set; }
    }
}
