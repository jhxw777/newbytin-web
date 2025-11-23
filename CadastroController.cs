using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient; 
using System;

namespace backendNewbytin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CadastroController : ControllerBase
    {
        private readonly string _connectionString =
            "Server=localhost;Database=LoginDB;Trusted_Connection=True;TrustServerCertificate=True;";

        [HttpPost]
        public IActionResult Post([FromBody] CadastroRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Nome) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Senha))
            {
                return BadRequest(new { message = "Preencha todos os campos obrigatórios." });
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    
                    string checkQuery = "SELECT COUNT(*) FROM Logigg WHERE Email = @Email";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@Email", request.Email);
                        int existe = (int)checkCmd.ExecuteScalar();

                        if (existe > 0)
                            return Conflict(new { message = "E-mail já cadastrado!" });
                    }

                   
                    string insertQuery = @"
                        INSERT INTO Logigg (Nome, Email, Telefone, Senha, Logado, Acesso, FotoPerfil)
                        VALUES (@Nome, @Email, @Telefone, @Senha, @Logado, @Acesso, @FotoPerfil)";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Nome", request.Nome);
                        cmd.Parameters.AddWithValue("@Email", request.Email);
                        cmd.Parameters.AddWithValue("@Telefone", request.Telefone ?? "");
                        cmd.Parameters.AddWithValue("@Senha", request.Senha);
                        cmd.Parameters.AddWithValue("@Logado", "false");
                        cmd.Parameters.AddWithValue("@Acesso", request.Acesso ?? "Usuário");
                        cmd.Parameters.AddWithValue("@FotoPerfil", request.FotoPerfil ?? "avatar-padrao.png");

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                            return Ok(new { message = "✅ Usuário cadastrado com sucesso!" });
                        else
                            return StatusCode(500, new { message = "Erro ao inserir o usuário no banco de dados." });
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                return StatusCode(500, new { message = "Erro SQL: " + sqlEx.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro geral: " + ex.Message });
            }
        }
    }

    public class CadastroRequest
    {
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public string Acesso { get; set; } = "Usuário";
        public string FotoPerfil { get; set; } = "avatar-padrao.png";
    }
}
