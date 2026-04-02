using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Milk1.Models;
using System.Data;

namespace Milk1.Controllers
{
    public class ИнгредиентыController : Controller
    {
        private readonly string _connectionString;
        private readonly ApplicationDbContext _context;

        public ИнгредиентыController(IConfiguration configuration, ApplicationDbContext context)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _context = context;
        }

        public async Task<IActionResult> Index(int? productId)
        {
            // Получаем список продуктов и сырья через EF (можно оставить так)
            var продукты = await _context.ГотоваяПродукцияs.ToListAsync();
            var сырье = await _context.Сырьёs.ToListAsync();

            ViewBag.SelectedProduct = productId;
            ViewBag.СырьеСписок = сырье;

            // Получаем ингредиенты через хранимую процедуру, если выбран продукт
            var ингредиенты = new List<Ингредиенты>();
            if (productId.HasValue)
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                using (SqlCommand command = new SqlCommand("sp_GetИнгредиентыПоПродукту", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductId", productId.Value);

                    await connection.OpenAsync();
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            ингредиенты.Add(new Ингредиенты
                            {
                                Id = Convert.ToInt32(reader["ID"]),
                                Продукция = Convert.ToInt32(reader["ProductId"]),
                                Сырье = Convert.ToInt32(reader["RawMaterialId"]),
                                Количество = Convert.ToDouble(reader["Quantity"]),
                                СырьеNavigation = new Сырьё
                                {
                                    Наименование = reader["RawMaterialName"].ToString()
                                }
                            });
                        }
                    }
                }
            }

            ViewBag.Ингредиенты = ингредиенты;
            return View(продукты);
        }

        [HttpPost]
        public async Task<IActionResult> Добавить(int продукцияId, int сырьеId, string количество)
        {
            var продукты = await _context.ГотоваяПродукцияs.ToListAsync();
            var сырьеСписок = await _context.Сырьёs.ToListAsync();

            if (!double.TryParse(количество, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double parsedQuantity) || parsedQuantity < 0)
            {
                ViewBag.ErrorMessage = "Некорректный ввод количества.";
                ViewBag.SelectedProduct = продукцияId;
                ViewBag.СохранённоеКоличество = количество;
                ViewBag.СохранённоеСырье = сырьеId;
                ViewBag.СырьеСписок = сырьеСписок;
                ViewBag.Ингредиенты = await GetIngredientsByProduct(продукцияId);
                return View("Index", продукты);
            }

            var exists = await _context.Ингредиентыs.AnyAsync(i => i.Продукция == продукцияId && i.Сырье == сырьеId);
            if (exists)
            {
                ViewBag.ErrorMessage = "Это сырье уже добавлено.";
                ViewBag.SelectedProduct = продукцияId;
                ViewBag.СохранённоеКоличество = количество;
                ViewBag.СохранённоеСырье = сырьеId;
                ViewBag.СырьеСписок = сырьеСписок;
                ViewBag.Ингредиенты = await GetIngredientsByProduct(продукцияId);
                return View("Index", продукты);
            }

            var ингредиент = new Ингредиенты
            {
                Продукция = продукцияId,
                Сырье = сырьеId,
                Количество = Math.Round(parsedQuantity, 2)
            };
            _context.Ингредиентыs.Add(ингредиент);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Ингредиент успешно добавлен!";
            return RedirectToAction("Index", new { productId = продукцияId });
        }

        [HttpPost]
        public async Task<IActionResult> Изменить(int id, string количество, int productId, int сырьеId)
        {
            if (!double.TryParse(количество, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double parsedQuantity) || parsedQuantity <= 0)
            {
                TempData["Error"] = "Некорректный ввод количества.";
                return RedirectToAction("Index", new { productId });
            }

            var ингредиент = await _context.Ингредиентыs.FindAsync(id);
            if (ингредиент == null)
            {
                TempData["Error"] = "Ингредиент не найден.";
                return RedirectToAction("Index", new { productId });
            }

            bool exists = await _context.Ингредиентыs.AnyAsync(i => i.Продукция == productId && i.Сырье == сырьеId && i.Id != id);
            if (exists)
            {
                TempData["Error"] = "Это сырье уже добавлено к данной продукции.";
                return RedirectToAction("Index", new { productId });
            }

            ингредиент.Сырье = сырьеId;
            ингредиент.Количество = Math.Round(parsedQuantity, 2);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Ингредиент успешно изменён.";

            return RedirectToAction("Index", new { productId });
        }

        [HttpPost]
        public async Task<IActionResult> Удалить(int id, int productId)
        {
            var ингредиент = await _context.Ингредиентыs.FindAsync(id);
            if (ингредиент != null)
            {
                _context.Ингредиентыs.Remove(ингредиент);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Ингредиент удалён.";
            }
            else
            {
                TempData["Error"] = "Ошибка удаления ингредиента.";
            }
            return RedirectToAction("Index", new { productId });
        }

        // Вспомогательный метод для получения ингредиентов через хранимую процедуру
        private async Task<List<Ингредиенты>> GetIngredientsByProduct(int productId)
        {
            var ингредиенты = new List<Ингредиенты>();
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("sp_GetИнгредиентыПоПродукту", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ProductId", productId);

                await connection.OpenAsync();
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (reader.Read())
                    {
                        ингредиенты.Add(new Ингредиенты
                        {
                            Id = Convert.ToInt32(reader["ID"]),
                            Продукция = Convert.ToInt32(reader["ProductId"]),
                            Сырье = Convert.ToInt32(reader["RawMaterialId"]),
                            Количество = Convert.ToDouble(reader["Quantity"]),
                            СырьеNavigation = new Сырьё
                            {
                                Наименование = reader["RawMaterialName"].ToString()
                            }
                        });
                    }
                }
            }
            return ингредиенты;
        }
    }
}