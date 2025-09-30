using Microsoft.AspNetCore.Mvc;
using Shop.Models;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

public class CartController : Controller
{
    private readonly ShopDbContext _context;
    public CartController(ShopDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var cartItems = _context.Carts.Include(c => c.Product).ToList();
        //ViewBag.CartItemCount = cartItems.Sum(c => c.ProductQuantity);

        return View(cartItems);
    }

    public IActionResult IncreaseQuantity(int cartItemId)
    {
        // Logic to increase the quantity of the item in the cart
        var cartItem = _context.Carts.Include(c => c.Product).FirstOrDefault(c => c.Id == cartItemId);

        if (cartItem != null && cartItem.Product != null && cartItem.Product.Quantity > 0)
        {
            cartItem.ProductQuantity++;
            cartItem.Product.Quantity--;
            _context.SaveChanges();
        }
        return RedirectToAction(nameof(Index));
    }

    public IActionResult DecreaseQuantity(int cartItemId)
    {
        // Logic to decrease the quantity of the item in the cart
        var cartItem = _context.Carts.Include(c => c.Product).FirstOrDefault(c => c.Id == cartItemId);

        if (cartItem != null && cartItem.Product != null)
        {
            if (cartItem.ProductQuantity > 1)
            {
                cartItem.ProductQuantity--;
                cartItem.Product.Quantity++;
            }
            else
            {
                _context.Carts.Remove(cartItem);
                cartItem.Product.Quantity++;
            }
            _context.SaveChanges();
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult RemoveFromCart(int cartItemId)
    {
        var cartItem = _context.Carts.Include(c => c.Product).FirstOrDefault(c => c.Id == cartItemId);
        if (cartItem != null)
        {
            if (cartItem.Product != null)
            {
                cartItem.Product.Quantity += cartItem.ProductQuantity; // Restock the product
            }
            _context.Carts.Remove(cartItem);
            _context.SaveChanges();
        }
        return RedirectToAction(nameof(Index));
    }


}