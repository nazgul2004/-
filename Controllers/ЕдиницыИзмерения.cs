using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Milk1.Models;
using System.Threading.Tasks;

namespace Milk1.Controllers
{
    public class ЕдиницыИзмеренияController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ЕдиницыИзмеренияController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var units = await _context.ЕдиницыИзмеренияs.ToListAsync();
            return View(units);
        }

        public IActionResult Create()
        {
            return PartialView("_CreateEdit", new ЕдиницыИзмерения());
        }

        public async Task<IActionResult> Edit(int id)
        {
            var единицаИзмерения = await _context.ЕдиницыИзмеренияs.FindAsync(id);
            if (единицаИзмерения == null) return NotFound();
            return PartialView("_CreateEdit", единицаИзмерения);
        }

        [HttpPost]
        public async Task<IActionResult> Save(ЕдиницыИзмерения единицаИзмерения)
        {
            if (ModelState.IsValid)
            {
                if (единицаИзмерения.Id == 0)
                {
                    _context.Add(единицаИзмерения);
                    TempData["Success"] = "Единица измерения успешно добавлена!";
                }
                else
                {
                    _context.Update(единицаИзмерения);
                    TempData["Success"] = "Единица измерения успешно изменена!";
                }
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return PartialView("_CreateEdit", единицаИзмерения);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var единицаИзмерения = await _context.ЕдиницыИзмеренияs.FindAsync(id);
            if (единицаИзмерения != null)
            {
                try
                {
                    _context.ЕдиницыИзмеренияs.Remove(единицаИзмерения);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Единица измерения успешно удалена!";
                }
                catch (DbUpdateException)
                {
                    TempData["Error"] = "Невозможно удалить: единица измерения используется в других данных.";
                }
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
