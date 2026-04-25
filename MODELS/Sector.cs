using System.ComponentModel.DataAnnotations;

namespace NeoGenesis.MODELS;

public class Sector
{
    public int Id { get; set; }
    public string Nombre { get; set; }

    public int ZonaId { get; set; }
    public Zona Zona { get; set; }

    public List<Dinosaurio> Dinosaurios { get; set; } = new();
}