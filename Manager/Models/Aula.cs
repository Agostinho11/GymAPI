namespace GymAPI.Manager.Models;

public class Aula
{
    public Aula() { }
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Instrutor { get; set; } = string.Empty;
    public int Vagas { get; set; }
    public int VagasMaximas { get; set; }
}