namespace GeoGenesis.UTILES;

public class validaciones
{
    
    // primer metodo de validacion texto
    public  string PedirTexto(string mensaje)
    {
        string datoIngresado;

        while (true)
        {
            Console.Write($"{mensaje}: ");
            datoIngresado = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(datoIngresado))
            {
                Console.WriteLine("El campo no puede estar vacio. Intentalo de nuevo.");
                continue;
            }
            break;
        }
        return datoIngresado.Trim().ToUpper();
    }
    
    // segundo metodo de validacion numero entero
    public  int PedirNumero(string mensaje)
    {
        int numero;

        while (true)
        {
            Console.Write($"{mensaje}:");

            if (int.TryParse(Console.ReadLine(), out numero))
                break;

            Console.WriteLine("Ingresa solo digitos numericos.");
        }

        return numero;
    }
}