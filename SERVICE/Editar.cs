using NeoGenesis.DATA;
using NeoGenesis.MODELS;
using NeoGenesis.SERVICE; 
using Microsoft.EntityFrameworkCore;

namespace NeoGenesis.SERVICE;

public class Editar
{
    private readonly AppDbContext _db;

    public Editar(AppDbContext contexto)
    {
        _db = contexto;
    }
    
    public void EditarDinosaurio()
    {
        Console.WriteLine("\nLista de Dinosaurios registrados:");

        var infoDinosaurios = _db.Dinosaurios.ToList();

        foreach (var dinosaurio in infoDinosaurios)
        {
            Console.WriteLine($"{dinosaurio.Id} - {dinosaurio.Nombre}");
        }

        Console.Write("Ingrese el id del registro que quieres modificar: ");
        int eleccionId = int.Parse(Console.ReadLine());

        var dinosaurioEditar = _db.Dinosaurios.FirstOrDefault(d => d.Id == eleccionId);

        if (dinosaurioEditar == null)
        {
            Console.WriteLine("No se encontró el dinosaurio.");
            return;
        }

        Console.WriteLine($"\nEditando a: {dinosaurioEditar.Nombre}");

        Console.Write("Nuevo Nombre: ");
        string nuevoNombre = Console.ReadLine();

        Console.Write("Nueva Especie: ");
        string nuevaEspecie = Console.ReadLine();

        Console.Write("Nueva Edad: ");
        int nuevaEdad = int.Parse(Console.ReadLine());

        Console.Write("Dispositivo Rastreo (true / false): ");
        bool nuevoDispositivoRastreo;
        while (!bool.TryParse(Console.ReadLine(), out nuevoDispositivoRastreo))
        {
            Console.Write("Valor inválido. Escribe true o false: ");
        }

        Console.Write("Ubicacion (true / false): ");
        bool nuevaUbicacion;
        while (!bool.TryParse(Console.ReadLine(), out nuevaUbicacion))
        {
            Console.Write("Valor inválido. Escribe true o false: ");
        }

        // TIPOS
        Console.WriteLine("\nTipos disponibles:");
        var tipos = _db.TipoDinosaurios.ToList();

        foreach (var t in tipos)
        {
            Console.WriteLine($"{t.Id} - {t.Nombre}");
        }

        Console.Write("Seleccione Tipo: ");
        int tipoId = int.Parse(Console.ReadLine());

        if (!_db.TipoDinosaurios.Any(t => t.Id == tipoId))
        {
            Console.WriteLine("Tipo no existe");
            return;
        }

        // SECTORES
        Console.WriteLine("\nSectores disponibles:");
        var sectores = _db.Sectores.Include(s => s.Zona).ToList();

        foreach (var s in sectores)
        {
            Console.WriteLine($"{s.Id} - {s.Nombre} (Zona: {s.Zona.Nombre})");
        }

        Console.Write("Seleccione Sector: ");
        int sectorId = int.Parse(Console.ReadLine());

        var sectorSeleccionado = sectores.FirstOrDefault(s => s.Id == sectorId);

        if (sectorSeleccionado == null)
        {
            Console.WriteLine("Sector no existe");
            return;
        }

        var zona = _db.Zonas.FirstOrDefault(z => z.Id == sectorSeleccionado.ZonaId);

        if (zona == null)
        {
            Console.WriteLine("Zona no encontrada");
            return;
        }

        int idZona = zona.Id;

        Console.WriteLine($"\nZona asignada automáticamente: {zona.Nombre}");
        
        dinosaurioEditar.Nombre = nuevoNombre;
        dinosaurioEditar.Especie = nuevaEspecie;
        dinosaurioEditar.Edad = nuevaEdad;
        dinosaurioEditar.DispositivoRastreo = nuevoDispositivoRastreo;
        dinosaurioEditar.Ubicacion = nuevaUbicacion;
        dinosaurioEditar.TipoDinosaurioId = tipoId;
        dinosaurioEditar.SectorId = sectorId;
        dinosaurioEditar.Zonaid = idZona;

        _db.SaveChanges();

        Console.WriteLine("Datos actualizados correctamente.");
    }
}