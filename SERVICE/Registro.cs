using NeoGenesis.DATA;
using NeoGenesis.MODELS;
using Microsoft.EntityFrameworkCore;

namespace NeoGenesis.SERVICE;

public class Registro
{
    private readonly AppDbContext _db;

    public Registro(AppDbContext contexto)
    {
        _db = contexto;
    }

    public void RegistroDinosaurio()
    {
        Console.WriteLine();
        Console.WriteLine("--------- REGISTRO DE DINOSAURIO ---------");

        Console.Write("Id Especimen: ");
        string idEspecimen = Console.ReadLine();

        Console.Write("Id Laboratorio: ");
        string idLaboratorio = Console.ReadLine();

        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();

        Console.Write("Especie: ");
        string especie = Console.ReadLine();

        Console.Write("Edad: ");
        int edad = int.Parse(Console.ReadLine());

        Console.Write("Dispositivo Rastreo (true / false): ");
        bool dispositivoRastreo;
        while (!bool.TryParse(Console.ReadLine(), out dispositivoRastreo))
        {
            Console.Write("Valor inválido. Escribe true o false: ");
        }

        Console.Write("Ubicacion (true / false): ");
        bool ubicacion;
        while (!bool.TryParse(Console.ReadLine(), out ubicacion))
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

        var tipoExiste = _db.TipoDinosaurios.Any(t => t.Id == tipoId);
        if (!tipoExiste)
        {
            Console.WriteLine("Tipo no existe");
            return;
        }

        // SECTORES
        Console.WriteLine("\nSectores disponibles:");
        var sectores = _db.Sectores
            .Include(s => s.Zona)
            .ToList();

        foreach (var s in sectores)
        {
            Console.WriteLine($"{s.Id} - {s.Nombre} (Zona: {s.Zona.Nombre})");
        }

        Console.Write("Seleccione Sector: ");
        int sectorId = int.Parse(Console.ReadLine());
        
        var sectorSeleccionado = sectores
            .FirstOrDefault(s => s.Id == sectorId);

        if (sectorSeleccionado == null)
        {
            Console.WriteLine("Sector no existe");
            return;
        }

       
        Console.WriteLine($"Zona del sector: {sectorSeleccionado.Zona.Nombre}");
         
            var zona = _db.Zonas
                .FirstOrDefault(z => z.Id == sectorSeleccionado.ZonaId);
        
        int idZona = zona.Id;

        if (zona == null)
        {
            Console.WriteLine("Zona no encontrada");
            return;
        }

        Console.WriteLine($"\nZona asignada automáticamente: {zona.Nombre}");

       
        var dino = new Dinosaurio
        {
            IdEspecimen = idEspecimen,
            IdLaboratorio = idLaboratorio,
            Nombre = nombre,
            Especie = especie,
            Edad = edad,
            DispositivoRastreo = dispositivoRastreo,
            Ubicacion = ubicacion,
            TipoDinosaurioId = tipoId,
            SectorId = sectorId,
            Zonaid = idZona
        };

        _db.Dinosaurios.Add(dino);
        _db.SaveChanges();

        Console.WriteLine("Dinosaurio registrado correctamente");
    }
}