using Microsoft.AspNetCore.Mvc;
using Academicos.Repositories; // Usando direto o repo para ser mais rápido
using Academicos.Models;
using Academicos.DTOs;

namespace Academicos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfessoresController : ControllerBase
    {
        private readonly IProfessorRepository _repo;
        public ProfessoresController(IProfessorRepository repo) => _repo = repo;

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _repo.ListarProfessores());

        [HttpPost]
        public async Task<IActionResult> Post(PessoaDTO dto)
        {
            var prof = new Professor { Nome = dto.Nome, CPF = dto.Documento, Especialidade = dto.InfoExtra };
            await _repo.AdicionarProfessor(prof);
            return Ok("Professor cadastrado!");
        }
    }
}
