using NeoGenesis.DATA;
using NeoGenesis.SERVICE;
using DotNetEnv;
Env.Load();
//Env.Load("/Users/jucerigui/RiderProjects/NeoGenesis/NeoGenesis/.env");
//
// var connection = Environment.GetEnvironmentVariable("DB_CONNECTION");
//
// Console.WriteLine("CONNECTION STRING:");
// Console.WriteLine(connection);

// Crear instancia de la base de datos
var db = new AppDbContext();
consultas consultas = new consultas(db);

if (db.Database.CanConnect())
{
    Console.WriteLine("conectado");
}

// Crear instancia del servicio
var registroService = new Registro(db);
var editarService = new Editar(db);
var eliminarService = new Eliminar(db);

// MENÚ BÁSICO
while (true)
{
    Console.WriteLine("\n---------MENÚ PRINCIPAL ---------");
    Console.WriteLine("1. Registrar dinosaurio");
    Console.WriteLine("2. Editar dinosaurio");
    Console.WriteLine("3. Eliminar dinosaurio");
    Console.WriteLine("0. Salir");
    Console.Write("Selecciona una opción: ");

    var opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            registroService.RegistroDinosaurio();
            break;
        case "2":
            editarService.EditarDinosaurio();
            break;
        case "3":
            eliminarService.EliminarDinosaurio();
            break;
        case "0":
            Console.WriteLine("Saliendo del sistema");
            return;

        default:
            Console.WriteLine("Opción inválida");
            break;
    }
    
    
}