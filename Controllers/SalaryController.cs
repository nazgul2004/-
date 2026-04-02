using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Milk1.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Milk1.Controllers
{
    public class SalaryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SalaryController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? year, int? month)
        {
            // Формируем список последних 10 лет (например, с 2020 по текущий)
            int currentYear = DateTime.Now.Year;
            List<int> years = Enumerable.Range(currentYear - 9, 10).ToList();
            ViewBag.Years = years;

            if (year != null && month != null)
            {
                var salaries = await _context.Salaries
                    .Where(s => s.Year == year && s.Month == month)
                    .Include(s => s.IdSotrNavigation)
                    .ToListAsync();

                if (!salaries.Any())
                {
                    var paramYear = new SqlParameter("@Year", year);
                    var paramMonth = new SqlParameter("@Month", month);
                    await _context.Database.ExecuteSqlRawAsync("EXEC SalaryRaschet @Year, @Month", paramYear, paramMonth);

                    salaries = await _context.Salaries
                        .Where(s => s.Year == year && s.Month == month)
                        .Include(s => s.IdSotrNavigation)
                        .ToListAsync();
                }

                bool hasUnpaid = salaries.Any(s => !s.Status);
                double totalSum = hasUnpaid
                    ? salaries.Where(s => !s.Status).Sum(s => s.TotalSalary)
                    : salaries.Sum(s => s.TotalSalary);

                foreach (var salary in salaries)
                {
                    salary.General = totalSum;
                }

                await _context.SaveChangesAsync();

                ViewBag.Year = year;
                ViewBag.Month = month;

                return View(salaries);
            }

            return View(new List<Salary>());
        }

        // GET: Salary/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var salary = await _context.Salaries
                .Include(s => s.IdSotrNavigation)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (salary == null)
            {
                return NotFound();
            }

            // Запрет редактирования, если уже выплачено
            if (salary.Status)
            {
                TempData["Error"] = "Редактирование невозможно, зарплата уже выплачена.";
                return RedirectToAction("Index", new { year = salary.Year, month = salary.Month });
            }

            return View(salary);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int Id, double TotalSalary)
        {
            // Получаем запись зарплаты из БД, чтобы знать year, month и сотрудника
            var salary = await _context.Salaries.FindAsync(Id);
            if (salary == null)
            {
                TempData["Error"] = "Запись не найдена.";
                return RedirectToAction("Index");
            }

            if (salary.Status)
            {
                TempData["Error"] = "Редактирование невозможно — зарплата уже выплачена.";
                return RedirectToAction("Index", new { year = salary.Year, month = salary.Month });
            }

            // Вызываем хранимую процедуру для обновления total_salary и general
            var idSotr = salary.IdSotr;
            var year = salary.Year;
            var month = salary.Month;

            // Для вызова хранимки можно использовать ADO.NET напрямую
            var connection = _context.Database.GetDbConnection();

            try
            {
                await connection.OpenAsync();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "SalaryUpdateTotalSalary";
                    command.CommandType = System.Data.CommandType.StoredProcedure;

                    var paramId = command.CreateParameter();
                    paramId.ParameterName = "@ID_sotr";
                    paramId.Value = idSotr;
                    command.Parameters.Add(paramId);

                    var paramYear = command.CreateParameter();
                    paramYear.ParameterName = "@Year";
                    paramYear.Value = year;
                    command.Parameters.Add(paramYear);

                    var paramMonth = command.CreateParameter();
                    paramMonth.ParameterName = "@Month";
                    paramMonth.Value = month;
                    command.Parameters.Add(paramMonth);

                    var paramSalary = command.CreateParameter();
                    paramSalary.ParameterName = "@TotalSalary";
                    paramSalary.Value = TotalSalary;
                    command.Parameters.Add(paramSalary);

                    await command.ExecuteNonQueryAsync();
                }
            }
            finally
            {
                await connection.CloseAsync();
            }

            TempData["Message"] = "Зарплата успешно обновлена.";
            return RedirectToAction("Index", new { year = year, month = month });
        }


        [HttpPost]
        public async Task<IActionResult> Viplata(int year, int month)
        {
            try
            {
                var paramYear = new SqlParameter("@Year", year);
                var paramMonth = new SqlParameter("@Month", month);
                await _context.Database.ExecuteSqlRawAsync("EXEC SalaryViplata @Year, @Month", paramYear, paramMonth);
                TempData["Message"] = "Выплата произведена успешно!";
            }
            catch (SqlException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Index", new { year = year, month = month });
        }
    }
}
