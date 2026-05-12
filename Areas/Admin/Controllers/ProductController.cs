using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using WebApplication13.Areas.Admin.ViewModels.Products;
using WebApplication13.DAL;
using WebApplication13.Migrations;
using WebApplication13.Models;

namespace WebApplication13.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _db;
        public ProductController(AppDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            List<Product> products = _db.Products
                .Include(p => p.Categories)
                .Include(p => p.Tags)
                .ToList();
            return View(products);
        }
        public async Task<IActionResult> Add()
        {
            ViewBag.Categories = await _db.Categories.ToListAsync();
            ViewBag.Tags = await _db.Tags.ToListAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(CreateProductVM productVM)
        {
            Product product = new Product();
            {
                product.Name = productVM.Name;
                product.Price = productVM.Price;
                product.Description = productVM.Description;
                product.SKU = productVM.SKU;
            };
            if (product.Categories is not null)
            {
                product.Categories = await _db.Categories
                    .Where(c => productVM.CategorIds
                    .Contains(c.Id))
                    .ToListAsync();
            }
            if (product.Tags is not null)
            {
                product.Tags = await _db.Tags
                    .Where(c => productVM.TagIds
                    .Contains(c.Id))
                    .ToListAsync();
            }
            _db.Products.AddAsync(product);
            _db.SaveChangesAsync();
            
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            Product product = await _db.Products.FindAsync(id);
            product.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Restore(int id)
        {
            Product product = await _db.Products.FindAsync(id);
            product.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
       
        public async Task<IActionResult> Update(int id)
        {
            ViewBag.Categories = await _db.Categories.ToListAsync();
            ViewBag.Tags = await _db.Tags.ToListAsync();
            Product product = await _db.Products
                .Include(p => p.Categories)
                .Include(p => p.Tags)
                .FirstOrDefaultAsync(p => p.Id == id);
            UpdateProductVM productVM = new UpdateProductVM()
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Description = product.Description,
                CategorIds = product.Categories.Select(c => c.Id).ToList(),
                TagIds = product.Tags.Select(t => t.Id).ToList(),
            };
            return View(productVM);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateProductVM productVM)
        {
            ViewBag.Categories = await _db.Categories.ToListAsync();
            ViewBag.Tags = await _db.Tags.ToListAsync();

            Product oldproduct = await _db.Products
                .Include(p => p.Categories)
                .Include(p => p.Tags)
                .FirstOrDefaultAsync(p => p.Id == productVM.Id);
            oldproduct.Id = productVM.Id;
            oldproduct.Name = productVM.Name;
            oldproduct.Price = productVM.Price;
            oldproduct.Description = productVM.Description;
            oldproduct.Categories.Clear();
            if (productVM.CategorIds is not null)
            {
                oldproduct.Categories = await _db.Categories
                     .Where(c => productVM.CategorIds
                     .Contains(c.Id))
                     .ToListAsync();
            }
            oldproduct.Tags.Clear();
            if (productVM.TagIds is not null)
            {
                oldproduct.Tags = await _db.Tags
                     .Where(t => productVM.TagIds
                     .Contains(t.Id))
                     .ToListAsync();
            }
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
