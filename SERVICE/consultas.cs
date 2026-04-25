using System.Text;
using GeoGenesis.UTILES;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using NeoGenesis.DATA;
using NeoGenesis.UTILES;


namespace NeoGenesis.SERVICE;

public class consultas
{

    // utilizo la base de datos en la clase.
    private readonly AppDbContext _db;

    public consultas(AppDbContext context)
    {
        _db = context;
    }
    

    // creo una instancia de los metodos reciclados
    metodos_reciclados metodos = new metodos_reciclados();

    // creo una instancia de las validaciones
    validaciones validacion = new validaciones();


    // primer metodo.
    public void ListarTodos()
    {
        Console.WriteLine("=== LISTA DE DINOSAURIOS ===\n");
        // listo todos los dinosaurios.
        var dinosaurios = _db.Dinosaurios.Include(d => d.Sector)
                                    .ThenInclude(d => d.Zona)
                                    .Include(d => d.TipoDinosaurio).ToList();

        metodos.MostrarLista(dinosaurios);
        
        // es una pausa para continuar
        metodos.Pausa();
    }

    // segundo metodo.
    public void BuscarPorId()
    {
        Console.WriteLine("=== BUSCAR DINOSAURIO POR ID =====\n");


        var todosDinosaurios = _db.Dinosaurios.Include(d => d.Sector)
            .ThenInclude(d => d.Zona).Include(d => d.TipoDinosaurio).ToList();

        metodos.DinosaurioResumido(todosDinosaurios);

        int id = validacion.PedirNumero("Ingresa el id por cual quieres buscar el dinosaurio");

        var dinosaurio =  _db.Dinosaurios.Include(d => d.Sector)
                            .ThenInclude(d => d.Zona).Include(d => d.TipoDinosaurio)
                         .FirstOrDefault(d => d.Id == id);

        if (dinosaurio == null)
        {
            Console.WriteLine("No se encontro el dinosaurio.");
            return;
        }

        metodos.MostrarDinosaurios(dinosaurio);
        
        // es una pausa para continuar
        metodos.Pausa();

    }

    // tercer metodo 
    public void BuscarPorEmail()
    {
        Console.WriteLine("=== BUSCAR POR  EMAIL =====");

        string email = validacion.PedirTexto("Ingresa el codigo de registro");

        var dinosaurio = _db.Dinosaurios.Include(d => d.Sector)
            .ThenInclude(d => d.Zona)
            .Include(d => d.TipoDinosaurio)
            .FirstOrDefault(d => d.IdLaboratorio.ToUpper() == email.ToUpper());

        if (dinosaurio == null)
        {
            Console.WriteLine("No se encontro el dinosaurio por email.");
            return;
        }
        
        metodos.MostrarDinosaurios(dinosaurio);
        
        // es una pausa para continuar
        metodos.Pausa();

    }

    //  cuarto metodo
    public void FiltrarPorZona()
    {
        Console.WriteLine("=== FILTRAR POR ZONA =====\n");
        var zonas = _db.Zonas.ToList();

        if (zonas.Count == 0)
        {
            Console.WriteLine("No hay zonas registradas.");
            return;
        }

        Console.WriteLine(" === zonas disponibles =====");
        foreach (var z in zonas)
        {
            Console.WriteLine($"ZONA : {z.Nombre}");
        }

        Console.WriteLine();

        string zona = validacion.PedirTexto("Ingresa la zona por la cual quieres filtrar");

        var dinosaurio = _db.Dinosaurios.Include(d => d.Sector)
            .ThenInclude(d => d.Zona).Include(d => d.TipoDinosaurio)
            .Where(d => d.Sector.Zona.Nombre.ToUpper() == zona.ToUpper()).ToList();

        Console.WriteLine("=== DINOSAURIO ENCONTRADO =====");

        metodos.MostrarLista(dinosaurio);
        
        // es una pausa para continuar
        metodos.Pausa();

    }

    // quinto metodo
    public void FiltrarSector()
    {
        Console.WriteLine("=== FILTRAR SECTOR =====");

        var sector = _db.Sectores.ToList();
        if (sector.Count == 0)
        {
            Console.WriteLine("No se encontro el sector.");
            return;
        }

        Console.WriteLine(" === sector disponibles =====");
        foreach (var s in sector)
        {
            Console.WriteLine($"SECTOR : {s.Nombre}");
        }

        Console.WriteLine();

        string nombreSector = validacion.PedirTexto("Ingresa el sector:");

        var ElSector = _db.Dinosaurios.Include(d => d.Sector)
            .ThenInclude(d => d.Zona)
            .Where(d => d.Sector.Nombre.ToUpper() == nombreSector.ToUpper()).ToList();


        metodos.MostrarLista(ElSector);
        
        // es una pausa para continuar
        metodos.Pausa();


    }

    // Sexto metodo
    public void FiltrarEdad()
    {
        Console.WriteLine("=== FILTRAR EDAD =====");

        int edadMinima = validacion.PedirNumero("ingresa la edad para buscar los mayores.");

        var edadDinosaurio = _db.Dinosaurios.Include(d => d.Sector)
            .ThenInclude(d=> d.Zona)
            .Include(d => d.IdLaboratorio).Where(d => d.Edad > edadMinima).ToList();

        if (edadDinosaurio.Count == 0)
        {
            Console.WriteLine("No se encontro ningun dinosaurio.");
            return;
        }

        metodos.MostrarLista(edadDinosaurio);
        
        // es una pausa para continuar
        metodos.Pausa();
    }

    // septimo metodo
    public void FiltrarTipo()
    {
        Console.WriteLine("=== FILTRAR TIPO =====\n");

        var tipos = _db.TipoDinosaurios.ToList();

        if (tipos.Count == 0)
        {
            Console.WriteLine("No se encontro tipo.");
            return;
        }

        foreach (var t in tipos)
        {
            Console.WriteLine($"TIPO : {t.Nombre}");
        }

        Console.WriteLine();

        string tipoDinosaurio = validacion.PedirTexto("ingresa el tipo de dinosaurio: Carnivoro) o Herbivoro).)");
        

        var tipo = _db.Dinosaurios.Include(d => d.TipoDinosaurio)
            .Include(d => d.Sector).ThenInclude(d => d.Zona)
            .Where(d => d.TipoDinosaurio.Nombre.ToUpper() == tipoDinosaurio.ToUpper()).ToList();

        metodos.MostrarLista(tipo);
        
        // es una pausa para continuar
        metodos.Pausa();
        
    }

    // octavo metodo
    public void MostrarNombreCompleto()
    {
        Console.WriteLine(" === MOSTRAR NOMBRE COMPLETO =====");

        var dinosaurios = _db.Dinosaurios.Select(d => new
        {
            nombre = d.Nombre,
            especie = d.Especie,
            laboratorio = d.IdLaboratorio
        });

        foreach (var d in dinosaurios)
        {
            Console.WriteLine($"NOMBRE COMPLETO:{d.nombre}  {d.especie} CODIGO DE REGISTRO: {d.laboratorio} ");
        }
        // es una pausa para continuar
        metodos.Pausa();
        
    }
    // noveno metodo
    public void TotalDinosaurio()
    {
        Console.WriteLine("=== TOTAL DINOSAURIOS =====");

        var totalDinosaurios = _db.Dinosaurios.Count();
        if (totalDinosaurios == 0)
        {
            Console.WriteLine("No hay dinosaurios.");
            return;
        }

        Console.WriteLine("-",25);
        Console.WriteLine($"TOTAL DINOSAURIOS: {totalDinosaurios}");
        Console.WriteLine("-",25);
        
        // es una pausa para continuar
        metodos.Pausa();
    }
    // decimo metodo

    public void DinosauriosPorZona()
    {
        Console.WriteLine(" === TOTAL DINOSAURIOS POR ZONAS =====");

        var dinosaurioZona = _db.Dinosaurios.Include(d => d.Sector)
            .ThenInclude(d => d.Zona).GroupBy(d => new { d.Sector.Zona.Nombre, d.Zonaid })
            .Select(g => new
            {
                zona = g.Key.Zonaid,
                total = g.Count()
            }).ToList();

        if (dinosaurioZona.Count == 0)
        {
            Console.WriteLine("no se encontraron dinosaurios por zonas.");
            return;
        }

        foreach (var dino in  dinosaurioZona)
        {
            Console.WriteLine($"Zona : {dino.zona}, Total: {dino.total}");
        }
        // es una pausa para continuar
        metodos.Pausa();

    }
    // undecimo metodo
    public void DinosauriosPorSector()
    {
        Console.WriteLine(" === TOTAL DINOSAURIOS POR SECTORES =====");

        var dinosaurioSector = _db.Dinosaurios.Include(d => d.Sector)
            .GroupBy(d => new { d.Sector.Nombre, d.SectorId })
            .Select(g => new
            {
                sector = g.Key.SectorId,
                total = g.Count()
            }).ToList();

        if (dinosaurioSector.Count == 0)
        {
            Console.WriteLine("no se encontraron dinosaurios por sectores.");
            return;
        }

        foreach (var dino in  dinosaurioSector)
        {
            Console.WriteLine($"Sector : {dino.sector}, Total: {dino.total}");
        }
        // es una pausa para continuar
        metodos.Pausa();
    }
    
    // decimo segundo  metodo
    public void DinosaurioSinRastreo()
    {
        Console.WriteLine("=== DINOSAURIOS SIN RATREOS =====");

        var SinRastreo = _db.Dinosaurios.Include(d=> d.Sector)
            .ThenInclude(d => d.Zona).Include(d => d.TipoDinosaurio)
            .Where(d => d.DispositivoRastreo == false).ToList();
        if (SinRastreo.Count == 0)
        {
            Console.WriteLine("No hay dinosaurios sin trastreo.");
            return;
        }
        metodos.MostrarLista(SinRastreo);
        // es una pausa para continuar
        metodos.Pausa();
    }
    
    // decimo tercer metodo
    public void DinosauriosSinUbicacion()
    {
        Console.WriteLine(" === DINOSAURIOS SIN UBICACION =====\n");
        
        var SinUbicacion = _db.Dinosaurios.Include(d=> d.Sector)
            .ThenInclude(d => d.Zona).Include(d => d.TipoDinosaurio)
            .Where(d => d.Ubicacion == false).ToList();
        
        if (SinUbicacion.Count == 0)
        {
            Console.WriteLine("No hay dinosaurios sin ubicacion.");
            return;
        }
        metodos.MostrarLista(SinUbicacion);
        // es una pausa para continuar
        metodos.Pausa();
    }
    // decimo cuarto metodo

    public void DinosauriosPorFecha()
    {
        Console.WriteLine("=== DINOSAURIOS POR FECHA DE CREACION ===== ");

        var dinosFecha = _db.Dinosaurios.Include(d => d.Sector)
            .ThenInclude(d => d.Zona)
            .Include(d => d.TipoDinosaurio)
            .OrderByDescending(d => d.FechaCreacion).ToList();

        if (dinosFecha.Count == 0)
        {
            Console.WriteLine("no hay dinosaurios");
            return;
        }
        metodos.MostrarLista(dinosFecha);
        // es una pausa para continuar
        metodos.Pausa();
        
    }
    
    // decimo quinto metodo

    public void DinosauriosOrdenadosEspecie()
    {
        Console.WriteLine("=== DINOSAURIOS ORDENADOS POR ESPECIE ALFABETICAMENTE ===");

        var dinosOrdenados = _db.Dinosaurios.Include(d => d.Sector)
            .ThenInclude(d => d.Zona).Include(d => d.TipoDinosaurio)
            .OrderBy(d => d.Especie).ToList();

        if (dinosOrdenados.Count == 0)
        {
            Console.WriteLine("no hay dinosaurios");
            return;
        }
        
        metodos.MostrarLista(dinosOrdenados);
        
        // es una pausa para continuar
        metodos.Pausa();
    }
}