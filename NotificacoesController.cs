using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace backendNewbytin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificacoesController : ControllerBase
    {
        private readonly string _conn =
            "Server=localhost;Database=LoginDB;Trusted_Connection=True;TrustServerCertificate=True;";
        [HttpGet("{email}")]
        public IActionResult GetNotificacoes(string email)
        {
            var lista = new List<object>();
            using var conn = new SqlConnection(_conn);
            conn.Open();
            string sql = @"
                SELECT Id, EmailDestino, Titulo, Mensagem, Lida, DataEnvio
                FROM Notificacoes
                WHERE EmailDestino = @Email
                ORDER BY DataEnvio DESC
            ";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Email", email);
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                lista.Add(new
                {
                    Id = (int)rd["Id"],
                    EmailDestino = rd["EmailDestino"].ToString(),
                    Titulo = rd["Titulo"].ToString(),
                    Mensagem = rd["Mensagem"].ToString(),
                    Lida = (bool)rd["Lida"],
                    DataEnvio = rd["DataEnvio"]
                });
            }
            return Ok(lista);
        }
        [HttpPost]
        public IActionResult CriarNotificacao([FromBody] NotificacaoRequest r)
        {
            if (string.IsNullOrWhiteSpace(r.EmailDestino))
                return BadRequest(new { message = "EmailDestino é obrigatório." });
            using var conn = new SqlConnection(_conn);
            conn.Open();
            string sql = @"
                INSERT INTO Notificacoes (EmailDestino, Titulo, Mensagem, Lida, DataEnvio)
                VALUES (@EmailDestino, @Titulo, @Mensagem, 0, GETDATE())
            ";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@EmailDestino", r.EmailDestino);
            cmd.Parameters.AddWithValue("@Titulo", r.Titulo ?? "Atualização no Chamado");
            cmd.Parameters.AddWithValue("@Mensagem", r.Mensagem ?? "");
            int linhas = cmd.ExecuteNonQuery();
            if (linhas == 0)
                return StatusCode(500, new { message = "Erro ao criar notificação." });
            return Ok(new { message = "Notificação enviada com sucesso!" });
        }
    }
    public class NotificacaoRequest
    {
        public string EmailDestino { get; set; }
        public string Titulo { get; set; }
        public string Mensagem { get; set; }
    }
}
