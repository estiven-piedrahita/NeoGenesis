using NeoGenesis.DATA;

namespace NeoGenesis.SERVICE;

public class Eliminar
{
    private readonly AppDbContext _db;

    public Eliminar(AppDbContext contexto)
    {
        _db = contexto;
    }

    public void EliminarDinosaurio()
    {
        Console.WriteLine("\nLista de Dinosaurios registrados:");

        var infoDinosaurios = _db.Dinosaurios.ToList();

        foreach (var dinosaurio in infoDinosaurios)
        {
            Console.WriteLine($"{dinosaurio.Id} - {dinosaurio.Nombre}");
        }

        Console.Write("\nEscribe el ID del dinosaurio que quieres eliminar: ");
        int id = int.Parse(Console.ReadLine());
        
        var dinosaurioEliminar = _db.Dinosaurios.FirstOrDefault(d => d.Id == id);
        
        if (dinosaurioEliminar != null)
        {
            _db.Dinosaurios.Remove(dinosaurioEliminar);
            _db.SaveChanges();
        
            Console.WriteLine("Dinosaurio eliminado correctamente.");
        }
        else
        {
            Console.WriteLine("No se encontró el dinosaurio.");
        }
    }
}