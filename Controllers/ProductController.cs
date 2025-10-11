using Microsoft.AspNetCore.Mvc;
using Shop.Models;
using System.Threading.Tasks;
using System.IO;
using System;

public class ProductController : Controller
{
    private readonly ShopDbContext _context;
    public ProductController(ShopDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var products = _context.Products.ToList();
        return View(products);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Product product, IFormFile imageFile)
    {
        if (ModelState.IsValid)
        {
            if (imageFile != null && imageFile.Length > 0)
            {
                var fileName = Path.GetFileNameWithoutExtension(imageFile.FileName);
                var extension = Path.GetExtension(imageFile.FileName);
                var uniqueFileName = $"{fileName}_{Guid.NewGuid()}{extension}";

                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }
                product.Image = "/images/" + uniqueFileName;
            }
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(product);
    }

    public IActionResult Delete()
    {
        var products = _context.Products.ToList();
        return View(products);
    }

    [HttpPost]
    public IActionResult DeleteSelected(List<int> selectedIds)
    {
        if (selectedIds != null && selectedIds.Count > 0)
        {
            var productsToDelete = _context.Products
                                            .Where(p => selectedIds.Contains(p.Id))
                                            .ToList();
            _context.Products.RemoveRange(productsToDelete);
            _context.SaveChanges();
        }
        return RedirectToAction(nameof(Index));
    }
    public IActionResult AddCart(int id, int quantity = 1)
    {
        var product = _context.Products.Find(id);
        if (product == null)
            return NotFound();

        if (product.Quantity < quantity)
        {
            TempData["Error"] = $"Oops!!! Only {product.Quantity} items available currently.";
            return RedirectToAction("Index");
        }

        // Add to cart logic here
        var cartItem = _context.Carts.FirstOrDefault(c => c.ProductId == id);
        if (cartItem != null)
        {
            cartItem.ProductQuantity += quantity;
        }
        else
        {
            _context.Carts.Add(new Cart
            {
                ProductId = id,
                ProductQuantity = quantity,
                ProductPrice = product.Price,
                ProductName = product.Name,
                ProductImage = product.Image
            });
        }

        // Decrease available stock
        product.Quantity -= quantity;

        _context.SaveChanges();
        TempData["Success"] = "Product added to cart successfully!";
        return RedirectToAction("Index");

        /*    
        // 1. Find product by Id
        var product = _context.Products.FirstOrDefault(p => p.Id == id);

        if (product == null)
            return NotFound();

        if (product.Quantity <= 0)
        {
            TempData["Message"] = "Sorry, this product is out of stock!";
            return RedirectToAction("Index");
        }

        // 2. Check if product already in cart
        var cartItem = _context.Carts.FirstOrDefault(c => c.ProductId == id);

        if (cartItem != null)
        {
            // Already in cart → increase quantity
            cartItem.ProductQuantity += 1;
        }
        else
        {
            // New cart item → copy snapshot fields
            cartItem = new Cart
            {
                ProductId = product.Id,
                ProductQuantity = 1,
                ProductName = product.Name,
                ProductImage = product.Image,
                ProductPrice = product.Price
            };
            _context.Carts.Add(cartItem);
        }

        // 3. Decrease stock from Products table
        product.Quantity -= 1;

        // 4. Save changes
        _context.SaveChanges();

        return RedirectToAction("Index");

        */
    }
}