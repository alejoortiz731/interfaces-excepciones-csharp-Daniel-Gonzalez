using RetoExcepciones;

class Program
{
    static void Main()
    {
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"\n--- Prueba {i} ---");
            ValidarEdadUsuario();
        }
    }

    static void ValidarEdadUsuario()
    {
        try
        {
            Console.Write("Ingresa tu edad: ");
            string? entrada = Console.ReadLine();

            int edad = int.Parse(entrada ?? "");

            if (edad < 0 || edad > 120)
            {
                throw new EdadInvalidaException("La edad debe estar entre 0 y 120 años");
            }

            Console.WriteLine($"Edad válida registrada: {edad} años.");
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Debes introducir un número válido");
        }
        catch (EdadInvalidaException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Proceso de validación finalizado");
        }
    }
}