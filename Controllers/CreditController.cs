using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Milk1.Controllers
{
    public class CreditController : Controller
    {
        private readonly string _connectionString;

        public CreditController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // GET: Credit/Index
        public IActionResult Index()
        {
            return View();
        }

        // POST: Credit/Index
        [HttpPost]
        public IActionResult Index(decimal sum, DateTime beginDate, int termYears, decimal rateYearly, decimal lateFeeRate)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("CreateCredit", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@Sum", sum);
                command.Parameters.AddWithValue("@BeginDate", beginDate);
                command.Parameters.AddWithValue("@TermYears", termYears);
                command.Parameters.AddWithValue("@RateYearly", rateYearly);
                command.Parameters.AddWithValue("@LateFeeRate", lateFeeRate);

                connection.Open();
                var result = command.ExecuteScalar();
                ViewBag.Message = $"Кредит успешно создан. ID: {result}";
            }

            return View();
        }
    }
}
