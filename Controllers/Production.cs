using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Milk1.Models;
using System.Data;

namespace Milk1.Controllers
{
    public class ProductionController : Controller
    {
        private readonly string _connectionString;
        private readonly ApplicationDbContext _context;

        public ProductionController(IConfiguration configuration, ApplicationDbContext context)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _context = context; // может использоваться для других целей, но в этом контроллере не обязателен
        }

        // GET: Production/Index
        public async Task<IActionResult> Index()
        {
            var model = new ProductionViewModel
            {
                Products = await GetProductsFromProcedure(),
                Employees = await GetEmployeesFromProcedure(),
                ProductionDate = DateOnly.FromDateTime(DateTime.Today)
            };
            return View(model);
        }

        // GET: Production/History
        public async Task<IActionResult> History()
        {
            var history = new List<ПроизводствоПродукции>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("ManageProduction", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Action", "GetHistory");

                await connection.OpenAsync();
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (reader.Read())
                    {
                        history.Add(new ПроизводствоПродукции
                        {
                            Id = Convert.ToInt32(reader["ID"]),
                            Продукция = Convert.ToInt32(reader["ProductId"]),
                            ПродукцияNavigation = new ГотоваяПродукция
                            {
                                Наименование = reader["ProductName"].ToString()
                            },
                            Количество = Convert.ToDouble(reader["Quantity"]),
                            Дата = DateOnly.FromDateTime(Convert.ToDateTime(reader["ProductionDate"])),
                            Сотрудник = Convert.ToInt32(reader["EmployeeId"]),
                            СотрудникNavigation = new Сотрудники
                            {
                                Фио = reader["EmployeeName"].ToString()
                            }
                        });
                    }
                }
            }

            return View(history);
        }

        // POST: Production/Index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(int ProductId, string QuantityToProduce, int EmployeeId, DateTime? ProductionDate)
        {
            // Парсинг количества
            double parsedQty;
            if (!double.TryParse(QuantityToProduce, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out parsedQty) || parsedQty <= 0)
            {
                ModelState.AddModelError("", "Некорректное значение количества.");
            }

            // Создаем модель для возврата в представление
            var model = new ProductionViewModel
            {
                ProductId = ProductId,
                QuantityToProduce = parsedQty,
                EmployeeId = EmployeeId,
                ProductionDate = ProductionDate.HasValue ? DateOnly.FromDateTime(ProductionDate.Value) : DateOnly.FromDateTime(DateTime.Today),
                Products = await GetProductsFromProcedure(),
                Employees = await GetEmployeesFromProcedure()
            };

            if (!ModelState.IsValid)
                return View(model);

            // Вызов хранимой процедуры
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("ManageProduction", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@Action", "Produce");
                command.Parameters.AddWithValue("@ProductId", ProductId);
                command.Parameters.AddWithValue("@Quantity", parsedQty);
                command.Parameters.AddWithValue("@EmployeeId", EmployeeId);
                command.Parameters.AddWithValue("@ProductionDate", ProductionDate ?? DateTime.Today);

                // Выходные параметры
                var successParam = new SqlParameter("@Success", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                var messageParam = new SqlParameter("@ResultMessage", SqlDbType.NVarChar, 255) { Direction = ParameterDirection.Output };

                command.Parameters.Add(successParam);
                command.Parameters.Add(messageParam);

                try
                {
                    await connection.OpenAsync();
                    await command.ExecuteNonQueryAsync();

                    bool success = successParam.Value != DBNull.Value && Convert.ToBoolean(successParam.Value);
                    string message = messageParam.Value?.ToString() ?? "";

                    if (success)
                    {
                        model.SuccessMessage = message;
                    }
                    else
                    {
                        ModelState.AddModelError("", message);
                    }
                }
                catch (SqlException ex)
                {
                    ModelState.AddModelError("", "Ошибка базы данных: " + ex.Message);
                }
            }

            return View(model);
        }

        // Вспомогательные методы для получения списков
        private async Task<List<ГотоваяПродукция>> GetProductsFromProcedure()
        {
            var products = new List<ГотоваяПродукция>();
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("ManageProduction", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Action", "GetProducts");

                await connection.OpenAsync();
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (reader.Read())
                    {
                        products.Add(new ГотоваяПродукция
                        {
                            Id = Convert.ToInt32(reader["ID"]),
                            Наименование = reader["наименование"].ToString()
                        });
                    }
                }
            }
            return products;
        }

        private async Task<List<Сотрудники>> GetEmployeesFromProcedure()
        {
            var employees = new List<Сотрудники>();
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("ManageProduction", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Action", "GetEmployees");

                await connection.OpenAsync();
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (reader.Read())
                    {
                        employees.Add(new Сотрудники
                        {
                            Id = Convert.ToInt32(reader["ID"]),
                            Фио = reader["ФИО"].ToString()
                        });
                    }
                }
            }
            return employees;
        }
    }
}