using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication13.Areas.Admin.ViewModels.Reviews;
using WebApplication13.DAL;
using WebApplication13.Models;

namespace WebApplication13.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ReviewController : Controller
    {
        private readonly AppDbContext _db;
        public ReviewController(AppDbContext db)
        {
            _db = db;
        }
        public async Task<IActionResult> Index()
        {
            List<Review> reviews = await _db.Reviews
                .Include(r => r.Product)
                .ToListAsync();
            return View(reviews);
        }
        public async Task<IActionResult> Add()
        {
            ViewBag.Products = await _db.Products.ToListAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(CreateReviewVM reviewVM)
        {
            Review review = new Review()
            {
                Comment = reviewVM.Comment,
                ProductId = reviewVM.ProductId
            };
            await _db.Reviews.AddAsync(review);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int id)
        {
            Review review =await _db.Reviews.FindAsync(id);
            review.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Restore(int id)
        {
            Review review = await _db.Reviews.FindAsync(id);
            review.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(int id)
        {
            ViewBag.Products = await _db.Reviews.FindAsync(id);
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Update(Review review)
        {
            Review oldreview =await _db.Reviews.FindAsync(review.Id);
            oldreview.Comment = review.Comment;
            oldreview.ProductId = review.ProductId;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
