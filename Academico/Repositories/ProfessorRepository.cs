using Academicos.Data;
using Academicos.Models;
using Microsoft.EntityFrameworkCore;

namespace Academicos.Repositories
{
    public class ProfessorRepository : IProfessorRepository
    {
        private readonly AppDbContext _context;

        public ProfessorRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Professor>> ListarProfessores() =>
            await _context.Professores.ToListAsync();

        public async Task AdicionarProfessor(Professor professor)
        {
            await _context.Professores.AddAsync(professor);
            await _context.SaveChangesAsync();
        }

        public async Task AdicionarDisciplina(Disciplina disciplina)
        {
            await _context.Disciplinas.AddAsync(disciplina);
            await _context.SaveChangesAsync();
        }
    }
}