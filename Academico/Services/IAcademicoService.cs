using Academicos.DTOs;
using Academicos.Models;

namespace Academicos.Services
{
    public interface IAcademicoService
    {
        Task<IEnumerable<Aluno>> ListarAlunos();
        Task CriarAluno(PessoaDTO alunoDto);
        Task LancarNota(AcademicoDTO notaDto);
        Task<AcademicoDTO> CalcularMediaEStatus(int alunoId);
    }
}
