using Academicos.Repositories;
using Academicos.Models;
using Academicos.DTOs;

namespace Academicos.Services
{
    public class AcademicoService : IAcademicoService
    {
        private readonly IAcademicoRepository _repository;

        public AcademicoService(IAcademicoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Aluno>> ListarAlunos() => await _repository.ListarTodos();

        public async Task CriarAluno(PessoaDTO alunoDto)
        {
            var aluno = new Aluno
            {
                Nome = alunoDto.Nome,
                Matricula = alunoDto.Documento,
                AnoIngresso = int.Parse(alunoDto.InfoExtra)
            };
            await _repository.Adicionar(aluno);
        }

        public async Task LancarNota(AcademicoDTO notaDto)
        {
            var nota = new Nota { Valor = notaDto.Valor, AlunoId = notaDto.IdReferencia };
            await _repository.AdicionarNota(nota);
        }

        public async Task<AcademicoDTO> CalcularMediaEStatus(int alunoId)
        {
            var aluno = await _repository.ObterAlunoComNotas(alunoId);
            if (aluno == null || !aluno.Notas.Any()) throw new Exception("Sem notas lançadas.");

            double media = aluno.Notas.Average(n => n.Valor);
            return new AcademicoDTO
            {
                Valor = media,
                Status = media >= 7.0 ? "Aprovado" : "Reprovado"
            };
        }
    }
}
