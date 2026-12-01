
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Database;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers
{
    public class BorrowRecordsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BorrowRecordsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display all borrow records

        public async Task<IActionResult> Index(string? searchString)
        {
            var records = _context.BorrowRecords
                .Include(b => b.Book)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                records = records.Where(r =>
                    r.BorrowerName.Contains(searchString) ||
                    r.BorrowerPhone.Contains(searchString));
            }

            ViewBag.SearchString = searchString;

            return View(await records
                .OrderByDescending(r => r.Id)
                .ToListAsync());
        }

        // Show borrowing form

        public async Task<IActionResult> Create()
        {
            var availableBooks = await _context.Books
                .Where(b => b.Quantity > 0)
                .ToListAsync();

            ViewBag.AvailableBooks = availableBooks;
            return View();
        }


        // Save borrow record
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BorrowRecord record)
        {
            if (record.DueDate < record.BorrowDate)
            {
                ModelState.AddModelError(
                    "DueDate",
                    "Due date cannot be earlier than borrow date."
                );
            }

            var book = await _context.Books.FindAsync(record.BookId);

            if (book == null)
            {
                ModelState.AddModelError("BookId", "Book not found.");
            }
            else if (book.Quantity <= 0)
            {
                ModelState.AddModelError(
                    "BookId",
                    "This book is currently unavailable."
                );
            }

            if (ModelState.IsValid && book != null)
            {
                book.Quantity--;

                record.Status = "Borrowed";
                record.ReturnDate = null;

                _context.BorrowRecords.Add(record);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            ViewBag.AvailableBooks = await _context.Books
                .Where(b => b.Quantity > 0)
                .ToListAsync();

            return View(record);
        }


        public async Task<IActionResult> Overdue()
        {
            var overdueRecords = await _context.BorrowRecords
                .Include(r => r.Book)
                .Where(r => r.Status == "Borrowed"
                            && r.DueDate < DateTime.Today)
                .OrderBy(r => r.DueDate)
                .ToListAsync();

            return View(overdueRecords);
        }


        // Return a book
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int id)
        {
            var record = await _context.BorrowRecords
                .Include(r => r.Book)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (record == null)
            {
                return NotFound();
            }

            if (record.Status == "Returned" || record.ReturnDate != null)
            {
                return BadRequest("This book has already been returned.");
            }

            if (record.Book == null)
            {
                return NotFound();
            }

            record.ReturnDate = DateTime.Now;
            record.Status = "Returned";
            record.Book.Quantity++;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
