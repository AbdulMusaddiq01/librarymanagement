using System.Threading.Tasks;
using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Controllers
{
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BooksController(ApplicationDbContext context)
        {
            _context = context;
        }
        // GET: BooksController
        public async Task<IActionResult> Index()
        {
            var books = await _context.Books.OrderByDescending(b=> b.Id).ToListAsync();
            return View(books);
        }

        // GET: BooksController/Details/5
        public IActionResult Details(int id)
        {
            return View();
        }

        // GET: BooksController/Create
        public async Task<IActionResult> Create(int id)
        {
            if (id > 0)
            {
                var book = await _context.Books.FindAsync(id);
                if (book == null)
                {
                    return NotFound();
                }
                return View(book);
            }
            return View(new Books());
        }

        // POST: BooksController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Author,Category,AvailableCopies,TotalCopies")] Books books)
        {
            if (ModelState.IsValid)
            {
                if (books.Id == null)
                {
                    _context.Add(books);
                }
                else
                {
                    _context.Update(books);
                }
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(books);
        }

        // GET: BooksController/Edit/5
        public IActionResult Edit(int id)
        {
            //var 
            return View();
        }

        // POST: BooksController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, IFormCollection collection)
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

        // GET: BooksController/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {

            var book =  _context.Books.Find(id);
            if (book !=null)
            {
                _context.Books.Remove(book);
                _context.SaveChanges();

            }
            return RedirectToAction(nameof(Index));
        }

  
    }
}
