    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Data.SqlClient;
    using Milk1.Models;
    using System.Data;

    namespace Milk1.Controllers
    {
        public class PaymentController : Controller
        {
            private readonly string _connectionString;

            public PaymentController(IConfiguration configuration)
            {
                _connectionString = configuration.GetConnectionString("DefaultConnection");
            }

            public IActionResult Index()
            {
                return View();
            }

            [HttpPost]
            public IActionResult Index(long creditId, DateTime paymentToDate)
            {
                List<Creditpayment> payments = new List<Creditpayment>();

                using (SqlConnection connection = new SqlConnection(_connectionString))
                using (SqlCommand command = new SqlCommand("GeneratePayments", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@CreditID", creditId);
                    command.Parameters.AddWithValue("@PaymentToDate", paymentToDate);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            payments.Add(new Creditpayment
                            {
                                PaymentDate = DateOnly.FromDateTime(reader.GetDateTime(0)),
                                PrincipalPart = reader.GetDecimal(1),
                                InterestPart = reader.GetDecimal(2),
                                TotalAmount = reader.GetDecimal(3),
                                RemainingPrincipal = reader.GetDecimal(4),
                                DaysOverdue = reader.GetInt32(5),
                                PenaltyAmount = reader.GetDecimal(6),
                                FinalAmount = reader.GetDecimal(7),
                                CreditId = creditId // устанавливаем ID кредита вручную
                            });
                        }
                    }
                }

                ViewBag.Message = $"Платежи успешно сгенерированы до {paymentToDate:dd.MM.yyyy}.";
                return View(payments);
            }
        }
    }