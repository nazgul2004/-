using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Milk1.Models;
using Microsoft.EntityFrameworkCore;
using System.Data;

public class ЗакупкаСырьяController : Controller
{
    private readonly string _connectionString;
    private readonly ApplicationDbContext _context;

    public ЗакупкаСырьяController(IConfiguration configuration, ApplicationDbContext context)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
        _context = context;
    }

    private async Task<ЗакупкаСырья> GetNewЗакупка()
    {
        // Получаем сгруппированные закупки через хранимую процедуру
        var закупки = new List<ЗакупкаСырья>();

        using (SqlConnection connection = new SqlConnection(_connectionString))
        using (SqlCommand command = new SqlCommand("ZakupkaSyrjaHranimka", connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@Action", "GetGrouped");

            await connection.OpenAsync();
            using (SqlDataReader reader = await command.ExecuteReaderAsync())
            {
                while (reader.Read())
                {
                    закупки.Add(new ЗакупкаСырья
                    {
                        СырьеNavigation = new Сырьё
                        {
                            Наименование = reader["СырьеНаименование"].ToString()
                        },
                        Количество = reader["ОбщееКоличество"] != DBNull.Value
                            ? Convert.ToDouble(reader["ОбщееКоличество"]) : 0,
                        Сумма = reader["ОбщаяСумма"] != DBNull.Value
                            ? Convert.ToDouble(reader["ОбщаяСумма"]) : 0
                        // Убрали СотрудникNavigation
                    });
                }
            }
        }

        ViewBag.Закупки = закупки;
        ViewBag.СырьеСписок = new SelectList(_context.Сырьёs.ToList(), "Id", "Наименование");
        ViewBag.СотрудникСписок = new SelectList(_context.Сотрудникиs.ToList(), "Id", "Фио");

        return new ЗакупкаСырья
        {
            Дата = DateOnly.FromDateTime(DateTime.Today),
        };
    }
    [HttpGet]
    public async Task<IActionResult> История()
    {
        var история = new List<ЗакупкаСырья>();

        using (SqlConnection connection = new SqlConnection(_connectionString))
        using (SqlCommand command = new SqlCommand("ZakupkaSyrjaHranimka", connection))
        {
            command.CommandType = CommandType.StoredProcedure;

            // ДОБАВЛЯЕМ ПАРАМЕТР @Action
            command.Parameters.AddWithValue("@Action", "GetHistory");

            await connection.OpenAsync();
            using (SqlDataReader reader = await command.ExecuteReaderAsync())
            {
                while (reader.Read())
                {
                    история.Add(new ЗакупкаСырья
                    {
                        Id = Convert.ToInt32(reader["ID"]),
                        Сырье = Convert.ToInt32(reader["СырьеId"]),
                        СырьеNavigation = new Сырьё
                        {
                            Наименование = reader["СырьеНаименование"].ToString()
                        },
                        Количество = reader["количество"] != DBNull.Value
                            ? Convert.ToDouble(reader["количество"]) : 0,
                        Сумма = reader["сумма"] != DBNull.Value
                            ? Convert.ToDouble(reader["сумма"]) : 0,
                        Дата = reader["дата"] != DBNull.Value
                            ? DateOnly.FromDateTime(Convert.ToDateTime(reader["дата"])) : null,
                        Сотрудник = reader["СотрудникId"] != DBNull.Value
                            ? Convert.ToInt32(reader["СотрудникId"]) : 0,
                        СотрудникNavigation = new Сотрудники
                        {
                            Фио = reader["СотрудникФИО"]?.ToString() ?? ""
                        }
                    });
                }
            }
        }

        return View("Index1", история);
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        return View(await GetNewЗакупка());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Сырье,Количество,Сумма,Дата,Сотрудник")] ЗакупкаСырья закупкаСырья)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        using (SqlCommand command = new SqlCommand("ZakupkaSyrjaHranimka", connection))
        {
            command.CommandType = CommandType.StoredProcedure;

            // ДОБАВЛЯЕМ ПАРАМЕТР @Action
            command.Parameters.AddWithValue("@Action", "Insert");

            // Входные параметры
            command.Parameters.AddWithValue("@syrje_id", закупкаСырья.Сырье ?? 0);
            command.Parameters.AddWithValue("@kolichestvo", закупкаСырья.Количество ?? 0);
            command.Parameters.AddWithValue("@summa", закупкаСырья.Сумма ?? 0);
            command.Parameters.AddWithValue("@sotrudnik", закупкаСырья.Сотрудник ?? 0);
            command.Parameters.AddWithValue("@data", закупкаСырья.Дата?.ToDateTime(TimeOnly.MinValue) ?? DateTime.Today);

            // Выходной параметр
            var resultParam = new SqlParameter("@result", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(resultParam);

            try
            {
                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();

                int result = Convert.ToInt32(resultParam.Value);

                switch (result)
                {
                    case 1:
                        TempData["Message"] = "Закупка успешно оформлена.";
                        return RedirectToAction("Index");
                    case 0:
                        ViewBag.Message = "Недостаточно средств в бюджете.";
                        break;
                    case -1:
                        ViewBag.Message = "Произошла ошибка при оформлении закупки.";
                        break;
                }
            }
            catch (SqlException ex)
            {
                ViewBag.Message = "Ошибка базы данных: " + ex.Message;
            }
        }

        // В случае ошибки возвращаемся на форму с сохранением введенных данных
        var model = await GetNewЗакупка();
        model.Сырье = закупкаСырья.Сырье;
        model.Количество = закупкаСырья.Количество;
        model.Сумма = закупкаСырья.Сумма;
        model.Сотрудник = закупкаСырья.Сотрудник;

        return View("Index", model);
    }
}