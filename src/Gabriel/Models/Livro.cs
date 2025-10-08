namespace Gabriel.Models
{
    public class Livro
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;
        public string? Isbn { get; set; }
        public int CopiasDisponiveis { get; set; } = 1;
    }
}
