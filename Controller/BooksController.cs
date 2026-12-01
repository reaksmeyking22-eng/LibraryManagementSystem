
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Database;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers
{
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BooksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display books, search, filter and pagination
        public async Task<IActionResult> Index(
            string? searchString,
            int? categoryId,
            int pageNumber = 1)
        {
            int pageSize = 5;

            var books = _context.Books
                .Include(b => b.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                books = books.Where(b =>
                    b.Title.Contains(searchString) ||
                    b.Author.Contains(searchString));
            }

            if (categoryId.HasValue)
            {
                books = books.Where(b => b.CategoryId == categoryId.Value);
            }

            int totalBooks = await books.CountAsync();

            int totalPages = (int)Math.Ceiling(
                totalBooks / (double)pageSize
            );

            ViewBag.Categories = new SelectList(
                await _context.Categories.ToListAsync(),
                "Id",
                "CategoryName",
                categoryId
            );

            ViewBag.SearchString = searchString;
            ViewBag.CategoryId = categoryId;
            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = totalPages;

            var result = await books
                .OrderByDescending(b => b.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return View(result);
        }

        // Display book details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null) return NotFound();

            return View(book);
        }

        // Show create form
        public async Task<IActionResult> Create()
        {
            ViewBag.CategoryId = new SelectList(
                await _context.Categories.ToListAsync(),
                "Id",
                "CategoryName"
            );

            return View();
        }

        // Save new book
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book)
        {
            if (await _context.Books.AnyAsync(b => b.ISBN == book.ISBN))
            {
                ModelState.AddModelError("ISBN", "This ISBN already exists.");
            }

            if (ModelState.IsValid)
            {
                _context.Books.Add(book);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.CategoryId = new SelectList(
                await _context.Categories.ToListAsync(),
                "Id",
                "CategoryName",
                book.CategoryId
            );

            return View(book);
        }

        // Show edit form
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books.FindAsync(id);

            if (book == null) return NotFound();

            ViewBag.CategoryId = new SelectList(
                await _context.Categories.ToListAsync(),
                "Id",
                "CategoryName",
                book.CategoryId
            );

            return View(book);
        }

        // Update book
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Book book)
        {
            if (id != book.Id) return NotFound();

            if (await _context.Books.AnyAsync(b =>
                b.ISBN == book.ISBN && b.Id != book.Id))
            {
                ModelState.AddModelError("ISBN", "This ISBN already exists.");
            }

            if (ModelState.IsValid)
            {
                _context.Update(book);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.CategoryId = new SelectList(
                await _context.Categories.ToListAsync(),
                "Id",
                "CategoryName",
                book.CategoryId
            );

            return View(book);
        }

        // Show delete confirmation
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null) return NotFound();

            return View(book);
        }

        // Delete book safely
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            bool hasBorrowRecords = await _context.BorrowRecords
                .AnyAsync(r => r.BookId == id);

            if (hasBorrowRecords)
            {
                TempData["ErrorMessage"] =
                    "This book cannot be deleted because it has borrowing history.";

                return RedirectToAction(nameof(Index));
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
