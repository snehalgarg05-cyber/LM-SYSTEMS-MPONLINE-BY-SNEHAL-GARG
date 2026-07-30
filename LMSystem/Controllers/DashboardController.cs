using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LMSystem.Data;
using LMSystem.Models.ViewModels;

namespace LMSystem.Controllers
{
    public class DashboardController : BaseController
    {
        private readonly LibraryContext _context;

        public DashboardController(LibraryContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new DashboardViewModel
            {
                TotalBooks = await _context.Books.CountAsync(),
                AvailableBooks = await _context.Books.CountAsync(b => b.IsAvailable),
                BorrowedBooks = await _context.Books.CountAsync(b => !b.IsAvailable),
                TotalBorrowRecords = await _context.BorrowRecords.CountAsync(),

                RecentBooks = await _context.Books
                    .OrderByDescending(b => b.CreatedAt)
                    .Take(5)
                    .ToListAsync(),

                ActiveBorrows = await _context.BorrowRecords
                    .Include(br => br.Book)
                    .Where(br => br.Status == "Borrowed")
                    .OrderByDescending(br => br.BorrowDate)
                    .Take(5)
                    .ToListAsync(),

                RecentActivity = await _context.BorrowRecords
                    .Include(br => br.Book)
                    .OrderByDescending(br => br.BorrowDate)
                    .Take(5)
                    .ToListAsync()
            };

            return View(vm);
        }
    }
}
