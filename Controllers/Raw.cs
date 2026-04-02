using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Milk1.Models;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Milk1.Controllers
{
    public class СырьеController : Controller
    {
        private readonly ApplicationDbContext _context;

        public СырьеController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var сырьё = await _context.Сырьёs
                .Include(s => s.ЕдиницаИзмеренияNavigation)
                .ToListAsync();

            ViewBag.ЕдиницыИзмерения = new SelectList(await _context.ЕдиницыИзмеренияs.ToListAsync(), "Id", "Наименование");

            return View(сырьё);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(Сырьё сырьё, string Количество, string Сумма)
        {
            try
            {
                // Проверяем и заменяем пустые строки на "0"
                Количество = string.IsNullOrWhiteSpace(Количество) ? "0" : Количество.Replace(',', '.');
                Сумма = string.IsNullOrWhiteSpace(Сумма) ? "0" : Сумма.Replace(',', '.');

                // Преобразуем строки в числа
                сырьё.Количество = double.TryParse(Количество, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsedQuantity) ? parsedQuantity : 0;
                сырьё.Сумма = double.TryParse(Сумма, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsedSum) ? parsedSum : 0;

                // Если ID = 0, добавляем, иначе обновляем
                if (сырьё.Id == 0)
                {
                    await _context.Сырьёs.AddAsync(сырьё);
                    TempData["Success"] = "Сырьё добавлено!";
                }
                else
                {
                    _context.Сырьёs.Update(сырьё);
                    TempData["Success"] = "Сырьё обновлено!";
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                TempData["Error"] = "Ошибка базы данных: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var сырьё = await _context.Сырьёs.FindAsync(id);
            if (сырьё == null)
            {
                return Json(new { success = false, message = "Сырьё не найдено." });
            }

            try
            {
                _context.Сырьёs.Remove(сырьё);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Сырьё успешно удалено!";
                return Json(new { success = true });
            }
            catch (DbUpdateException)
            {
                return Json(new { success = false, message = "Невозможно удалить: сырьё используется в других данных." });
            }
        }



    }
}
