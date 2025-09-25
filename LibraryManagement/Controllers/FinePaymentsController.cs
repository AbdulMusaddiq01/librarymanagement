using System.Threading.Tasks;
using LibraryManagement.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Models;

namespace LibraryManagement.Controllers
{
    public class FinePaymentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FinePaymentsController(ApplicationDbContext context)
        {
            _context = context;
        }
        // GET: FinePaymentsController
        public async Task<ActionResult> Index()
        {
            var payments = await _context.FinePayments.Include(f => f.Member).OrderDescending().ToListAsync();
            return View(payments);
        }

        

        // GET: FinePaymentsController/Create
        public async Task<IActionResult> Create(int id)
        {
            if (id > 0) { 
                var payment = await _context.FinePayments.Include(f => f.Member).FirstOrDefaultAsync(f => f.Id == id);

                var fineAmount = await _context.BorrowTransactions.Where(b => b.MemberId == payment.MemberId).SumAsync(b => b.FineAmount);
                var paidAmount = await _context.FinePayments.Where(b => b.MemberId == payment.MemberId).SumAsync(b => b.PaidAmount);

                payment.TotalPaid = paidAmount;
                payment.TotalFine = fineAmount;

                ViewData["MemberId"] = new SelectList(_context.Members, "Id", "Name", payment.MemberId);
                return View(payment);
            }

            ViewData["MemberId"] = new SelectList(_context.Members, "Id", "Name");
            return View(new FinePayments());
        }

        // POST: FinePaymentsController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FinePayments finePayments)
        {
            if (ModelState.IsValid)
            {
                if (finePayments.Id == 0 && finePayments.PaidAmount > 0)
                {

                    _context.Add(finePayments);
                    await _context.SaveChangesAsync();
                }
                else if (finePayments.PaidAmount > 0)
                {
                    _context.Update(finePayments);
                    await _context.SaveChangesAsync();
                }
                return RedirectToAction(nameof(Index));
            }

            return View(finePayments);
        }

        [HttpGet]
        public async Task<IActionResult> GetAmounts(int memberId)
        {
            var fineAmount = await _context.BorrowTransactions.Where(b => b.MemberId == memberId).SumAsync(b => b.FineAmount);
            var paidAmount = await _context.FinePayments.Where(b => b.MemberId == memberId).SumAsync(b => b.PaidAmount);



            return Json(new
            {
                TotalFine = fineAmount,
                TotalPaid = paidAmount
            });
        }

        // GET: FinePaymentsController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: FinePaymentsController/Edit/5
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

        // GET: FinePaymentsController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: FinePaymentsController/Delete/5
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
