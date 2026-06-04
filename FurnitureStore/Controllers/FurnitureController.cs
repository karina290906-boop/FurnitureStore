using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FurnitureStore.Models;
using FurnitureStore.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;

namespace FurnitureStore.Controllers
{
    public class FurnitureController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public FurnitureController(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        [HttpGet]
        public JsonResult Search(string term)
        {
            var items = _context.Furnitures
                .Where(x => x.Name.Contains(term))
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Name
                })
                .Take(5)
                .ToList();

            return Json(items);
        }
        public IActionResult Index(string? category, string? search)
        {
            var products = _context.Furnitures.AsQueryable();

            if (!string.IsNullOrEmpty(category))
            {
                products = products.Where(x => x.Category == category);
            }

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();

                products = products.Where(x =>
                    x.Name.ToLower().Contains(search) ||
                    x.Category.ToLower().Contains(search) ||
                    x.Description.ToLower().Contains(search)
                );
            }

            return View(products.ToList());
        }

        [HttpGet]
        public JsonResult SearchProducts(string term)
        {
            var products = _context.Furnitures
                .Where(x => x.Name.StartsWith(term))
                .Select(x => new
                {
                    x.Id,
                    x.Name
                })
                .Take(5)
                .ToList();

            return Json(products);
        }


        // GET: Furniture/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var furniture = await _context.Furnitures
     .AsNoTracking()
     .FirstOrDefaultAsync(m => m.Id == id);

            if (furniture == null)
            {
                return NotFound();
            }

            System.Diagnostics.Debug.WriteLine("ImageUrl = " + furniture.ImageUrl);
            System.Diagnostics.Debug.WriteLine("Характеристики = " + furniture.Характеристики);
            System.Diagnostics.Debug.WriteLine("ДетальнийОпис = " + furniture.ДетальнийОпис);

            return View(furniture);
        }

        public IActionResult Category(string category)
        {
            var items = _context.Furnitures
                .Where(x => x.Category == category)
                .ToList();

            return View("Index", items);
        }

        // GET: Furniture/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Furniture/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
    [Bind("Id,Name,Category,Description,Price,QuantityInStock,Характеристики,ДетальнийОпис")]
    Furniture furniture,
    IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null)
                {
                    string fileName =
                        Guid.NewGuid() +
                        Path.GetExtension(imageFile.FileName);

                    string folder =
                        Path.Combine(_environment.WebRootPath, "images");

                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }

                    string filePath =
                        Path.Combine(folder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    furniture.ImageUrl = "/images/" + fileName;
                }

                _context.Add(furniture);

                await _context.SaveChangesAsync();

                return RedirectToAction(
                    "Products",
                    "Admin");
            }

            return View(furniture);
        }

        // GET: Furniture/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var furniture = await _context.Furnitures.FindAsync(id);
            if (furniture == null)
            {
                return NotFound();
            }
            return View(furniture);
        }

        // POST: Furniture/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
   [Bind("Id,Name,Category,Description,Price,QuantityInStock,Характеристики,ДетальнийОпис")]
    Furniture furniture)
        {
            if (id != furniture.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingFurniture = await _context.Furnitures.FindAsync(id);

                if (existingFurniture == null)
                {
                    return NotFound();
                }

                existingFurniture.Name = furniture.Name;
                existingFurniture.Category = furniture.Category;
                existingFurniture.Description = furniture.Description;
                existingFurniture.Price = furniture.Price;
                existingFurniture.QuantityInStock = furniture.QuantityInStock;
                existingFurniture.Характеристики =
    furniture.Характеристики;

                existingFurniture.ДетальнийОпис =
                    furniture.ДетальнийОпис;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(furniture);
        }

        // GET: Furniture/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var furniture = await _context.Furnitures
                .FirstOrDefaultAsync(m => m.Id == id);
            if (furniture == null)
            {
                return NotFound();
            }

            System.Diagnostics.Debug.WriteLine("ImageUrl = " + furniture.ImageUrl);
            System.Diagnostics.Debug.WriteLine("Характеристики = " + furniture.Характеристики);
            System.Diagnostics.Debug.WriteLine("ДетальнийОпис = " + furniture.ДетальнийОпис);

            return View(furniture);
        }

        // POST: Furniture/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var furniture = await _context.Furnitures.FindAsync(id);
            if (furniture != null)
            {
                _context.Furnitures.Remove(furniture);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FurnitureExists(int id)
        {
            return _context.Furnitures.Any(e => e.Id == id);
        }
    }
}
