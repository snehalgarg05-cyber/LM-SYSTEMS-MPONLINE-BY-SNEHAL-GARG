using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LMSystem.Data;

namespace LMSystem.Controllers
{
    public class BorrowController : BaseController
    {
        private readonly LibraryContext _context;

        public BorrowController(LibraryContext context)
        {
            _context = context;
        }

        // GET: Borrow  (currently active borrows)
        public async Task<IActionResult> Index()
        {
            var active = await _context.BorrowRecords
                .Include(br => br.Book)
                .Where(br => br.Status == "Borrowed")
                .OrderByDescending(br => br.BorrowDate)
                .ToListAsync();

            return View(active);
        }

        // GET: Borrow/History  (full log, borrowed + returned)
        public async Task<IActionResult> History()
        {
            var records = await _context.BorrowRecords
                .Include(br => br.Book)
                .OrderByDescending(br => br.BorrowDate)
                .ToListAsync();

            return View(records);
        }

        // POST: Borrow/Return/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int id)
        {
            var record = await _context.BorrowRecords
                .Include(br => br.Book)
                .FirstOrDefaultAsync(br => br.BorrowRecordId == id);

            if (record == null) return NotFound();

            record.Status = "Returned";
            record.ReturnDate = DateTime.Now;

            if (record.Book != null)
            {
                record.Book.IsAvailable = true;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = $"\"{record.Book?.Title}\" was marked as returned.";
            return RedirectToAction(nameof(Index));
        }
    }
}
