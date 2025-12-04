using Biblioteca.Modelos;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

public class BibliotecaAPIContext : DbContext
{
    public BibliotecaAPIContext(DbContextOptions<BibliotecaAPIContext> options)
        : base(options)
    {
    }

    public DbSet<Biblioteca.Modelos.Libro> Libros { get; set; } = default!;
    public DbSet<Biblioteca.Modelos.Autor> Autores { get; set; } = default!;
    public DbSet<Biblioteca.Modelos.Editorial> Editoriales { get; set; } = default!;
}