using System.ComponentModel.DataAnnotations;

namespace NeoGenesis.MODELS;

public class Dinosaurio
{
    public int Id { get; set; }
    
    [Required]
    public string IdEspecimen { get; set; }
    
    [Required]
    public string IdLaboratorio { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty; // nombre del dinosaurio

    [Required]
    [MaxLength(100)]
    public string Especie { get; set; } = string.Empty; // "Tyrannosaurus", "Velociraptor"

    public int Edad { get; set; }

    public bool DispositivoRastreo { get; set; }

    public bool Ubicacion { get; set; }

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    
    public int Zonaid { get; set; }

    // RELACIÓN CON TIPO
    public int TipoDinosaurioId { get; set; }
    public TipoDinosaurio? TipoDinosaurio { get; set; }

    // RELACIÓN CON Sector
    public int SectorId { get; set; }
    public Sector? Sector { get; set; }
}