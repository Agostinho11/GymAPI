using GymAPI.Manager.Models;
using Microsoft.EntityFrameworkCore;

namespace GymAPI.Manager.Data;

public class GinasioContext : DbContext
{
    public GinasioContext(DbContextOptions<GinasioContext> options) : base(options) { }

    public DbSet<Aula> Aulas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Aula>().HasData(
            new Aula { Id = 1, Nome = "Spinning Intenso", Instrutor = "Prof. Carlos", Vagas = 15, VagasMaximas = 15 },
            new Aula { Id = 2, Nome = "Pilates Clínico", Instrutor = "Profa. Sara", Vagas = 15, VagasMaximas = 15 },
            new Aula { Id = 3, Nome = "Cross Training", Instrutor = "Prof. Agostinho", Vagas = 15, VagasMaximas = 15 }
        );
    }
}