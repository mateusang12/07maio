namespace Academicos.Models
{
    public class Nota
    {
        public int Id { get; set; }
        public double Valor { get; set; }

        public Nota() { }
        public int AlunoId { get; set; }
        public Aluno Aluno { get; set; }

        
        public int DisciplinaId { get; set; }
        public Disciplina Disciplina { get; set; }
    }
}
