using System;

class Program
{
    static void Main()
    {
        string nombreEstudiante, nombreArticulo;
        double ahorroDiario, totalAhorrado = 0; 

        Console.Write("Ingrese su nombre: ");
        nombreEstudiante = Console.ReadLine();

        Console.Write("¿Qué artículo desea comprar?: ");
        nombreArticulo = Console.ReadLine();

        for (int i = 1; i <= 5; i++)
        {
            Console.Write("Ingrese el monto ahorrado el día " + i + ": ");
            ahorroDiario = double.Parse(Console.ReadLine());
            totalAhorrado = totalAhorrado + ahorroDiario;
        }

        Console.WriteLine("\n--- Resumen de Ahorro ---");
        Console.WriteLine("Estudiante: " + nombreEstudiante);
        Console.WriteLine("Artículo a comprar: " + nombreArticulo);
        Console.WriteLine("Total de dinero ahorrado: $" + totalAhorrado);

        if (totalAhorrado >= 15000)
        {
            Console.WriteLine("¡Felicitaciones! Tienes lo suficiente para tu artículo.");
        }
        else
        {
            Console.WriteLine("Sigue ahorrando, aún te falta dinero.");
        }
    }
}