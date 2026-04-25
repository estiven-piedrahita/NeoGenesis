using System.ComponentModel.DataAnnotations;

namespace NeoGenesis.MODELS;

public class Zona
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    public List<Sector> Sectores { get; set; } = new();
    public List<Dinosaurio> Dinosaurios { get; set; } = new();
}