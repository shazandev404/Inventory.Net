using System;
using Microsoft.EntityFrameworkCore;
using InventoryApp.Data;
using Microsoft.AspNetCore.Mvc;
using InventoryApp.Models;


namespace InventoryApp.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }


       public async Task<IActionResult> Index()
        {
            var products = await _context.Products.ToListAsync();
            return View(products);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }

            bool skuExists = await _context.Products
                .AnyAsync(p => p.SKU == product.SKU);

            if (skuExists)
            {
                ModelState.AddModelError(
                    "SKU",
                    "A product with this SKU already exists."
                );

                return View(product);
            }

            _context.Products.Add(product);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

    }
}