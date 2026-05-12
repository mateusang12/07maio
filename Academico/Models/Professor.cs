using System.Collections.Generic;

namespace Academicos.Models
{
    public class Professor
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string CPF { get; set; }
        public string Especialidade { get; set; }

        public List<Disciplina> Disciplinas { get; set; }
    }
}