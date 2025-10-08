using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Gabriel.Models;

#nullable disable

namespace Gabriel.Migrations
{
    [DbContext(typeof(AppDbContext))]
    partial class AppDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
            modelBuilder
                .HasAnnotation("ProductVersion", "8.0.0");

            modelBuilder.Entity("Gabriel.Models.Livro", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                b.Property<int>("CopiasDisponiveis")
                    .HasColumnType("INTEGER");

                b.Property<string>("Autor")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<string>("Isbn")
                    .HasColumnType("TEXT");

                b.Property<string>("Titulo")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.HasKey("Id");

                b.ToTable("Livros");
            });

            modelBuilder.Entity("Gabriel.Models.Usuario", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                b.Property<string>("Cpf")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<string>("Email")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<string>("Nome")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.HasKey("Id");

                b.HasIndex("Cpf")
                    .IsUnique();

                b.ToTable("Usuarios");
            });

            modelBuilder.Entity("Gabriel.Models.Emprestimo", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                b.Property<int>("LivroId")
                    .HasColumnType("INTEGER");

                b.Property<int>("UsuarioId")
                    .HasColumnType("INTEGER");

                b.Property<DateTime?>("DataDevolucao")
                    .HasColumnType("TEXT");

                b.Property<DateTime>("DataRetirada")
                    .HasColumnType("TEXT");

                b.HasKey("Id");

                b.HasIndex("LivroId");

                b.HasIndex("UsuarioId");

                b.ToTable("Emprestimos");
            });

            modelBuilder.Entity("Gabriel.Models.Emprestimo", b =>
            {
                b.HasOne("Gabriel.Models.Livro")
                    .WithMany()
                    .HasForeignKey("LivroId")
                    .OnDelete(DeleteBehavior.Cascade);

                b.HasOne("Gabriel.Models.Usuario")
                    .WithMany()
                    .HasForeignKey("UsuarioId")
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
