
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Database;

namespace LibraryManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalBooks = await _context.Books.CountAsync();

            ViewBag.TotalCategories = await _context.Categories.CountAsync();

            ViewBag.BorrowedBooks = await _context.BorrowRecords
                .CountAsync(b => b.Status == "Borrowed");

            ViewBag.ReturnedBooks = await _context.BorrowRecords
                .CountAsync(b => b.Status == "Returned");

            ViewBag.OverdueBooks = await _context.BorrowRecords
    .CountAsync(b => b.Status == "Borrowed" && b.DueDate < DateTime.Today);

            ViewBag.AvailableCopies = await _context.Books
                .SumAsync(b => (int?)b.Quantity) ?? 0;

            return View();
        }
    }
}
