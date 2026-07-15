using GymAPI.Manager.Models;

namespace GymAPI.Manager.Services;

public interface IGinasioService
{
    List<Aula> ObterAulas();
    bool Reservar(int id);
    bool AnularReserva(int id);
}