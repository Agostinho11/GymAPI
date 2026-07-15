using GymAPI.Manager.Data;
using GymAPI.Manager.Models;

namespace GymAPI.Manager.Services;

public class GinasioSqliteService : IGinasioService
{
    private readonly GinasioContext _context;

    public GinasioSqliteService(GinasioContext context)
    {
        _context = context;
        _context.Database.EnsureCreated();
    }

    public List<Aula> ObterAulas() => _context.Aulas.ToList();

    public bool Reservar(int id)
    {
        var aula = _context.Aulas.Find(id);
        if (aula == null || aula.Vagas <= 0) return false;

        aula.Vagas--;
        _context.SaveChanges();
        return true;
    }

    public bool AnularReserva(int id)
    {
        var aula = _context.Aulas.Find(id);
        if (aula == null || aula.Vagas >= aula.VagasMaximas) return false;

        aula.Vagas++;
        _context.SaveChanges();
        return true;
    }
}