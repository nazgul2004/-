using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using Milk1.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Milk1.Controllers
{
    public class ГотоваяПродукцияController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ГотоваяПродукцияController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var продукты = await _context.ГотоваяПродукцияs
                .Include(p => p.ЕдиницаИзмерения1Navigation)
                .ToListAsync();

            ViewBag.ЕдиницыИзмерения = new SelectList(_context.ЕдиницыИзмеренияs, "Id", "Наименование");

            return View(продукты);
        }

        [HttpPost]
        public async Task<IActionResult> Добавить(string наименование, int единицаИзмерения, string количество, string сумма)
        {
            double parsedQuantity = 0, parsedSum = 0;

            if (!string.IsNullOrWhiteSpace(количество))
            {
                double.TryParse(количество, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out parsedQuantity);
            }

            if (!string.IsNullOrWhiteSpace(сумма))
            {
                double.TryParse(сумма, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out parsedSum);
            }

            var продукция = new ГотоваяПродукция
            {
                Наименование = наименование,
                ЕдиницаИзмерения1 = единицаИзмерения,
                Количество = Math.Round(parsedQuantity, 5),
                Сумма = Math.Round(parsedSum, 5)
            };

            _context.ГотоваяПродукцияs.Add(продукция);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Продукция успешно добавлена!";

            return RedirectToAction("Index");
        }


        [HttpPost]
        public async Task<IActionResult> Изменить(int id, string наименование, int единицаИзмерения, string количество, string сумма)
        {
            if (!double.TryParse(количество, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double parsedQuantity) || parsedQuantity <= 0 ||
                !double.TryParse(сумма, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double parsedSum) || parsedSum < 0)
            {
                TempData["Error"] = "Некорректный ввод данных.";
                return RedirectToAction("Index");
            }

            var продукция = await _context.ГотоваяПродукцияs.FindAsync(id);
            if (продукция == null)
            {
                TempData["Error"] = "Продукция не найдена.";
            }
            else
            {
                продукция.Наименование = наименование;
                продукция.ЕдиницаИзмерения1 = единицаИзмерения;
                продукция.Количество = Math.Round(parsedQuantity, 5);
                продукция.Сумма = Math.Round(parsedSum, 5);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Продукция успешно изменена.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Удалить(int id)
        {
            var продукция = await _context.ГотоваяПродукцияs.FindAsync(id);
            if (продукция != null)
            {
                _context.ГотоваяПродукцияs.Remove(продукция);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Продукция удалена.";
            }
            else
            {
                TempData["Error"] = "Ошибка удаления продукции.";
            }
            return RedirectToAction("Index");
        }
    }
}
