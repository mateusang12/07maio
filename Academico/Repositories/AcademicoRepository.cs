using Academicos.Data;
using Academicos.Models;
using Microsoft.EntityFrameworkCore;

namespace Academicos.Repositories
{
    public class AcademicoRepository : IAcademicoRepository
    {
        private readonly AppDbContext _context;

        public AcademicoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Aluno>> ListarTodos() =>
            await _context.Alunos.ToListAsync();

        public async Task Adicionar(Aluno aluno)
        {
            await _context.Alunos.AddAsync(aluno);
            await _context.SaveChangesAsync();
        }

        public async Task<Aluno> ObterAlunoComNotas(int id) =>
            await _context.Alunos.Include(a => a.Notas).FirstOrDefaultAsync(a => a.Id == id);

        public async Task AdicionarNota(Nota nota)
        {
            await _context.Notas.AddAsync(nota);
            await _context.SaveChangesAsync();
        }
    }
}