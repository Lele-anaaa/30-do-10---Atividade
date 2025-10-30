using System.Diagnostics;
using _30_do_10___Atividade.Models;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace _30_do_10___Atividade.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Cadastrar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Cadastrar(string nome, string sobrenome, int idade, int cpf)
        {
            if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(sobrenome))
            {
                ViewData["Message"] = "O nome e o sobrenome não podem estar vazios. ";
                return View();
            }

            string connectionString = "Server=localhost;Database=mundoTech,;Uid=root;Pwd=123456;";
            string query = "INSERT INTO cadastrar (nome, sobrenome, idade, cpf) VALUES (@nome, @sobrenome, @idade, @cpf);";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@nome", nome);
                command.Parameters.AddWithValue("@sobrenome", sobrenome);
                command.Parameters.AddWithValue("@idade", idade);
                command.Parameters.AddWithValue("@cpf", cpf);


                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Message"] = linhasAfetadas > 0
                    ? "A pessoa foi cadastrado com sucesso!"
                    : "Ocorreu um erro e a pessoa não foi cadastrado.";
            }

            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";

            }
            return View();
        }

        public IActionResult enderecoentrega()
        {
            return View();
        }

        [HttpPost]
        public IActionResult enderecoentrega(int numerocasa, string bairro)
        {
            if (string.IsNullOrEmpty(bairro))
            {
                ViewData["Message"] = "O numerocasa e o bairro não podem estar vazios. ";
                return View();
            }

            string connectionString = "Server=localhost;Database=mundoTech,;Uid=root;Pwd=123456;";
            string query = "INSERT INTO enderecoentrega (numerocasa, bairro) VALUES (@numerocasa, @bairro);";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@numerocasa", numerocasa);
                command.Parameters.AddWithValue("@bairro", bairro);


                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Message"] = linhasAfetadas > 0
                    ? "O endereço foi cadastrado com sucesso!"
                    : "Ocorreu um erro e o endereço não foi cadastrado.";
            }

            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";

            }
            return View();
        }
        public IActionResult pagamento()
        {
            return View();
        }

        [HttpPost]
        public IActionResult pagamento(int cpf, int numerocartao, int validade, int cvv)
        {

            string connectionString = "Server=localhost;Database=mundoTech,;Uid=root;Pwd=123456;";
            string query = "INSERT INTO pagamento (cpf, numerocartao, validade, cvv) VALUES (@cpf, @numerocartao, @validade, @cvv);";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@cpf", cpf);
                command.Parameters.AddWithValue("@numerocartao", numerocartao);
                command.Parameters.AddWithValue("@validade", validade);
                command.Parameters.AddWithValue("@cvv", cvv);


                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Message"] = linhasAfetadas > 0
                    ? "O pagamento foi cadastrado com sucesso!"
                    : "Ocorreu um erro e o pagamento não foi cadastrado.";
            }

            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";

            }
            return View();
        }
    }
}

