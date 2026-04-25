using System.ComponentModel.DataAnnotations;

namespace NeoGenesis.MODELS;

public class TipoDinosaurio
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Nombre { get; set; } = string.Empty; 

    public List<Dinosaurio> Dinosaurios { get; set; } = new List<Dinosaurio>();
}