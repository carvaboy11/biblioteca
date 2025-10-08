namespace Gabriel.DTOs
{
    public record LivroDto(string Titulo, string Autor, string? Isbn, int CopiasDisponiveis = 1);
}
