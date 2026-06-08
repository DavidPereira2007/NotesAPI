using Microsoft.EntityFrameworkCore;
using NoteAPI.Models;

namespace NoteAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    //public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Note> Notes { get; set; }
    public DbSet<User> Users { get; set; }

    //public DbSet<Gasto> Gastos { get; set; }
}