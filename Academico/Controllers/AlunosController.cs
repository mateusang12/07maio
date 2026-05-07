using Microsoft.AspNetCore.Mvc;
using Academicos.Services;
using Academicos.DTOs;

namespace Academicos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlunosController : ControllerBase
    {
        private readonly IAcademicoService _service;
        public AlunosController(IAcademicoService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> Listar() => Ok(await _service.ListarAlunos());

        [HttpPost]
        public async Task<IActionResult> Criar(PessoaDTO dto)
        {
            await _service.CriarAluno(dto);
            return Ok("Aluno salvo com sucesso!");
        }

        [HttpPost("nota")]
        public async Task<IActionResult> LancarNota(AcademicoDTO dto)
        {
            await _service.LancarNota(dto);
            return Ok("Nota lançada!");
        }

        [HttpGet("{id}/media")]
        public async Task<IActionResult> VerMedia(int id) => Ok(await _service.CalcularMediaEStatus(id));
    }
}