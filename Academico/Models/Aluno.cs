using System.Collections.Generic;

namespace Academicos.Models
{
    public class Aluno
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Matricula { get; set; }
        public int AnoIngresso { get; set; }

        
        public List<Nota> Notas { get; set; }
    }
}
