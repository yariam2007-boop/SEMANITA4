using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Ingrese categoría (A o B): ");
        string categoria = Console.ReadLine();

        Console.Write("Ingrese años de servicio: ");
        int años = int.Parse(Console.ReadLine());

        double sueldo;

        if (categoria == "A")
        {
            if (años >= 5)
                sueldo = 3000;
            else
                sueldo = 2500;
        }
        else
        {
            if (años >= 5)
                sueldo = 2000;
            else
                sueldo = 1500;
        }

        Console.WriteLine("Sueldo final: " + sueldo);
    }
}