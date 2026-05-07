using Academicos.Models;

namespace Academicos.Repositories
{
    public interface IAcademicoRepository
    {
        Task<IEnumerable<Aluno>> ListarTodos();
        Task Adicionar(Aluno aluno);
        Task<Aluno> ObterAlunoComNotas(int id);
        Task AdicionarNota(Nota nota);
    }
}