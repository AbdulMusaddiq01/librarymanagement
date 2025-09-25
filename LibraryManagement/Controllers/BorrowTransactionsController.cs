using System.Threading.Tasks;
using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Controllers
{
    public class BorrowTransactionsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public BorrowTransactionsController(ApplicationDbContext context)
        {
            _context = context;
            
        }
        // GET: BorrowTransactionsController
        public async Task<IActionResult> Index()
        {
            var transactions = await _context.BorrowTransactions.Include(b => b.Book).Include(m => m.Member).OrderByDescending(d => d.Id).ToListAsync();
            return View(transactions);
        }

        // GET: BorrowTransactionsController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: BorrowTransactionsController/Create
        public async Task<IActionResult> Create(int id)
        {
            if (id > 0)
            {
                var transaction = await _context.BorrowTransactions.Include(b => b.Book).Include(m => m.Member).FirstOrDefaultAsync(t => t.Id == id);
                ViewData["BookId"] = new SelectList(_context.Books, "Id", "Title",transaction.BookId);
                ViewData["MemberId"] = new SelectList(_context.Members, "Id", "Name",transaction.MemberId);
                if (transaction == null)
                {
                    return NotFound();
                }
                return View(transaction);
            }
            ViewData["BookId"] = new SelectList(_context.Books, "Id", "Title");
            ViewData["MemberId"] = new SelectList(_context.Members, "Id", "Name");

            return View(new BorrowTransactions());
        }

        // POST: BorrowTransactionsController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create( BorrowTransactions borrowTransactions)
        {
            if (ModelState.IsValid)
            {
                if (borrowTransactions.Id == 0)
                {
                    var existingBorrow = await _context.BorrowTransactions.FirstOrDefaultAsync(
                    x => x.BookId == borrowTransactions.BookId &&
                         x.MemberId == borrowTransactions.MemberId &&
                         x.DueDate > DateTime.Now &&
                         x.ReturnDate == null
                    );
                    ViewData["BookId"] = new SelectList(_context.Books, "Id", "Title", borrowTransactions.BookId);
                    ViewData["MemberId"] = new SelectList(_context.Members, "Id", "Name", borrowTransactions.MemberId);

                    var isBookAvailable = await _context.Books.FindAsync(borrowTransactions.BookId);
                    if (isBookAvailable.AvailableCopies == 0)
                    {
                        TempData["isBookAvailable"] = "Copies Not Available";
                        return View(borrowTransactions);
                    }

                    if (existingBorrow != null)
                    {
                        TempData["ErrorMessage"] = "This user has already borrowed this book and not yet returned it.";
                        return View(borrowTransactions);
                    }
                   

                    _context.Add(borrowTransactions);
                    await _context.SaveChangesAsync();
                    var book = await _context.Books.FindAsync(borrowTransactions.BookId);
                    if (book !=null && book.AvailableCopies > 0)
                    {
                        book.AvailableCopies -= 1;
                        _context.Update(book);
                       await _context.SaveChangesAsync();
                    }
                }
                else
                {
                    if (borrowTransactions.ReturnDate.HasValue && borrowTransactions.DueDate.HasValue)
                    {
                        if (borrowTransactions.ReturnDate.Value > borrowTransactions.DueDate.Value)
                        {
                            var daysLate = (borrowTransactions.ReturnDate.Value - borrowTransactions.DueDate.Value).Days;
                            borrowTransactions.FineAmount = daysLate * 10;
                        }
                    }
                    else
                    {
                        borrowTransactions.FineAmount = 0;
                    }
                    _context.Update(borrowTransactions);
                   await _context.SaveChangesAsync();
                    var book = await _context.Books.FindAsync(borrowTransactions.BookId);
                    if (book != null)
                    {
                        book.AvailableCopies += 1;
                        _context.Update(book);
                       await _context.SaveChangesAsync();
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(borrowTransactions);
        }

        // GET: BorrowTransactionsController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: BorrowTransactionsController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: BorrowTransactionsController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: BorrowTransactionsController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
