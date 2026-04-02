using Microsoft.AspNetCore.Mvc;
using Milk1.Models;
using Microsoft.EntityFrameworkCore;

namespace Milk1.Controllers
{
    public class БюджетController : Controller
    {
        private readonly ApplicationDbContext _context;

        public БюджетController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Budget/Index
        public async Task<IActionResult> Index()
        {
            // Предполагаем, что существует только одна запись
            var budget = await _context.Бюджетs.FirstOrDefaultAsync();
            return View(budget);
        }

        // POST: Budget/Index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Бюджет бюджет)
        {
            if (ModelState.IsValid)
            {
                // Проверяем, существует ли уже запись с таким ID
                var existingBudget = await _context.Бюджетs.FirstOrDefaultAsync();
                if (existingBudget != null)
                {
                    // Обновляем существующую запись
                    existingBudget.СуммаБюджета = бюджет.СуммаБюджета;
                    existingBudget.Процент = бюджет.Процент;
                    existingBudget.Bonus = бюджет.Bonus; // Обновляем Bonus
                    _context.Update(existingBudget);
                    await _context.SaveChangesAsync();
                }
                return RedirectToAction(nameof(Index));
            }
            return View(бюджет);
        }
    }
}
