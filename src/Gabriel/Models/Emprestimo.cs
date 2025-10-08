using System;

namespace Gabriel.Models
{
    public class Emprestimo
    {
        public int Id { get; set; }
        public int LivroId { get; set; }
        public Livro? Livro { get; set; }
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        public DateTime DataRetirada { get; set; }
        public DateTime? DataDevolucao { get; set; }
        public bool Devolvido => DataDevolucao.HasValue;
    }
}
