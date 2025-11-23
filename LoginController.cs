using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System;
using System.Linq;

namespace backendNewbytin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly string _connectionString =
            "Server=localhost;Database=LoginDB;Trusted_Connection=True;TrustServerCertificate=True;";

        // ============================================
        // 🔥 SEU MÉTODO DE LOGIN ORIGINAL (NÃO MEXI EM NADA!)
        // ============================================
        [HttpPost]
        public IActionResult Post([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Senha))
                return BadRequest(new { message = "⚠️ E-mail e senha são obrigatórios." });

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT Id, Nome, Email, Telefone, Senha, Logado, Acesso, FotoPerfil 
                        FROM Logigg 
                        WHERE Email = @Email AND Senha = @Senha";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", request.Email);
                        cmd.Parameters.AddWithValue("@Senha", request.Senha);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                                return Unauthorized(new { message = "❌ E-mail ou senha incorretos!" });

                            var usuario = new
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Nome = reader["Nome"].ToString(),
                                Email = reader["Email"].ToString(),
                                Telefone = reader["Telefone"] == DBNull.Value ? "" : reader["Telefone"].ToString(),
                                Acesso = reader["Acesso"] == DBNull.Value ? "Usuário" : reader["Acesso"].ToString(),
                                FotoPerfil = reader["FotoPerfil"] == DBNull.Value
                                    ? "avatar-padrao.png"
                                    : reader["FotoPerfil"].ToString()
                            };

                            reader.Close();

                            // Marca como logado
                            string update = "UPDATE Logigg SET Logado = 'true' WHERE Id = @Id";
                            using (SqlCommand cmdUpdate = new SqlCommand(update, conn))
                            {
                                cmdUpdate.Parameters.AddWithValue("@Id", usuario.Id);
                                cmdUpdate.ExecuteNonQuery();
                            }

                            // Lista de administradores fixos
                            string[] adminsFixos =
                            {
                                "anavitoria@newbytin.com",
                                "gustavosizino@newbytin.com",
                                "danielborges@newbytin.com",
                                "jonathansobires@newbytin.com",
                                "igoroliveira@newbytin.com"
                            };

                            string acessoFinal = adminsFixos.Contains(usuario.Email.ToLower())
                                ? "Administrador"
                                : usuario.Acesso;

                            return Ok(new
                            {
                                message = "✅ Login realizado com sucesso!",
                                usuario.Id,
                                usuario.Nome,
                                usuario.Email,
                                usuario.Telefone,
                                Acesso = acessoFinal,
                                usuario.FotoPerfil
                            });
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                return StatusCode(500, new
                {
                    message = "❌ Erro ao acessar o banco de dados.",
                    detalhe = sqlEx.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "⚠️ Ocorreu um erro inesperado no servidor.",
                    detalhe = ex.Message
                });
            }
        }

        // ============================================
        // 🟦 1. ENDPOINT DE SESSÃO
        // ============================================
        [HttpGet("sessao")]
        public IActionResult Sessao()
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                conn.Open();

                string query = @"SELECT TOP 1 Id, Nome, Email, Telefone, Acesso, FotoPerfil 
                                 FROM Logigg 
                                 WHERE Logado = 'true'";

                using SqlCommand cmd = new SqlCommand(query, conn);
                using SqlDataReader reader = cmd.ExecuteReader();

                if (!reader.Read())
                    return Ok(null); // ninguém logado

                return Ok(new
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Nome = reader["Nome"].ToString(),
                    Email = reader["Email"].ToString(),
                    Telefone = reader["Telefone"].ToString(),
                    Acesso = reader["Acesso"].ToString(),
                    FotoPerfil = reader["FotoPerfil"] == DBNull.Value ? "avatar-padrao.png" : reader["FotoPerfil"].ToString()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao obter sessão", detalhe = ex.Message });
            }
        }


        // ============================================
        // 🟧 2. BUSCAR USUÁRIO POR EMAIL
        // ============================================
        [HttpGet("usuario/{email}")]
        public IActionResult BuscarPorEmail(string email)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                conn.Open();

                string query = @"SELECT Id, Nome, Email, Telefone, Acesso, FotoPerfil, DataCadastro
                                 FROM Logigg WHERE Email = @Email";

                using SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email);

                using SqlDataReader reader = cmd.ExecuteReader();

                if (!reader.Read())
                    return NotFound();

                return Ok(new
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Nome = reader["Nome"].ToString(),
                    Email = reader["Email"].ToString(),
                    Telefone = reader["Telefone"].ToString(),
                    Acesso = reader["Acesso"].ToString(),
                    FotoPerfil = reader["FotoPerfil"] == DBNull.Value ? "avatar-padrao.png" : reader["FotoPerfil"].ToString(),
                    DataCadastro = reader["DataCadastro"] == DBNull.Value ? null : reader["DataCadastro"].ToString()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar usuário", detalhe = ex.Message });
            }
        }

        // ============================================
        // 🔴 3. LOGOUT
        // ============================================
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                conn.Open();

                string query = "UPDATE Logigg SET Logado = 'false'";

                using SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();

                return Ok(new { message = "Logout realizado com sucesso!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao efetuar logout", detalhe = ex.Message });
            }
        }
    }

    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
    }
}
