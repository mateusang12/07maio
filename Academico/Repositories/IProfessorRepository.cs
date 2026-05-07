using Academicos.Models;

namespace Academicos.Repositories
{
    public interface IProfessorRepository
    {
        Task<IEnumerable<Professor>> ListarProfessores();
        Task AdicionarProfessor(Professor professor);
        Task AdicionarDisciplina(Disciplina disciplina);
    }
}