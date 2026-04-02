using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Milk1.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Milk1.Controllers
{
    public class СотрудникиController : Controller
    {
        private readonly ApplicationDbContext _context;

        public СотрудникиController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var сотрудники = await _context.Сотрудникиs.Include(s => s.ДолжностьNavigation).ToListAsync();
            return View(сотрудники);
        }

        public IActionResult Create()
        {
            ViewBag.Должности = new SelectList(_context.Должностиs, "Id", "Должность");
            return View(new Сотрудники());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Сотрудники сотрудник)
        {
            if (ModelState.IsValid)
            {
                _context.Add(сотрудник);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Должности = new SelectList(_context.Должностиs, "Id", "Должность", сотрудник.Должность);
            return View(сотрудник);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var сотрудник = await _context.Сотрудникиs.FindAsync(id);
            if (сотрудник == null) return NotFound();

            ViewBag.Должности = new SelectList(_context.Должностиs, "Id", "Должность", сотрудник.Должность);
            return View(сотрудник);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Сотрудники сотрудник)
        {
            if (id != сотрудник.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(сотрудник);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Сотрудникиs.Any(e => e.Id == сотрудник.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Должности = new SelectList(_context.Должностиs, "Id", "Должность", сотрудник.Должность);
            return View(сотрудник);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var сотрудник = await _context.Сотрудникиs.Include(s => s.ДолжностьNavigation).FirstOrDefaultAsync(m => m.Id == id);
            if (сотрудник == null) return NotFound();

            return View(сотрудник);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var сотрудник = await _context.Сотрудникиs.FindAsync(id);
            if (сотрудник != null)
            {
                _context.Сотрудникиs.Remove(сотрудник);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
