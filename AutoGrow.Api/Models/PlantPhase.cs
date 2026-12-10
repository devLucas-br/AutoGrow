namespace AutoGrow.Api.Models;

public class PlantPhase
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public double VpdMin { get; set; }   // Limite mínimo (kPa)
    public double VpdMax { get; set; }   // Limite máximo (kPa)
    public bool Ativa { get; set; }
    public DateTime? AtivadaEm { get; set; }   // UTC
}