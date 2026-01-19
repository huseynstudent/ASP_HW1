using ASP_HW1.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace ASP_HW1.Controllers;

public class ProductController : Controller
{
    public static int Id = 1;
    public static List<Product> products = new()
    {
        new Product { Id = 1, Name = "Laptop", Price = 999.99M },
    };
    [HttpGet]
    public IActionResult AddProduct()
    {
        return View();
    }
    [HttpPost]
    public IActionResult AddProduct(Product product)
    {
        Id++;
        product.Id = Id;
        products.Add(product);
        return View(product);
    }
    [HttpGet]
    public IActionResult GetAllProducts()
    {
        return View(products);
    }
    [HttpGet]
    public IActionResult DeleteProduct()
    {
        return View();
    }
    [HttpPost]
    public IActionResult DeleteProduct(int id)
    {
        var product = products.FirstOrDefault(p => p.Id == id);
        if (product != null)
        {
            products.Remove(product);
        }
        return View("GetAllProducts", products);
    }
    [HttpGet]
    public IActionResult EditProduct()
    {
        return View();
    }
    [HttpPost]
    public IActionResult EditProduct(int id, string name, decimal price)
    {
        var product = products.FirstOrDefault(p => p.Id == id);
        if (product != null)
        {
            product.Name = name;
            product.Price = price;
        }
        return View("GetAllProducts", products);
    }
}
