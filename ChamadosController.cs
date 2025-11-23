using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace backendNewbytin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChamadosController : ControllerBase
    {
        private readonly string _connectionString =
            "Server=localhost;Database=LoginDB;Trusted_Connection=True;TrustServerCertificate=True;";

       
        [HttpGet]
        public IActionResult Get()
        {
            var chamados = new List<object>();

            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                string query = @"
                    SELECT IdChamado, NumeroChamado, Status, Prioridade, TipoProblema,
                           Descricao, NomeSolicitante, EmailSolicitante, DataAbertura
                    FROM Chamados
                    ORDER BY DataAbertura DESC;";

                using var cmd = new SqlCommand(query, conn);
                using var rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    chamados.Add(new
                    {
                        IdChamado = rd["IdChamado"],
                        NumeroChamado = rd["NumeroChamado"],
                        Status = rd["Status"],
                        Prioridade = rd["Prioridade"],
                        TipoProblema = rd["TipoProblema"],
                        Descricao = rd["Descricao"],
                        NomeSolicitante = rd["NomeSolicitante"],
                        EmailSolicitante = rd["EmailSolicitante"],
                        DataAbertura = rd["DataAbertura"] == DBNull.Value
                            ? (DateTime?)null
                            : Convert.ToDateTime(rd["DataAbertura"])
                    });
                }

                return Ok(chamados);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao listar chamados.", detalhe = ex.Message });
            }
        }

      
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                string query = "SELECT * FROM Chamados WHERE IdChamado = @Id";

                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                using var rd = cmd.ExecuteReader();

                if (!rd.Read())
                    return NotFound(new { message = "Chamado não encontrado." });

                var chamado = new
                {
                    IdChamado = rd["IdChamado"],
                    NumeroChamado = rd["NumeroChamado"],
                    Status = rd["Status"],
                    Prioridade = rd["Prioridade"],
                    TipoProblema = rd["TipoProblema"],
                    Descricao = rd["Descricao"],
                    NomeSolicitante = rd["NomeSolicitante"],
                    EmailSolicitante = rd["EmailSolicitante"],

                    TelefoneSolicitante = rd["TelefoneSolicitante"] == DBNull.Value ? null : rd["TelefoneSolicitante"],
                    TecnicoResponsavel = rd["TecnicoResponsavel"] == DBNull.Value ? null : rd["TecnicoResponsavel"],
                    SolucaoAplicada = rd["SolucaoAplicada"] == DBNull.Value ? null : rd["SolucaoAplicada"],
                    Observacoes = rd["Observacoes"] == DBNull.Value ? null : rd["Observacoes"],

                    DataAbertura = rd["DataAbertura"] == DBNull.Value
                        ? (DateTime?)null
                        : Convert.ToDateTime(rd["DataAbertura"]),

                    DataFechamento = rd["DataFechamento"] == DBNull.Value
                        ? (DateTime?)null
                        : Convert.ToDateTime(rd["DataFechamento"])
                };

                return Ok(chamado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar chamado.", detalhe = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult Post([FromBody] ChamadoRequest r)
        {
            if (string.IsNullOrWhiteSpace(r.EmailSolicitante) ||
                string.IsNullOrWhiteSpace(r.Descricao))
            {
                return BadRequest(new { message = "E-mail e descrição são obrigatórios." });
            }

            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                string query = @"
                    INSERT INTO Chamados
                    (NumeroChamado, DataAbertura, Status, Prioridade, TipoProblema, Descricao,
                     NomeSolicitante, EmailSolicitante)
                    VALUES
                    (@Numero, GETDATE(), @Status, @Prioridade, @Tipo, @Descricao,
                     @Nome, @Email);
                    SELECT SCOPE_IDENTITY();";

                using var cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Numero", r.NumeroChamado ?? $"CH-{DateTime.Now:yyyyMMddHHmmss}");
                cmd.Parameters.AddWithValue("@Status", r.Status ?? "Aberto");
                cmd.Parameters.AddWithValue("@Prioridade", r.Prioridade ?? "Média");
                cmd.Parameters.AddWithValue("@Tipo", r.TipoProblema ?? "Suporte Técnico");
                cmd.Parameters.AddWithValue("@Descricao", r.Descricao ?? "Sem descrição");
                cmd.Parameters.AddWithValue("@Nome", r.NomeSolicitante ?? "Anônimo");
                cmd.Parameters.AddWithValue("@Email", r.EmailSolicitante);

                int id = Convert.ToInt32(cmd.ExecuteScalar());

                return Ok(new { message = "Chamado criado com sucesso!", IdChamado = id });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao criar chamado.", detalhe = ex.Message });
            }
        }

        
        [HttpPut("{id}")]
        public IActionResult AtualizarChamado(int id, [FromBody] ChamadoUpdateRequest r)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                string query = @"
                    UPDATE Chamados
                    SET 
                        Status = ISNULL(@Status, Status),
                        Prioridade = ISNULL(@Prioridade, Prioridade),
                        TipoProblema = ISNULL(@TipoProblema, TipoProblema),
                        Descricao = ISNULL(@Descricao, Descricao),
                        SolucaoAplicada = ISNULL(@SolucaoAplicada, SolucaoAplicada),
                        Observacoes = ISNULL(@Observacoes, Observacoes)
                    WHERE IdChamado = @Id";

                using var cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Status", (object?)r.Status ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Prioridade", (object?)r.Prioridade ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TipoProblema", (object?)r.TipoProblema ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Descricao", (object?)r.Descricao ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SolucaoAplicada", (object?)r.SolucaoAplicada ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Observacoes", (object?)r.Observacoes ?? DBNull.Value);

                int linhas = cmd.ExecuteNonQuery();

                if (linhas == 0)
                    return NotFound(new { message = "Chamado não encontrado." });

                return Ok(new { message = "Chamado atualizado com sucesso!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao atualizar chamado.", detalhe = ex.Message });
            }
        }
    }

   
    public class ChamadoRequest
    {
        public string? NumeroChamado { get; set; }
        public string? Status { get; set; }
        public string? Prioridade { get; set; }
        public string? TipoProblema { get; set; }
        public string? Descricao { get; set; }
        public string? NomeSolicitante { get; set; }
        public string? EmailSolicitante { get; set; }
    }

    public class ChamadoUpdateRequest
    {
        public string? Status { get; set; }
        public string? Prioridade { get; set; }
        public string? TipoProblema { get; set; }
        public string? Descricao { get; set; }
        public string? SolucaoAplicada { get; set; }
        public string? Observacoes { get; set; }
    }
}
