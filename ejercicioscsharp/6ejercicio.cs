using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Ingrese su promedio (0-20): ");
        double promedio = double.Parse(Console.ReadLine());

        if (promedio < 0 || promedio > 20)
        {
            Console.WriteLine("Valor inválido");
        }
        else if (promedio < 10)
        {
            Console.WriteLine("Deficiente");
        }
        else if (promedio < 14)
        {
            Console.WriteLine("Regular");
        }
        else if (promedio < 18)
        {
            Console.WriteLine("Bueno");
        }
        else
        {
            Console.WriteLine("Excelente");
        }
    }
}