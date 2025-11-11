

namespace Biblioteca.Models
{
    public class Aluno
    {
        public int Id { get; set; }

        public string Nome { get; set; }

        public string Matricula { get; set; }

        public ICollection<Emprestimo>? Emprestimos { get; set; }
    }
}
