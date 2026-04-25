using NeoGenesis.MODELS;

namespace NeoGenesis.UTILES;

public class metodos_reciclados
{
    public void MostrarDinosaurios(Dinosaurio d)
    {
        Console.WriteLine(
            $"{"ID",-3} {"Nombre",-17} {"Especie",-18} {"Edad",-5} {"Tipo",-12} {"Sector",-12} {"Zona",-12} {"Ubicación",-10} {"Fecha",-12}"
        );
      ;
        Console.WriteLine(
            $"{d.Id,-3} {d.Nombre,-17} {d.Especie,-18} {d.Edad,-5} {d.TipoDinosaurio.Nombre,-12} {d.Sector.Nombre,-12} {d.Sector.Zona.Nombre,-12} {d.Ubicacion,-10} {d.FechaCreacion:dd/MM/yyyy}"
        );
        Console.WriteLine(new string('-', 100));
    }

    public void MostrarLista(List<Dinosaurio> lista)
    {
        if (lista.Count == 0)
        {
            Console.WriteLine("No se encontraron registros.");
            return;
        }

        Console.WriteLine($"Total: {lista.Count} registros\n");

      
      

        foreach (var d in lista)
        {
            MostrarDinosaurios(d);
        }

        Console.WriteLine();
    }

    public void DinosaurioResumido(List<Dinosaurio> lista)
    {
        if (lista.Count == 0)
        {
            Console.WriteLine("No hay registros disponibles.");
            return;
        }

        Console.WriteLine(
            $"{"ID",-5} {"Nombre",-15} {"Especie",-15} {"Sector",-15} {"Zona",-15}"
        );
        Console.WriteLine(new string('-', 70));

        foreach (var d in lista)
        {
            Console.WriteLine(
                $"{d.Id,-5} {d.Nombre,-15} {d.Especie,-15} {d.Sector.Nombre,-15} {d.Sector.Zona.Nombre,-15}"
            );
        }

        Console.WriteLine();
    }
    
    public void Pausa()
    {
        Console.WriteLine("\nPresiona una tecla para continuar...");
        Console.ReadKey();
    }
}