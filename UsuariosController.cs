using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace backendNewbytin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly string _connectionString = "Server=localhost;Database=LoginDB;Trusted_Connection=True;TrustServerCertificate=True;";
        [HttpGet]
        public IActionResult GetUsuarios()
        {
            var usuarios = new List<object>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                string query = @"
                    SELECT Id, Nome, Email, Telefone, Acesso, FotoPerfil 
                    FROM Usuarios 
                    ORDER BY Nome;
                ";
                using var cmd = new SqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    usuarios.Add(new
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Nome = reader["Nome"].ToString(),
                        Email = reader["Email"].ToString(),
                        Telefone = reader["Telefone"]?.ToString() ?? "",
                        Acesso = reader["Acesso"].ToString(),
                        FotoPerfil = reader["FotoPerfil"]?.ToString() ?? "avatar-padrao.png"
                    });
                }

                return Ok(usuarios);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao listar usuários.", detalhe = ex.Message });
            }
        }
        [HttpGet("{id}")]
        public IActionResult GetUsuarioById(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                string query = @"
                    SELECT Id, Nome, Email, Telefone, Acesso, FotoPerfil 
                    FROM Usuarios 
                    WHERE Id = @Id;
                ";

                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                using var reader = cmd.ExecuteReader();

                if (!reader.Read())
                    return NotFound(new { message = "Usuário não encontrado." });

                return Ok(new
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Nome = reader["Nome"].ToString(),
                    Email = reader["Email"].ToString(),
                    Telefone = reader["Telefone"]?.ToString() ?? "",
                    Acesso = reader["Acesso"].ToString(),
                    FotoPerfil = reader["FotoPerfil"]?.ToString() ?? "avatar-padrao.png"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar usuário.", detalhe = ex.Message });
            }
        }
        [HttpPut("{id}")]
        public IActionResult AtualizarUsuario(int id, [FromBody] UsuarioUpdateRequest request)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                string query = @"
                    UPDATE Usuarios
                    SET Nome = @Nome,
                        Telefone = @Telefone,
                        Acesso = @Acesso
                    WHERE Id = @Id;
                ";
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Nome", request.Nome.Trim());
                cmd.Parameters.AddWithValue("@Telefone", request.Telefone ?? "");
                cmd.Parameters.AddWithValue("@Acesso", request.Acesso ?? "Usuário");
                cmd.Parameters.AddWithValue("@Id", id);

                int linhas = cmd.ExecuteNonQuery();
                if (linhas > 0)
                    return Ok(new { message = "Usuário atualizado!" });
                else
                    return NotFound(new { message = "Usuário não encontrado." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao atualizar usuário.", detalhe = ex.Message });
            }
        }
        [HttpDelete("{id}")]
        public IActionResult ExcluirUsuario(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                string query = "DELETE FROM Usuarios WHERE Id = @Id;";

                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                int linhas = cmd.ExecuteNonQuery();
                if (linhas > 0)
                    return Ok(new { message = "Usuário excluído!" });
                else
                    return NotFound(new { message = "Usuário não encontrado." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao excluir usuário.", detalhe = ex.Message });
            }
        }
    }
    public class UsuarioUpdateRequest
    {
        public string Nome { get; set; } = string.Empty;
        public string? Telefone { get; set; }
        public string? Acesso { get; set; }
    }
}