using System.Threading.Tasks;
using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Controllers
{
    public class MembersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MembersController(ApplicationDbContext context)
        {
            _context = context;
        }
        // GET: MemberController
        public async Task<ActionResult> Index()
        {
            var members = await _context.Members.OrderByDescending(m => m.Id).ToListAsync();
            return View(members);
        }

        // GET: MemberController/Create
        public async Task<IActionResult> Create(int id)
        {
            if (id > 0)
            {
                var member = await _context.Members.FindAsync(id);
                if (member == null)
                {
                        return NotFound();
                }
                return View(member);

            }
            return View(new Members());
        }

        // POST: MemberController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Email,MembershipDate")] Members members)
        {
            if (ModelState.IsValid)
            {
                if(members.Id == 0)
                {
                    _context.Add(members);
                }
                else
                {
                    _context.Update(members);
                }
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(members);
        }

        // POST: MemberController/Delete/5
        [HttpGet]
        public async Task<ActionResult> Delete(int id)
        {
            var members =  _context.Members.Find(id);
            if (members !=null)
            {
                _context.Remove(members);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
