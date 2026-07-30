using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LMSystem.Data;
using LMSystem.Models;

namespace LMSystem.Controllers
{
    public class BooksController : BaseController
    {
        private readonly LibraryContext _context;

        public BooksController(LibraryContext context)
        {
            _context = context;
        }

        // GET: Books
        public async Task<IActionResult> Index(string? search)
        {
            var query = _context.Books.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(b =>
                    b.Title.Contains(search) ||
                    b.Author.Contains(search) ||
                    b.ISBN.Contains(search));
            }

            ViewData["CurrentSearch"] = search;

            var books = await query.OrderBy(b => b.Title).ToListAsync();
            return View(books);
        }

        // GET: Books/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books.FirstOrDefaultAsync(b => b.BookId == id);
            if (book == null) return View("NotFound");

            return View(book);
        }

        // GET: Books/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Book { PublishedDate = DateTime.Today });
        }

        // POST: Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book)
        {
            if (await _context.Books.AnyAsync(b => b.ISBN == book.ISBN))
            {
                ModelState.AddModelError(nameof(Book.ISBN), "A book with this ISBN already exists.");
            }

            if (!ModelState.IsValid)
            {
                return View(book);
            }

            book.IsAvailable = true;
            book.CreatedAt = DateTime.Now;

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"\"{book.Title}\" was added to the library.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Books/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books.FindAsync(id);
            if (book == null) return View("NotFound");

            return View(book);
        }

        // POST: Books/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Book book)
        {
            if (id != book.BookId) return NotFound();

            var existing = await _context.Books.AsNoTracking().FirstOrDefaultAsync(b => b.BookId == id);
            if (existing == null) return View("NotFound");

            if (await _context.Books.AnyAsync(b => b.ISBN == book.ISBN && b.BookId != id))
            {
                ModelState.AddModelError(nameof(Book.ISBN), "A book with this ISBN already exists.");
            }

            if (!ModelState.IsValid)
            {
                return View(book);
            }

            // Preserve server-managed fields that aren't part of the edit form.
            book.IsAvailable = existing.IsAvailable;
            book.CreatedAt = existing.CreatedAt;

            try
            {
                _context.Update(book);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Books.AnyAsync(b => b.BookId == id))
                {
                    return View("NotFound");
                }
                throw;
            }

            TempData["Success"] = $"\"{book.Title}\" was updated.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Books/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books.FirstOrDefaultAsync(b => b.BookId == id);
            if (book == null) return View("NotFound");

            return View(book);
        }

        // POST: Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"\"{book.Title}\" was removed from the library.";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Books/Borrow/5
        [HttpGet]
        public async Task<IActionResult> Borrow(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books.FirstOrDefaultAsync(b => b.BookId == id);
            if (book == null) return View("NotFound");

            if (!book.IsAvailable)
            {
                TempData["Error"] = "This book is currently not available.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var record = new BorrowRecord { BookId = book.BookId, Book = book };
            return View(record);
        }

        // POST: Books/Borrow
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Borrow(BorrowRecord record)
        {
            var book = await _context.Books.FindAsync(record.BookId);
            if (book == null) return View("NotFound");

            if (!book.IsAvailable)
            {
                ModelState.AddModelError(string.Empty, "This book is no longer available.");
            }

            if (!ModelState.IsValid)
            {
                record.Book = book;
                return View(record);
            }

            record.BorrowDate = DateTime.Now;
            record.DueDate = DateTime.Now.AddDays(14);
            record.Status = "Borrowed";
            record.ReturnDate = null;

            book.IsAvailable = false;

            _context.BorrowRecords.Add(record);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"\"{book.Title}\" was borrowed by {record.BorrowerName}.";
            return RedirectToAction(nameof(Index));
        }
    }
}
