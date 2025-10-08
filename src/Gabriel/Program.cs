using Microsoft.EntityFrameworkCore;
using Gabriel.Models;
using Gabriel.DTOs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=Enzo_Gabriel.db"));

builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// Apply migrations on startup
using (var scope = app.Services.CreateScope())
{
    var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    ctx.Database.Migrate();
}

// Livros CRUD
app.MapPost("/api/livro/cadastrar", async (LivroDto dto, AppDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(dto.Titulo)) return Results.BadRequest(new { message = "Título é obrigatório." });
    var livro = new Livro { Titulo = dto.Titulo.Trim(), Autor = dto.Autor.Trim(), Isbn = dto.Isbn, CopiasDisponiveis = dto.CopiasDisponiveis };
    db.Livros.Add(livro);
    await db.SaveChangesAsync();
    return Results.Created($"/api/livro/{livro.Id}", livro);
});

app.MapGet("/api/livro/listar", async (AppDbContext db) => await db.Livros.ToListAsync());

// Usuarios CRUD
app.MapPost("/api/usuario/cadastrar", async (UsuarioDto dto, AppDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(dto.Nome) || string.IsNullOrWhiteSpace(dto.Cpf)) return Results.BadRequest(new { message = "Nome e CPF são obrigatórios." });
    var exists = await db.Usuarios.AnyAsync(u => u.Cpf == dto.Cpf);
    if (exists) return Results.Conflict(new { message = "Usuário com esse CPF já existe." });
    var usuario = new Usuario { Nome = dto.Nome.Trim(), Cpf = dto.Cpf.Trim(), Email = dto.Email.Trim() };
    db.Usuarios.Add(usuario);
    await db.SaveChangesAsync();
    return Results.Created($"/api/usuario/{usuario.Id}", usuario);
});

app.MapGet("/api/usuario/listar", async (AppDbContext db) => await db.Usuarios.ToListAsync());

// Emprestimos
app.MapPost("/api/emprestimo/registrar", async (EmprestimoDto dto, AppDbContext db) =>
{
    var livro = await db.Livros.FindAsync(dto.LivroId);
    if (livro is null) return Results.NotFound(new { message = "Livro não encontrado." });
    if (livro.CopiasDisponiveis <= 0) return Results.BadRequest(new { message = "Sem cópias disponíveis para empréstimo." });

    var usuario = await db.Usuarios.FindAsync(dto.UsuarioId);
    if (usuario is null) return Results.NotFound(new { message = "Usuário não encontrado." });

    var emp = new Emprestimo { LivroId = dto.LivroId, UsuarioId = dto.UsuarioId, DataRetirada = DateTime.UtcNow };
    livro.CopiasDisponiveis -= 1;
    db.Emprestimos.Add(emp);
    await db.SaveChangesAsync();
    return Results.Created($"/api/emprestimo/{emp.Id}", emp);
});

app.MapGet("/api/emprestimo/listar", async (AppDbContext db) => await db.Emprestimos.Include(e => e.Livro).Include(e => e.Usuario).ToListAsync());

app.MapGet("/api/emprestimo/buscar/{cpf}", async (string cpf, AppDbContext db) =>
{
    var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Cpf == cpf);
    if (usuario is null) return Results.NotFound(new { message = "Usuário não encontrado." });
    var emprestimos = await db.Emprestimos.Where(e => e.UsuarioId == usuario.Id).Include(e => e.Livro).ToListAsync();
    return Results.Ok(emprestimos);
});

app.MapPut("/api/emprestimo/finalizar/{id:int}", async (int id, AppDbContext db) =>
{
    var emp = await db.Emprestimos.Include(e => e.Livro).FirstOrDefaultAsync(e => e.Id == id);
    if (emp is null) return Results.NotFound();
    if (emp.Devolvido) return Results.BadRequest(new { message = "Empréstimo já devolvido." });
    emp.DataDevolucao = DateTime.UtcNow;
    if (emp.Livro is not null) emp.Livro.CopiasDisponiveis += 1;
    await db.SaveChangesAsync();
    return Results.Ok(emp);
});

app.MapGet("/health", () => Results.Ok(new { status = "ok", ts = DateTime.UtcNow }));

app.Run();
