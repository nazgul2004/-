using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Milk1.Models;

namespace Milk1.Controllers
{
    public class ProdazhaProdukciiController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProdazhaProdukciiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: форма продажи
        public IActionResult Create()
        {
            var produkty = _context.ГотоваяПродукцияs.ToList();
            ViewBag.Produkcii = produkty;

            ViewBag.SotrudnikiList = new SelectList(_context.Сотрудникиs, "Id", "Фио");

            var nacenka = _context.Бюджетs
                .Select(b => b.Процент)
                .FirstOrDefault();

            ViewBag.Nacenka = nacenka;

            if (TempData.ContainsKey("Message"))
            {
                ViewBag.Message = TempData["Message"];
            }


            return View();
        }


        // POST: выполнение продажи
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int produkciyaId, double kolichestvo, int sotrudnikId, DateOnly data)
        {
            var resultParam = new SqlParameter
            {
                ParameterName = "@result",
                SqlDbType = System.Data.SqlDbType.Int,
                Direction = System.Data.ParameterDirection.Output
            };

            try
            {
                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC ProdajaProdukciiHranimka @produkciya_id, @kolichestvo, @sotrudnik, @data, @result OUT",
                    new SqlParameter("@produkciya_id", produkciyaId),
                    new SqlParameter("@kolichestvo", kolichestvo),
                    new SqlParameter("@sotrudnik", sotrudnikId.ToString()),
                    new SqlParameter("@data", data),
                    resultParam
                );

                int result = (int)resultParam.Value;

                if (result == 0)
                {
                    ViewBag.Message = "Недостаточно продукции на складе.";
                }
                else if (result == 1)
                {
                    TempData["Message"] = "Продажа успешно выполнена.";
                    return RedirectToAction(nameof(Create));
                }
                else
                {
                    ViewBag.Message = "Произошла ошибка при выполнении продажи.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Ошибка: " + ex.Message;
            }

            // В случае ошибки — восстановить выбор
            ViewBag.Produkcii = _context.ГотоваяПродукцияs.ToList();               // обязательно!
            ViewBag.Nacenka = _context.Бюджетs.Select(b => b.Процент).FirstOrDefault();
            ViewBag.ProdukciiList = new SelectList(_context.ГотоваяПродукцияs, "Id", "Наименование", produkciyaId);
            ViewBag.SotrudnikiList = new SelectList(_context.Сотрудникиs, "Id", "Фио", sotrudnikId);
            ViewBag.SelectedKolichestvo = kolichestvo;
            ViewBag.SelectedData = data;

            return View();
        }

        public IActionResult Index()
        {
            var prodazhi = _context.ПродажаПродукцииs
                .Include(p => p.ПродукцияNavigation)
                .Include(p => p.СотрудникNavigation)
                .ToList();

            return View(prodazhi);
        }
    
    }
}
